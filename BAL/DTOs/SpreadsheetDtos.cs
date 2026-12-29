namespace BAL.DTOs;

public sealed record StudentImportResultDto(int ImportedCount, IReadOnlyList<string> Errors);
