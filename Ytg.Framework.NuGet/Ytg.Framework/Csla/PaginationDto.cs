using System.Collections.Generic;

namespace Ytg.Framework.Csla;

public class PaginationDto
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalResults { get; set; }

    public int TotalPages
    {
        get
        {
            if (this.PageSize == 0)
                return 0;

            return (this.TotalResults / this.PageSize) +
                ((this.TotalResults % this.PageSize != 0)
                    ? 1
                    : 0);
        }
    }

    public IEnumerable<object> Results { get; set; } = [];

    public static PaginationDto Default =>
        new PaginationDto
        {
            PageNumber = 1,
            PageSize = 20000,
        };
}