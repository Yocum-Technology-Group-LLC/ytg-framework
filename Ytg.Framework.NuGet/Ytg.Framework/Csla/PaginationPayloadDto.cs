using System.Collections.Generic;

namespace Ytg.Framework.Csla;

public class PaginationPayloadDto<E>
{
    public required PaginationDto PaginationObject { get; set; }

    public required IEnumerable<E> Results { get; set; }
}