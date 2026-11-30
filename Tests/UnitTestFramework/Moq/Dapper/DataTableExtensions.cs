using System.Data;

namespace Directorate.Health.Tests.UnitTestFramework.Moq.Dapper;

/// <summary>
/// Taken from https://github.com/UnoSD/Moq.Dapper
/// </summary>
public static class DataTableExtensions
{
    internal static DataTableReader ToDataTableReader(this DataTable dataTable) =>
        new DataTableReader(dataTable);
}
