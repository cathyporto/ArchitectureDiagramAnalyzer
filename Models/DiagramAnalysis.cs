using System.ComponentModel.DataAnnotations;

namespace ArchitectureDiagramAnalyzer.Models;

public class DiagramAnalysis
{
    public int Id { get; set; }

    [Display(Name = "Nome original")]
    public string OriginalFileName { get; set; } = string.Empty;

    public string StoredFileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public string Status { get; set; } = "Pendente";
    public string? ErrorMessage { get; set; }

    public string? ArchitectureOverview { get; set; }
    public string? IdentifiedComponents { get; set; }
    public string? CommunicationFlow { get; set; }
    public string? Risks { get; set; }
    public string? Recommendations { get; set; }
    public string? TechnicalReportMarkdown { get; set; }
}
