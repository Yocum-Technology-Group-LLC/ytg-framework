using System.Collections.Generic;

namespace Ytg.Framework.Csla;

public interface IPagination<TUserId> : IYtgReadOnlyBase<TUserId>
{
    int TotalResults { get; set; }
    int PageNumber { get; set; }
    int TotalPages { get; set; }
    int PageSize { get; set; }
    IEnumerable<object> Results { get; set; }
}