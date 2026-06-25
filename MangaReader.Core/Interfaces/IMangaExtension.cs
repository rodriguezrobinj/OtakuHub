using System.Collections.Generic;
using System.Threading.Tasks;
using MangaReader.Core.Models;

namespace MangaReader.Core.Interfaces;

public interface IMangaExtension
{
    string Name { get; }
    string BaseUrl { get; }
    string Language { get; }

    // Métodos obligatorios que toda fuente de manga deberá tener
    Task<List<Manga>> GetPopularMangasAsync(int page);
    Task<List<Manga>> SearchMangaAsync(string query, int page);
    Task<Manga> GetMangaDetailsAsync(string mangaUrl);
    Task<List<Chapter>> GetChaptersAsync(string mangaUrl);
    Task<List<string>> GetPageImagesAsync(string chapterUrl);
}