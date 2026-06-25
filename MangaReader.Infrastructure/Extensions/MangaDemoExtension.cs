using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HtmlAgilityPack;
using MangaReader.Core.Models;

namespace MangaReader.Infrastructure.Extensions;

public class MangaDemoExtension : BaseMangaExtension
{
    public override string Name => "MangaDemo en Español";
    public override string BaseUrl => "https://ejemplo-manga-url.com"; // URL ficticia para diseño estructural
    public override string Language => "ES";

    public override async Task<List<Manga>> GetPopularMangasAsync(int page)
    {
        var mangas = new List<Manga>();
        // Ejemplo de URL paginada: https://ejemplo-manga-url.com/populares?page=1
        string url = $"{BaseUrl}/populares?page={page}";
        
        HtmlDocument doc = await LoadHtmlAsync(url);

        // Supongamos que en el HTML, cada manga está dentro de un <div class="manga-item">
        var nodes = doc.DocumentNode.SelectNodes("//div[contains(@class, 'manga-item')]");

        if (nodes != null)
        {
            foreach (var node in nodes)
            {
                // Extraemos el título, el enlace y la portada usando selectores XPath relativos (.)
                var titleNode = node.SelectSingleNode(".//h3[@class='title']/a");
                var imgNode = node.SelectSingleNode(".//img");

                if (titleNode != null)
                {
                    mangas.Add(new Manga
                    {
                        Title = titleNode.InnerText.Trim(),
                        Url = titleNode.GetAttributeValue("href", string.Empty),
                        CoverUrl = imgNode?.GetAttributeValue("src", string.Empty),
                        SourceName = this.Name
                    });
                }
            }
        }

        return mangas;
    }

    public override async Task<List<Chapter>> GetChaptersAsync(string mangaUrl)
    {
        var chapters = new List<Chapter>();
        HtmlDocument doc = await LoadHtmlAsync(mangaUrl);

        // Supongamos que los capítulos están en una lista <ul class="chapters-list"><li class="chapter-item">
        var nodes = doc.DocumentNode.SelectNodes("//li[contains(@class, 'chapter-item')]");

        if (nodes != null)
        {
            foreach (var node in nodes)
            {
                var aNode = node.SelectSingleNode(".//a");
                if (aNode != null)
                {
                    chapters.Add(new Chapter
                    {
                        Title = aNode.InnerText.Trim(),
                        Url = aNode.GetAttributeValue("href", string.Empty),
                        ChapterNumber = ParseChapterNumber(aNode.InnerText)
                    });
                }
            }
        }

        return chapters;
    }

    public override async Task<List<string>> GetPageImagesAsync(string chapterUrl)
    {
        var imageUrls = new List<string>();
        HtmlDocument doc = await LoadHtmlAsync(chapterUrl);

        // Supongamos que el visor de la web tiene las imágenes dentro de un <div id="array-images"><img class="page">
        var nodes = doc.DocumentNode.SelectNodes("//div[@id='array-images']//img");

        if (nodes != null)
        {
            foreach (var node in nodes)
            {
                string imgUrl = node.GetAttributeValue("src", string.Empty);
                if (!string.IsNullOrEmpty(imgUrl))
                {
                    imageUrls.Add(imgUrl);
                }
            }
        }

        return imageUrls;
    }

    public override Task<Manga> GetMangaDetailsAsync(string mangaUrl) => throw new NotImplementedException();
    public override Task<List<Manga>> SearchMangaAsync(string query, int page) => throw new NotImplementedException();

    // Método auxiliar para limpiar texto y extraer el número del capítulo (Ej: "Capítulo 42.5" -> 42.5)
    private double ParseChapterNumber(string text)
    {
        // Lógica de extracción numérica simple por ahora
        return double.TryParse(System.Text.RegularExpressions.Regex.Match(text, @"\d+(\.\d+)?").Value, out double result) ? result : 0;
    }
}