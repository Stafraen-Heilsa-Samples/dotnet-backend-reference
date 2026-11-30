using System.Collections;
using System.Data;

namespace Directorate.Health.Tests.UnitTestFramework.Moq.Dapper;

/// <summary>
/// Taken from https://github.com/UnoSD/Moq.Dapper
/// </summary>
static class ObjectExtensions
{
    internal static DataTable ToDataTable(this object result, Type resultType)
    {
        switch (result)
        {
            case null:
                return Array.CreateInstance(resultType, 0).ToDataTable(resultType);
            case string resultString:
                return new[] { resultString }.ToDataTable(resultType);
            case IEnumerable results:
                if( resultType.IsArray )
                {
                    return new[] { result }.ToDataTable(resultType);
                }
                return results.ToDataTable((resultType.GenericTypeArguments.Length > 0 ? resultType.GenericTypeArguments : resultType.GetGenericArguments()).First());
            default:
                return new[] { result }.ToDataTable(resultType);
        }
    }
}
