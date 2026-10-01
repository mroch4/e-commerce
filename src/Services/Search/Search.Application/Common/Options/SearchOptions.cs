namespace Search.Application.Common.Options;

public sealed class SearchOptions
{
    public const string SectionName = "Search";

    public int DefaultPageSize { get; set; } = 20;

    public int MaxPageSize { get; set; } = 100;
}
