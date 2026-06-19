namespace Ytg.Framework.Csla;

public interface IPaginatedReadOnlyListBase<T, TUserId> : IYtgReadOnlyListBase<T, TUserId>
{
    IPagination<TUserId> PaginationObject { get; }
}