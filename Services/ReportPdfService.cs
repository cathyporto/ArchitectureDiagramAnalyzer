using ArchitectureDiagramAnalyzer.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ArchitectureDiagramAnalyzer.Services;

public class ReportPdfService : IReportPdfService
{
    public byte[] Generate(DiagramAnalysis analysis)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(40);
                page.Size(PageSizes.A4);
                page.DefaultTextStyle(x => x.FontSize(11));

                page.Header().Column(col =>
                {
                    col.Item().Text("Relatório Técnico de Arquitetura").FontSize(20).Bold();
                    col.Item().Text($"Arquivo: {analysis.OriginalFileName}");
                    col.Item().Text($"Data: {analysis.CreatedAt:dd/MM/yyyy HH:mm}");
                });

                page.Content().PaddingVertical(20).Text(analysis.TechnicalReportMarkdown ?? "Relatório indisponível.");

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Página ");
                    x.CurrentPageNumber();
                    x.Span(" de ");
                    x.TotalPages();
                });
            });
        }).GeneratePdf();
    }
}
