namespace ArchitectureDiagramAnalyzer.Services;

public interface IAiDiagramAnalyzer
{
    Task<string> AnalyzeAsync(string filePath, string contentType, CancellationToken cancellationToken = default);
}
