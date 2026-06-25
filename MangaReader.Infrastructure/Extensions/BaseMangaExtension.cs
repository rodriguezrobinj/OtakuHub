using System;
using System.Net.Http;
using System.Threading.Tasks;
using HtmlAgilityPack;
using MangaReader.Core.Interfaces;

namespace MangaReader.Infrastructure.Extensions;

public abstract class BaseMangaExtension : IMangaExtension
{
    public abstract string Name { get; }
    public abstract string BaseUrl { get; }
    public abstract string Language { get; }

    protected readonly HttpClient HttpClient;

    protected BaseMangaExtension()
    {
        // Configuración profesional de HttpClient para simular un navegador real
        var handler = new HttpClientHandler
        {
            AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
        };

        HttpClient = new HttpClient(handler);
        HttpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
        HttpClient.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,*/ *;q=0.8");
    }

    // Método utilitario asíncrono para descargar y parsear el HTML de cualquier URL
    protected async Task<HtmlDocument> LoadHtmlAsync(string url)
    {
        try
        {
            var html = await HttpClient.GetStringAsync(url);
            var doc = new HtmlDocument();
            doc.LoadHtml(html);
            return doc;
        }
        catch (HttpRequestException ex)
        {
            // Aquí se podría capturar si Cloudflare bloquea la petición (403 Forbidden)
            throw new Exception($"Error de conexión con la fuente {Name}: {ex.Message}");
        }
    }

    // Métodos abstractos que heredarán las extensiones reales
    public abstract Task<System.Collections.Generic.List<Core.Models.Manga>> GetPopularMangasAsync(int page);
    public abstract Task<System.Collections.Generic.List<Core.Models.Manga>> SearchMangaAsync(string query, int page);
    public abstract Task<Core.Models.Manga> GetMangaDetailsAsync(string mangaUrl);
    public abstract Task<System.Collections.Generic.List<Core.Models.Chapter>> GetChaptersAsync(string mangaUrl);
    public abstract Task<System.Collections.Generic.List<string>> GetPageImagesAsync(string chapterUrl);
}