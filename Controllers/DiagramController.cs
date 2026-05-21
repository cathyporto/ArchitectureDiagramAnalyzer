using ArchitectureDiagramAnalyzer.Data;
using ArchitectureDiagramAnalyzer.Models;
using ArchitectureDiagramAnalyzer.Services;
using Markdig;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArchitectureDiagramAnalyzer.Controllers;

public class DiagramController : Controller
{
    private readonly AppDbContext _context;
    private readonly IAiDiagramAnalyzer _analyzer;
    private readonly IReportPdfService _reportPdfService;
    private readonly IWebHostEnvironment _environment;

    private static readonly string[] AllowedContentTypes =
    {
        "image/png", "image/jpeg", "image/jpg", "image/webp", "application/pdf"
    };

    public DiagramController(
        AppDbContext context,
        IAiDiagramAnalyzer analyzer,
        IReportPdfService reportPdfService,
        IWebHostEnvironment environment)
    {
        _context = context;
        _analyzer = analyzer;
        _reportPdfService = reportPdfService;
        _environment = environment;
    }

    public async Task<IActionResult> Index()
    {
        var analyses = await _context.DiagramAnalyses
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return View(analyses);
    }

    [HttpGet]
    public IActionResult Upload() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            ModelState.AddModelError(string.Empty, "Selecione um arquivo.");
            return View();
        }

        if (!AllowedContentTypes.Contains(file.ContentType))
        {
            ModelState.AddModelError(string.Empty, "Formato não permitido. Use PNG, JPG, WEBP ou PDF.");
            return View();
        }

        if (file.Length > 7 * 1024 * 1024)
        {
            ModelState.AddModelError(string.Empty, "Para envio inline ao Gemini, use arquivos de até 7 MB.");
            return View();
        }

        var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadsPath);

        var extension = Path.GetExtension(file.FileName);
        var storedFileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(uploadsPath, storedFileName);

        await using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var analysis = new DiagramAnalysis
        {
            OriginalFileName = file.FileName,
            StoredFileName = storedFileName,
            FilePath = filePath,
            ContentType = file.ContentType,
            FileSize = file.Length,
            Status = "Processando"
        };

        _context.DiagramAnalyses.Add(analysis);
        await _context.SaveChangesAsync();

        try
        {
            var report = await _analyzer.AnalyzeAsync(filePath, file.ContentType);
            analysis.TechnicalReportMarkdown = report;
            analysis.Status = "Concluído";
        }
        catch (Exception ex)
        {
            analysis.Status = "Erro";
            analysis.ErrorMessage = ex.Message;
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = analysis.Id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var analysis = await _context.DiagramAnalyses.FindAsync(id);
        if (analysis == null) return NotFound();

        ViewBag.ReportHtml = Markdown.ToHtml(analysis.TechnicalReportMarkdown ?? string.Empty);
        return View(analysis);
    }

    public async Task<IActionResult> DownloadPdf(int id)
    {
        var analysis = await _context.DiagramAnalyses.FindAsync(id);
        if (analysis == null) return NotFound();

        var pdf = _reportPdfService.Generate(analysis);
        var fileName = $"relatorio-arquitetura-{analysis.Id}.pdf";
        return File(pdf, "application/pdf", fileName);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var analysis = await _context.DiagramAnalyses.FindAsync(id);
        if (analysis == null) return NotFound();

        if (System.IO.File.Exists(analysis.FilePath))
            System.IO.File.Delete(analysis.FilePath);

        _context.DiagramAnalyses.Remove(analysis);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
