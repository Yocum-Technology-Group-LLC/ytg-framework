namespace Ytg.Framework.Csla;

public class PaginationOptions : IEquatable<PaginationOptions>
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }

    public bool Equals(PaginationOptions? other)
    {
        if (other is null)
        {
            return false;
        }

        return
            PageNumber == other.PageNumber &&
            PageSize == other.PageSize;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;

        return Equals(obj as PaginationOptions);
    }

    public override int GetHashCode()
    {
        var hashCode = 1699866386;
        hashCode = hashCode * -1521134295 + PageNumber.GetHashCode();
        hashCode = hashCode * -1521134295 + PageSize.GetHashCode();
        return hashCode;
    }
}