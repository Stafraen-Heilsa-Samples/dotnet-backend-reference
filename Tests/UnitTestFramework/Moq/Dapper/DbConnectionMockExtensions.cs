using System.Data;
using System.Data.Common;
using System.Linq.Expressions;
using System.Reflection;
using Dapper;
using Moq;
using Moq.Language.Flow;
using Moq.Protected;

namespace Directorate.Health.Tests.UnitTestFramework.Moq.Dapper;

/// <summary>
/// Taken from https://github.com/UnoSD/Moq.Dapper
/// </summary>
public static class DbConnectionMockExtensions
{
    private static Lazy<MethodInfo?> invocation_type_markverifiedfunc = new(() =>
                                                                            {
                                                                                var assembly = typeof(IInvocation).Assembly;
                                                                                var invocation_type = assembly.GetType("Moq.Invocation");
                                                                                return invocation_type.GetMethod("MarkAsVerified", BindingFlags.NonPublic | BindingFlags.Instance);
                                                                            });
    public static ISetup<IDbConnection, Task<TResult>> SetupDapperAsync<TResult>(this Mock<IDbConnection> mock, Expression<Func<DbConnection, Task<TResult>>> expression)
    {
        var call = expression.Body as MethodCallExpression;

        if (call?.Method.DeclaringType != typeof(SqlMapper))
            throw new ArgumentException("Not a Dapper method.");

        switch (call.Method.Name)
        {
            case nameof(SqlMapper.QueryAsync):
            case nameof(SqlMapper.QueryFirstAsync):
            case nameof(SqlMapper.QueryFirstOrDefaultAsync):
            case nameof(SqlMapper.QuerySingleAsync):
            case nameof(SqlMapper.QuerySingleOrDefaultAsync):
                return SetupQueryAsync<TResult>(mock);
            case nameof(SqlMapper.ExecuteAsync) when typeof(TResult) == typeof(int):
                return (ISetup<IDbConnection, Task<TResult>>)SetupExecuteAsync(mock);
            case nameof(SqlMapper.ExecuteScalarAsync):
                return SetupExecuteScalarAsync<TResult>(mock);
            default:
                throw new NotSupportedException();
        }
    }

    /// <summary>
    /// Verifies that a particular SQL statement (determined by the predicate) is invoked once only
    /// </summary>
    /// <param name="mock"></param>
    /// <param name="sqlComparisonPredicate">A predicate that when true registers that the invocation was observed</param>
    public static void VerifyDapperSql(this Mock<IDbConnection> mock, Expression<Func<string, bool>> sqlComparisonPredicate)
    {
        VerifyDapperSql(mock, sqlComparisonPredicate, Times.Once);
    }

    /// <summary>
    /// Verifies that a particular SQL statement (determined by the predicate) is invoked as many times as defined
    /// </summary>
    /// <param name="mock"></param>
    /// <param name="sqlComparisonPredicate">A predicate that when true registers that the invocation was observed</param>
    /// <param name="times"></param>
    public static void VerifyDapperSql(this Mock<IDbConnection> mock, Expression<Func<string, bool>> sqlComparisonPredicate, Func<Times> times)
    {
        VerifyDapperSql(mock, sqlComparisonPredicate, times());
    }

    /// <summary>
    /// Verifies that a particular SQL statement (determined by the predicate) is invoked as many times as defined
    /// </summary>
    /// <param name="mock"></param>
    /// <param name="sqlComparisonPredicate">A predicate that when true registers that the invocation was observed</param>
    /// <param name="times"></param>
    public static void VerifyDapperSql(this Mock<IDbConnection> mock, Expression<Func<string, bool>> sqlComparisonPredicate, Times times)
    {
        // compile the expression
        var sqlComparisonFunc = sqlComparisonPredicate.Compile();
        var observedSqlStatements = new List<string>();

        // Specific for the Command structure
        var commandInvocations = mock.Invocations.Where(x => x.Method.Name == "CreateCommand");
        var matchingInvocationCount = 0;
        // Attempt to locate the sql invocations that match the predicate
        foreach (var cmdInvokation in commandInvocations)
        {
            if (cmdInvokation.ReturnValue is DbCommand commandProxy)
            {
                var finalSql = NormalizeSql(GenerateFinalSql(commandProxy.Parameters, commandProxy.CommandText));
                observedSqlStatements.Add(finalSql);
                if (sqlComparisonFunc.Invoke(finalSql))
                {
                    matchingInvocationCount++;
                    invocation_type_markverifiedfunc.Value.Invoke(cmdInvokation, null);
                }
            }
        }

        // Now validate the count against the invocation count found for the SQL
        if (!times.Validate(matchingInvocationCount))
        {
            var sqlFunctionText = sqlComparisonPredicate.Body.ToString();

            throw new InvalidOperationException($"Expecing '{sqlFunctionText}' to be invoked {times.ToString()} but got {matchingInvocationCount}, observed the following SQL statements: {string.Join(Environment.NewLine, observedSqlStatements)}");
        }
    }

    /// <summary>
    /// Checks to confirm that all mocks have been verified, if any commands have not been checked an exception is thrown
    /// </summary>
    /// <param name="mock"></param>
    /// <exception cref="InvalidOperationException"></exception>
    public static void VerifyDapperNoOtherCalls(this Mock<IDbConnection> mock)
    {
        var commandInvocations = mock.Invocations.Where(x => x.Method.Name == "CreateCommand");
        var extraSqlInvocations = commandInvocations.Where(x => x is { IsVerified: false, ReturnValue: DbCommand }).Select(x=> x.ReturnValue).Cast<DbCommand>().ToArray();
        if (extraSqlInvocations.Length > 0)
        {
            throw new InvalidOperationException($"Expecting no other SQL to have been executed but found {extraSqlInvocations}, the following SQL statements were seen but not verified: \n{string.Join("\n", extraSqlInvocations.Select(x=> NormalizeSql(GenerateFinalSql(x.Parameters, x.CommandText))))}");
        }
    }

    static ISetup<IDbConnection, Task<TResult>> SetupQueryAsync<TResult>(Mock<IDbConnection> mock)
    {
        return DbCommandSetup.SetupCommandAsync<TResult>(mock, (commandMock, result) =>
                                                               {
                                                                   commandMock.Protected()
                                                                              .Setup<Task<DbDataReader>>("ExecuteDbDataReaderAsync", ItExpr.IsAny<CommandBehavior>(), ItExpr.IsAny<CancellationToken>())
                                                                              .ReturnsAsync(() => result().ToDataTable(typeof(TResult))
                                                                                                          .ToDataTableReader());
                                                               });
    }

    static ISetup<IDbConnection, Task<int>> SetupExecuteAsync(Mock<IDbConnection> mock)
    {
        return DbCommandSetup.SetupNonQueryCommandAsync(mock, (commandMock, result) =>
                                                              {
                                                                  commandMock.Setup(x => x.ExecuteNonQueryAsync(It.IsAny<CancellationToken>())).ReturnsAsync(result);
                                                              });
    }


    static ISetup<IDbConnection, Task<TResult>> SetupExecuteScalarAsync<TResult>(Mock<IDbConnection> mock)
    {
        return DbCommandSetup.SetupExecuteScalarCommandAsync<TResult>(mock, (commandMock, result) =>
                                                                            {
                                                                                commandMock.Setup(x => x.ExecuteScalarAsync(It.IsAny<CancellationToken>())).ReturnsAsync(result);
                                                                            });
    }

    private static string NormalizeSql(string rawSql)
    {
        return string.Join(" ", rawSql.Replace("\r\n", string.Empty).Replace("\n", string.Empty).Replace("\r", string.Empty).Replace("\t", " ").Split([" "], StringSplitOptions.RemoveEmptyEntries));
    }

    // From https://stackoverflow.com/a/37842825
    private static string GenerateFinalSql(this DbParameterCollection parameters, string sqlQuery)
    {
        var result = sqlQuery;
        foreach (DbParameter p in parameters)
        {
            var resultTxt = p.Value.ToString();
            if (p.Value is string or char or String or Char)
            {
                resultTxt = $"'{resultTxt}'";
            }
            else if (p.Value is DateTimeOffset offset)
            {
                resultTxt = $"'{offset:yyyy-MM-dd HH:mm:ss zzz}'";
            }
            else if (p.Value is DateTime time)
            {
                resultTxt = $"'{time:yyyy-MM-dd HH:mm:ss zzz}'";
            }
            else if (p.Value is bool or Boolean)
            {
                resultTxt = ((bool)p.Value) ? "1" : "0";
            }

            result = result.Replace($"@{p.ParameterName}", resultTxt, StringComparison.OrdinalIgnoreCase);
        }
        return result;
    }
}
