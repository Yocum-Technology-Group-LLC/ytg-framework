using Dapper;
using System.Collections.Generic;
using System.Data;
using Ytg.Framework.ConnectionManager;

namespace Ytg.Framework.SqlServer.TypeHandlers;

public class GeometryTypeHandler : SqlMapper.TypeHandler<Geometry>
{
    public override Geometry Parse(object value)
    {
        var geometry = SqlGeometryTypeHandler.ToSqlGeometry(value);

        var pointCount = geometry.STNumPoints().Value;

        var allPoints = new List<double[]>(pointCount);
        for (var i = 1; i <= pointCount; i++)
        {
            var geometryPoint = geometry.STPointN(i);
            allPoints.Add(
                new double[]
                {
                    geometryPoint.STX.Value,
                    geometryPoint.STY.Value,
                });
        }

        return
            new Geometry
            {
                Type = geometry.STGeometryType().Value,
                Points = allPoints,
            };
    }

    public override void SetValue(IDbDataParameter parameter, Geometry value)
    {
        // TODO: Implement writing SqlGeometry data to DB if needed
    }
}
