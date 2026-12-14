namespace FinalExam.Models;

public interface IPagedResult
{
    int Page { get; }
    int PageSize { get; }
    int TotalCount { get; }
    int TotalPages { get; }
    bool HasPrevious { get; }
    bool HasNext { get; }
}

public class PagedResult<T> : List<T>, IPagedResult
{
    public int Page { get; }
    public int PageSize { get; }
    public int TotalCount { get; }

    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;

    public PagedResult(IEnumerable<T> items, int totalCount, int page, int pageSize)
    {
        TotalCount = totalCount;
        Page = page < 1 ? 1 : page;
        PageSize = pageSize < 1 ? 1 : pageSize;
        AddRange(items);
    }
}

public class PagerViewModel
{
    public int Page { get; set; } = 1;
    public int TotalPages { get; set; }
    public string BasePath { get; set; } = string.Empty;
    public Dictionary<string, string?> Query { get; set; } = new();

    public static PagerViewModel Create(IPagedResult result, string basePath, Dictionary<string, string?>? query = null)
        => new()
        {
            Page = result.Page,
            TotalPages = result.TotalPages,
            BasePath = basePath,
            Query = query ?? new Dictionary<string, string?>()
        };
}
