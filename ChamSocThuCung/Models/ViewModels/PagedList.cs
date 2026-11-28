namespace ChamSocThuCung.Models.ViewModels;

public record Pagination(int Page, int TotalPages);
public record PagedList<T>(IReadOnlyList<T> Items, Pagination Pagination);
