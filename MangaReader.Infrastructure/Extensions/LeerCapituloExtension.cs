using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HtmlAgilityPack;
using MangaReader.Core.Models;

namespace MangaReader.Infrastructure.Extensions;

public class LeerCapituloExtension : BaseMangaExtension
{
    public override string Name => "LeerCapitulo";
    // Nota: Si cambian de dominio en el futuro (ej. .com a .co), solo cambias esta línea
    public override string BaseUrl => "https://www.leercapitulo.co"; 
    public override string Language => "ES";

    public override async Task<List<Manga>> GetPopularMangasAsync(int page)
{
    var mangas = new List<Manga>();
    
    // Si es la página 1, cargamos el index principal donde están los "Últimos Capítulos Agregados"
    // Si son otras páginas, vamos al directorio paginado
    string url = page == 1 ? BaseUrl : $"{BaseUrl}/mangas?page={page}"; 
    
    HtmlDocument doc = await LoadHtmlAsync(url);

    // 1. Selector exacto basado en tu captura: la tarjeta es un div con la clase 'mainpage-manga'
    var nodes = doc.DocumentNode.SelectNodes("//div[contains(@class, 'mainpage-manga')]");

    if (nodes != null)
    {
        foreach (var node in nodes)
        {
            // 2. Buscamos el enlace (<a>) que envuelve la portada y la imagen (<img>)
            var aNode = node.SelectSingleNode(".//div[contains(@class, 'media-left')]//a");
            var imgNode = node.SelectSingleNode(".//img");

            if (aNode != null && imgNode != null)
            {
                // Extraemos el enlace del manga y lo volvemos absoluto
                string href = aNode.GetAttributeValue("href", string.Empty);
                if (!href.StartsWith("http")) href = BaseUrl + href;

                // 3. Bypass del Lazy Loading (Lozad): La imagen real está en data-src, no en src
                string cover = imgNode.GetAttributeValue("data-src", string.Empty);
                if (string.IsNullOrEmpty(cover)) cover = imgNode.GetAttributeValue("src", string.Empty);
                if (!string.IsNullOrEmpty(cover) && !cover.StartsWith("http")) cover = BaseUrl + cover;

                // 4. Extraemos el título del atributo 'alt' de la imagen (muy limpio y sin etiquetas HTML raras)
                string title = imgNode.GetAttributeValue("alt", string.Empty).Trim();

                if (!string.IsNullOrEmpty(title))
                {
                    mangas.Add(new Manga
                    {
                        Title = title,
                        Url = href,
                        CoverUrl = cover,
                        SourceName = this.Name
                    });
                }
            }
        }
    }
    return mangas;
}

    public override async Task<List<Chapter>> GetChaptersAsync(string mangaUrl)
    {
        var chapters = new List<Chapter>();
        HtmlDocument doc = await LoadHtmlAsync(mangaUrl);

        // 1. Selector principal: Buscamos las clases de listas de capítulos más comunes
        var nodes = doc.DocumentNode.SelectNodes("//div[contains(@class, 'chapter-list')]//a | //ul[contains(@class, 'chapter-list')]//a | //div[contains(@class, 'chapters')]//a | //div[@id='chapter-list']//a");

        // 2. Plan B (Rescate infalible): Si cambiaron las clases, buscamos literalmente cualquier enlace que diga "Capitulo"
        if (nodes == null || nodes.Count == 0)
        {
            nodes = doc.DocumentNode.SelectNodes("//a[contains(translate(text(), 'CAPITULO', 'capitulo'), 'capitulo') or contains(@class, 'chapter')]");
        }

        if (nodes != null)
        {
            // Usamos un HashSet para evitar agregar capítulos duplicados por accidente
            var uniqueUrls = new HashSet<string>();

            foreach (var node in nodes)
            {
                string href = node.GetAttributeValue("href", string.Empty);
                
                // Evitamos enlaces vacíos, botones de redes sociales o anclas
                if (string.IsNullOrEmpty(href) || href.Contains("#") || href.Contains("facebook.com")) continue;

                if (!href.StartsWith("http")) href = BaseUrl + href;

                if (uniqueUrls.Add(href)) // Solo entra si la URL no ha sido agregada antes
                {
                    // Limpiamos el texto para quitar saltos de línea y etiquetas HTML extrañas
                    string title = System.Net.WebUtility.HtmlDecode(node.InnerText.Trim());
                    if (string.IsNullOrWhiteSpace(title)) title = node.GetAttributeValue("title", "Capítulo");

                    chapters.Add(new Chapter
                    {
                        Title = title,
                        Url = href,
                        ChapterNumber = ParseChapterNumber(title)
                    });
                }
            }
        }
        
        // Normalmente las páginas ponen el último capítulo arriba. 
        // Descomenta esta línea si quieres que el Capítulo 1 salga de primero en tu lista:
        // chapters.Reverse();

        return chapters;
    }

    public override async Task<List<string>> GetPageImagesAsync(string chapterUrl)
    {
        var imageUrls = new List<string>();

        // 1. Configuración del cliente para simular un navegador real
        var handler = new System.Net.Http.HttpClientHandler 
        { 
            UseCookies = true, 
            CookieContainer = new System.Net.CookieContainer(), // Contenedor explícito
            AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate 
        };
        using var client = new System.Net.Http.HttpClient(handler);
        client.DefaultRequestHeaders.Clear(); // Limpia cabeceras por defecto
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/126.0.0.0 Safari/537.36");
        client.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,*/*;q=0.8");
        client.DefaultRequestHeaders.Add("Accept-Language", "es-ES,es;q=0.9,en;q=0.8");
        client.DefaultRequestHeaders.Add("Connection", "keep-alive");
        client.DefaultRequestHeaders.Add("Referer", BaseUrl + "/");

        string rawHtml = await client.GetStringAsync(chapterUrl);
        var doc = new HtmlAgilityPack.HtmlDocument();
        doc.LoadHtml(rawHtml);

        // 2. Extracción de datos crudos
        string orderMeta = doc.DocumentNode.SelectSingleNode("//meta[@property='ad:check']")?.GetAttributeValue("content", "");
        string arrayData = doc.DocumentNode.SelectSingleNode("//*[@id='array_data']")?.InnerText;

        if (string.IsNullOrWhiteSpace(arrayData) || string.IsNullOrWhiteSpace(orderMeta))
        {
            System.Diagnostics.Debug.WriteLine("[ERROR] array_data o ad:check no encontrados.");
            return imageUrls;
        }

        // 3. BUSCADOR EVOLUTIVO: Reintento para atrapar scripts inyectados dinámicamente
        string dataScript = null;
        int reintentos = 0;
        while (reintentos < 3 && dataScript == null)
        {
            var scriptNodes = doc.DocumentNode.SelectNodes("//script[contains(@src, '/assets/') and contains(@src, '.js')]");
            if (scriptNodes != null)
            {
                foreach (var script in scriptNodes.Reverse())
                {
                    string scriptUrl = script.GetAttributeValue("src", "");
                    if (!scriptUrl.StartsWith("http")) scriptUrl = BaseUrl + scriptUrl;

                    string scriptContent = await client.GetStringAsync(scriptUrl);
                    if (scriptContent.Contains("#array_data"))
                    {
                        dataScript = scriptContent;
                        break;
                    }
                }
            }

            if (dataScript == null)
            {
                reintentos++;
                await System.Threading.Tasks.Task.Delay(1000); // Pausa estratégica
            }
        }

        if (dataScript == null) return imageUrls;

        // 4. Extracción de Llaves y Desencriptación
        var keyRegex = new System.Text.RegularExpressions.Regex(@"'([A-Z0-9]{62})'", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        var matches = keyRegex.Matches(dataScript);
        if (matches.Count < 2) return imageUrls;

        string key1 = matches[0].Groups[1].Value;
        string key2 = matches[1].Groups[1].Value;

        var decodeRegex = new System.Text.RegularExpressions.Regex("[A-Z0-9]", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        string encodedUrls = decodeRegex.Replace(arrayData, match =>
        {
            int index = key2.IndexOf(match.Value, StringComparison.Ordinal);
            return index != -1 ? key1[index].ToString() : match.Value;
        });

        // Relleno Base64
        encodedUrls = encodedUrls.Trim();
        int mod4 = encodedUrls.Length % 4;
        if (mod4 > 0) encodedUrls += new string('=', 4 - mod4);

        byte[] dataBytes = Convert.FromBase64String(encodedUrls);
        string[] urlList = System.Text.Encoding.UTF8.GetString(dataBytes).Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

        // 5. Ordenamiento final
        var orderRegex = new System.Text.RegularExpressions.Regex("[^\\d]+");
        string[] orderArray = orderRegex.Replace(orderMeta, "-").Split(new[] { '-' }, StringSplitOptions.RemoveEmptyEntries);

        bool useReversedString = orderArray.Contains("01");
        foreach (var order in orderArray)
        {
            int index = useReversedString ? int.Parse(new string(order.ToCharArray().Reverse().ToArray())) : int.Parse(order);
            if (index < urlList.Length) imageUrls.Add(urlList[index]);
        }

        imageUrls.Reverse(); // Patrón Mihon
        // Justo antes del return
        System.Diagnostics.Debug.WriteLine($"[DEBUG] URLs encontradas: {imageUrls.Count}");
        foreach(var url in imageUrls) {
            System.Diagnostics.Debug.WriteLine($"[URL] {url}");
        }
        return imageUrls;
    }

    // Métodos para futuras implementaciones (Barra de búsqueda en la app)
    public override Task<Manga> GetMangaDetailsAsync(string mangaUrl) => throw new NotImplementedException();

    private double ParseChapterNumber(string text)
    {
        return double.TryParse(System.Text.RegularExpressions.Regex.Match(text, @"\d+(\.\d+)?").Value, out double result) ? result : 0;
    }
    
    public override async Task<List<Manga>> SearchMangaAsync(string query, int page)
    {
        var mangas = new List<Manga>();
        
        // 1. Formateamos el texto: La API usa '+' en lugar de espacios (ej. "One+piece")
        string formattedQuery = Uri.EscapeDataString(query).Replace("%20", "+");
        
        // 2. El endpoint secreto que descubriste
        string apiUrl = $"{BaseUrl}/search-autocomplete?term={formattedQuery}"; 
        
        try
        {
            // 3. Simulamos una petición silenciosa de navegador
            using var client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
            client.DefaultRequestHeaders.Add("Referer", BaseUrl + "/");
            client.DefaultRequestHeaders.Add("X-Requested-With", "XMLHttpRequest"); // Cabecera clave para AJAX

            string jsonResponse = await client.GetStringAsync(apiUrl);

            // 4. Convertimos el texto en un Objeto JSON dinámico
            var jsonArray = System.Text.Json.Nodes.JsonNode.Parse(jsonResponse)?.AsArray();

            if (jsonArray != null)
            {
                foreach (var item in jsonArray)
                {
                    // 💡 MAGIA JSON: Buscamos las llaves más comunes que usan los CMS de manga.
                    string title = item["label"]?.ToString() ?? item["title"]?.ToString() ?? item["value"]?.ToString() ?? "Sin Título";
                    string link = item["link"]?.ToString() ?? item["url"]?.ToString() ?? "";
                    string cover = item["thumbnail"]?.ToString() ?? item["image"]?.ToString() ?? "";

                    if (!string.IsNullOrEmpty(link))
                    {
                        // Aseguramos que los links sean absolutos
                        if (!link.StartsWith("http")) link = BaseUrl + link;
                        if (!string.IsNullOrEmpty(cover) && !cover.StartsWith("http")) cover = BaseUrl + cover;

                        mangas.Add(new Manga
                        {
                            Title = title.Trim(),
                            Url = link,
                            CoverUrl = cover,
                            SourceName = this.Name
                        });
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[API Error] Búsqueda fallida: {ex.Message}");
        }

        return mangas;
    }
}