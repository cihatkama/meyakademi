namespace MeyAkademi.BuildingBlocks.Contracts;

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount);
