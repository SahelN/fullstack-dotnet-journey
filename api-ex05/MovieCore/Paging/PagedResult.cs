namespace MovieCore.Paging;

public class PaginationMetadata
{
    public int TotalItems { get; }
    public int CurrentPage { get; }
    public int TotalPages { get; }
    public int PageSize { get; }

    public PaginationMetadata(int totalItems, int currentPage, int pageSize)
    {
        TotalItems = totalItems;
        CurrentPage = currentPage;
        PageSize = pageSize;
        TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
    }
}

public class PagedResult<T>
{
    public IEnumerable<T> Data { get; }
    public PaginationMetadata Meta { get; }

    public PagedResult(IEnumerable<T> data, PaginationMetadata meta)
    {
        Data = data;
        Meta = meta;
    }
}