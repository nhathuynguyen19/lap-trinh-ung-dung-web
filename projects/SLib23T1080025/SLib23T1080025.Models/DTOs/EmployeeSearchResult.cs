namespace SLib23T1080025.Models.DTOs;
public sealed class EmployeeSearchResult
{
    public IReadOnlyList<EmployeeDTO> Items { get; init; } = Array.Empty<EmployeeDTO>();
    public int TotalCount { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
}
