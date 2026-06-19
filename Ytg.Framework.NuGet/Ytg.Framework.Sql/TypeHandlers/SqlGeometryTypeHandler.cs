using Dapper;
using Microsoft.SqlServer.Types;
using System.Data;
using System.IO;

namespace Ytg.Framework.SqlServer.TypeHandlers;

public class SqlGeometryTypeHandler : SqlMapper.TypeHandler<SqlGeometry>
{
    public override SqlGeometry Parse(object value)
    {
        return ToSqlGeometry(value);
    }

    public override void SetValue(IDbDataParameter parameter, SqlGeometry value)
    {
        // TODO: Implement writing SqlGeometry data to DB if needed
    }

    public static SqlGeometry ToSqlGeometry(object value)
    {
        if (value is byte[] byteArray)
        {
            using (var stream = new MemoryStream(byteArray))
            using (var reader = new BinaryReader(stream))
            {
                var geom = new SqlGeometry();
                geom.Read(reader);

                return geom;
            }
        }

        return null;
    }
}
