using System.Collections;
using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using Moq;
using Moq.Language.Flow;
using Moq.Protected;

namespace Directorate.Health.Tests.UnitTestFramework.Moq.Dapper;

/// <summary>
/// Taken from https://github.com/UnoSD/Moq.Dapper
/// </summary>
public static class DbCommandSetup
{
    private static Dictionary<IDbConnection, Queue<Mock<DbCommand>>> mockedConnections = new();

    private static Mock<DbCommand> Dequeue(IDbConnection mockConnection)
    {
        return mockedConnections[mockConnection].Dequeue();
    }

    internal static ISetup<IDbConnection, Task<TResult>> SetupCommandAsync<TResult>(Mock<IDbConnection> mockConnection, Action<Mock<DbCommand>, Func<TResult>> mockResult, Mock<DbTransaction>? mockTransaction = null)
    {
        var connectionWasAlreadySetup = true;
        if( !mockedConnections.ContainsKey(mockConnection.Object) )
        {
            mockedConnections[mockConnection.Object] = new Queue<Mock<DbCommand>>();
            connectionWasAlreadySetup = false;
        }

        var setupMock = new Mock<ISetup<IDbConnection, Task<TResult>>>();

        var result = default(TResult);

        setupMock.Setup(setup => setup.Returns(It.IsAny<Func<Task<TResult>>>()))
                 .Callback<Func<Task<TResult>>>(r => result = r().Result);

        var commandMock = new Mock<DbCommand>();

        if( mockTransaction != null )
        {
            commandMock.Protected().SetupGet<DbTransaction>("DbTransaction").Returns(mockTransaction.Object);
        }

        commandMock.SetupAllProperties();

        // We want to track the parameters as they are added to the command,
        // This must be mocked completely due to the way that this stuff is locked down
        var parameters = new List<DbParameter>();
        var parametersMock = new Mock<DbParameterCollection>();
        parametersMock.Setup(x => x.GetEnumerator())
                      .Returns(() => parameters.GetEnumerator());
        parametersMock.Setup(x => x.Count)
                      .Returns(() => parameters.Count);
        parametersMock.Setup(x => x.IndexOf(It.IsAny<object>()))
                      .Returns<object>((obj) => parameters.IndexOf(obj as DbParameter));
        parametersMock.Setup(x => x.Add(It.IsAny<object>()))
                      .Returns<object>((obj) =>
                                       {
                                           // Add the final parameter to the internal array
                                           parameters.Add(obj as DbParameter);
                                           return parameters.Count;
                                       });
        commandMock.Protected()
                   .SetupGet<DbParameterCollection>("DbParameterCollection")
                   .Returns(parametersMock.Object);
        commandMock.Protected()
                   .Setup<DbParameter>("CreateDbParameter")
                   .Returns(() =>
                            {
                                // Create a mock parameter and set it up to receive data
                                var mockParam = new Mock<DbParameter>();
                                mockParam.SetupAllProperties();
                                return mockParam.Object;
                            });

        mockResult(commandMock, () => result);

        mockedConnections[mockConnection.Object].Enqueue(commandMock);

        if (!connectionWasAlreadySetup)
        {
            mockConnection.Setup(m => m.CreateCommand())
                          .Returns(() => Dequeue(mockConnection.Object).Object);

            mockConnection.SetupGet(m => m.State)
                          .Returns(ConnectionState.Open);

            if (mockConnection.GetType() == typeof(DbConnection))
                mockConnection.Protected()
                              .Setup<DbCommand>("CreateDbCommand")
                              .Returns(() => Dequeue(mockConnection.Object).Object);
        }

        return setupMock.Object;
    }

    internal static ISetup<IDbConnection, Task<int>> SetupNonQueryCommandAsync(Mock<IDbConnection> mockConnection, Action<Mock<DbCommand>, Func<int>> mockResult)
    {
        var connectionWasAlreadySetup = true;
        if( !mockedConnections.ContainsKey(mockConnection.Object) )
        {
            mockedConnections[mockConnection.Object] = new Queue<Mock<DbCommand>>();
            connectionWasAlreadySetup = false;
        }

        var setupMock = new Mock<ISetup<IDbConnection, Task<int>>>();

        var result = default(int);

        setupMock.Setup(setup => setup.Returns(It.IsAny<Func<Task<int>>>()))
                 .Callback<Func<Task<int>>>(r => result = r().Result);

        var commandMock = new Mock<DbCommand>();

        commandMock.SetupAllProperties();

        var parametersMock = new Mock<DbParameterCollection>();
        parametersMock.Setup(p => p.GetEnumerator())
                      .Returns(new Mock<IEnumerator>().Object);
        commandMock.Protected()
                   .SetupGet<DbParameterCollection>("DbParameterCollection")
                   .Returns(parametersMock.Object);

        commandMock.Protected()
                   .Setup<DbParameter>("CreateDbParameter")
                   .Returns(new Mock<DbParameter>().Object);

        mockResult(commandMock, () => result);

        mockedConnections[mockConnection.Object].Enqueue(commandMock);

        if (!connectionWasAlreadySetup)
        {
            mockConnection.Setup(m => m.CreateCommand())
                          .Returns(() => Dequeue(mockConnection.Object).Object);

            mockConnection.SetupGet(m => m.State)
                          .Returns(ConnectionState.Open);

            if (mockConnection.GetType() == typeof(DbConnection))
                mockConnection.Protected()
                              .Setup<DbCommand>("CreateDbCommand")
                              .Returns(() => Dequeue(mockConnection.Object).Object);
        }

        return setupMock.Object;
    }

    internal static ISetup<IDbConnection, Task<TResult>> SetupExecuteScalarCommandAsync<TResult>(Mock<IDbConnection> mockConnection, Action<Mock<DbCommand>, Func<object>> mockResult)
    {
        var connectionWasAlreadySetup = true;
        if( !mockedConnections.ContainsKey(mockConnection.Object) )
        {
            mockedConnections[mockConnection.Object] = new Queue<Mock<DbCommand>>();
            connectionWasAlreadySetup = false;
        }

        var setupMock = new Mock<ISetup<IDbConnection, Task<TResult>>>();

        var result = default(TResult);

        setupMock.Setup(setup => setup.Returns(It.IsAny<Func<Task<TResult>>>()))
                 .Callback<Func<Task<TResult>>>(r => result = r().Result);

        var commandMock = new Mock<DbCommand>();

        var parametersMock = new Mock<DbParameterCollection>();
        parametersMock.Setup(p => p.GetEnumerator())
                      .Returns(new Mock<IEnumerator>().Object);
        commandMock.Protected()
                   .SetupGet<DbParameterCollection>("DbParameterCollection")
                   .Returns(parametersMock.Object);

        commandMock.Protected()
                   .Setup<DbParameter>("CreateDbParameter")
                   .Returns(new Mock<DbParameter>().Object);

        mockResult(commandMock, () => result);

        mockedConnections[mockConnection.Object].Enqueue(commandMock);

        if (!connectionWasAlreadySetup)
        {
            mockConnection.Setup(m => m.CreateCommand())
                          .Returns(() => Dequeue(mockConnection.Object).Object);

            mockConnection.SetupGet(m => m.State)
                          .Returns(ConnectionState.Open);

            if (mockConnection.GetType() == typeof(DbConnection))
                mockConnection.Protected()
                              .Setup<DbCommand>("CreateDbCommand")
                              .Returns(() => Dequeue(mockConnection.Object).Object);
        }

        return setupMock.Object;
    }
}
