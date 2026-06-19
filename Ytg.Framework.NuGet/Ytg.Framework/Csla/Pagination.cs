using Csla;
using System.Collections.Generic;

namespace Ytg.Framework.Csla;

public class Pagination<TUserId> : ReadOnlyBase<Pagination<TUserId>>, IPagination<TUserId>
{
    public int TotalResults
    {
        get { return ReadProperty(TotalResultsProperty); }
        set { LoadProperty(TotalResultsProperty, value); }
    }
    public static readonly PropertyInfo<int> TotalResultsProperty = RegisterProperty<int>(c => c.TotalResults);

    public int PageNumber
    {
        get { return ReadProperty(PageNumberProperty); }
        set { LoadProperty(PageNumberProperty, value); }
    }
    public static readonly PropertyInfo<int> PageNumberProperty = RegisterProperty<int>(c => c.PageNumber);

    public int TotalPages
    {
        get { return ReadProperty(TotalPagesProperty); }
        set { LoadProperty(TotalPagesProperty, value); }
    }
    public static readonly PropertyInfo<int> TotalPagesProperty = RegisterProperty<int>(c => c.TotalPages);

    public int PageSize
    {
        get { return ReadProperty(PageSizeProperty); }
        set { LoadProperty(PageSizeProperty, value); }
    }
    public static readonly PropertyInfo<int> PageSizeProperty = RegisterProperty<int>(c => c.PageSize);

    public IEnumerable<object> Results
    {
        get { return ReadProperty(ResultsProperty) ?? []; }
        set { LoadProperty(ResultsProperty, value); }
    }
    public static readonly PropertyInfo<IEnumerable<object>> ResultsProperty = RegisterProperty<IEnumerable<object>>(c => c.Results);

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode",
        Justification = "This method is called indirectly by the CSLA.NET DataPortal.")]
    [FetchChild]
    private void Child_Fetch(PaginationDto dto)
    {
        FetchData(dto);
    }

    private void FetchData(PaginationDto dto)
    {
        this.PageNumber = dto.PageNumber;
        this.PageSize = dto.PageSize;
        this.TotalPages = dto.TotalPages;
        this.TotalResults = dto.TotalResults;

        this.Results = dto.Results;
    }
}