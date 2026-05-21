# Architecture Diagram Analyzer

Sistema em ASP.NET Core MVC .NET 8 para receber diagramas de arquitetura em imagem ou PDF, enviar para IA multimodal e gerar relatório técnico estruturado.

## Funcionalidades

- Upload de PNG, JPG, WEBP ou PDF
- Persistência com SQLite + Entity Framework Core
- Análise automática com Gemini API
- Relatório técnico em Markdown/HTML
- Exportação simples em PDF com QuestPDF
- Histórico de análises

## Requisitos

- .NET SDK 8
- Chave gratuita ou paga da Gemini API

## Configurar a chave da IA
### Windows PowerShell

```powershell
setx GEMINI_API_KEY "SUA_CHAVE_AQUI"
```

Feche e abra o terminal depois de executar o comando.

### Linux/macOS

```bash
export GEMINI_API_KEY="SUA_CHAVE_AQUI"
```

Alternativa para teste local: editar `appsettings.json`:

```json
"Gemini": {
  "ApiKey": "SUA_CHAVE_AQUI",
  "Model": "gemini-2.5-flash"
}
```

## Executar

```bash
dotnet restore
dotnet run
```

Acesse a URL exibida no terminal.

## Observações importantes

- O limite de upload foi configurado para 7 MB por segurança e compatibilidade com envio inline.

## Estrutura

```text
Controllers/DiagramController.cs
Data/AppDbContext.cs
Models/DiagramAnalysis.cs
Services/GeminiDiagramAnalyzer.cs
Services/ReportPdfService.cs
Views/Diagram/Index.cshtml
Views/Diagram/Upload.cshtml
Views/Diagram/Details.cshtml
```