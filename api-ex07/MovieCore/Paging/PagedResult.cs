namespace MovieCore.Paging;

/// <summary>
/// Information about the current page and the whole result.
/// </summary>
public class PaginationMetadata
{
    /// <summary>Total number of items that match the query.</summary>
    public int TotalItems { get; }
    /// <summary>The page that is returned.</summary>
    public int CurrentPage { get; }
    /// <summary>Total number of pages.</summary>
    public int TotalPages { get; }
    /// <summary>Number of items per page.</summary>
    public int PageSize { get; }

    public PaginationMetadata(int totalItems, int currentPage, int pageSize)
    {
        TotalItems = totalItems;
        CurrentPage = currentPage;
        PageSize = pageSize;
        TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
    }
}

/// <summary>
/// One page of items together with paging metadata.
/// </summary>
/// <typeparam name="T">The type of the items.</typeparam>
public class PagedResult<T>
{
    /// <summary>The items on this page.</summary>
    public IEnumerable<T> Data { get; }
    /// <summary>Paging information.</summary>
    public PaginationMetadata Meta { get; }

    public PagedResult(IEnumerable<T> data, PaginationMetadata meta)
    {
        Data = data;
        Meta = meta;
    }
}