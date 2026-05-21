using ArchitectureDiagramAnalyzer.Models;

namespace ArchitectureDiagramAnalyzer.Services;

public interface IReportPdfService
{
    byte[] Generate(DiagramAnalysis analysis);
}
