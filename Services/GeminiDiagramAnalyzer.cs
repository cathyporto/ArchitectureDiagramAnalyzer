using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace ArchitectureDiagramAnalyzer.Services;

public class GeminiDiagramAnalyzer : IAiDiagramAnalyzer
{
    private readonly HttpClient _httpClient;
    private readonly GeminiOptions _options;

    public GeminiDiagramAnalyzer(HttpClient httpClient, IOptions<GeminiOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<string> AnalyzeAsync(string filePath, string contentType, CancellationToken cancellationToken = default)
    {
        var apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
            apiKey = _options.ApiKey;

        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("Configure a variável de ambiente GEMINI_API_KEY no appsettings.json.");

        var bytes = await File.ReadAllBytesAsync(filePath, cancellationToken);
        var base64 = Convert.ToBase64String(bytes);

        var prompt = """
        Você é um arquiteto de software sênior especializado em análise de diagramas de arquitetura.
        Analise o arquivo enviado, que pode ser uma imagem ou PDF contendo um diagrama.

        Gere um relatório técnico estruturado em Markdown com as seções abaixo:

        # Relatório Técnico de Arquitetura

        ## 1. Visão geral da arquitetura
        Descreva o tipo provável de arquitetura: monolito, camadas, microsserviços, serverless, orientada a eventos, cliente-servidor etc.

        ## 2. Componentes identificados
        Liste sistemas, serviços, bancos de dados, filas, APIs, gateways, usuários, integrações externas e infraestrutura.

        ## 3. Fluxo de comunicação
        Explique como os componentes parecem se comunicar.

        ## 4. Tecnologias aparentes
        Informe tecnologias, protocolos, bancos, cloud ou padrões identificados visualmente. Se não estiver claro, escreva "não identificado".

        ## 5. Pontos fortes
        Aponte boas decisões de arquitetura.

        ## 6. Riscos técnicos
        Identifique acoplamento, pontos únicos de falha, ausência de observabilidade, escalabilidade, disponibilidade ou complexidade excessiva.

        ## 7. Riscos de segurança
        Avalie autenticação, autorização, exposição de APIs, tráfego externo, dados sensíveis e segmentação.

        ## 8. Gargalos de performance
        Aponte possíveis gargalos.

        ## 9. Recomendações
        Sugira melhorias práticas e priorizadas.

        ## 10. Conclusão
        Dê uma conclusão objetiva.

        Regras:
        - Não invente tecnologias que não estejam visíveis.
        - Quando algo não puder ser identificado, diga explicitamente "não identificado".
        - Seja técnico, claro e útil.
        """;

        var request = new
        {
            contents = new[]
            {
                new
                {
                    parts = new object[]
                    {
                        new { text = prompt },
                        new
                        {
                            inline_data = new
                            {
                                mime_type = contentType,
                                data = base64
                            }
                        }
                    }
                }
            }
        };

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_options.Model}:generateContent?key={apiKey}";
        var response = await _httpClient.PostAsJsonAsync(url, request, cancellationToken);
        var responseText = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Erro ao chamar Gemini API: {response.StatusCode} - {responseText}");

        using var document = JsonDocument.Parse(responseText);
        var root = document.RootElement;

        var text = root
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        return text ?? "Não foi possível gerar análise.";
    }
}
