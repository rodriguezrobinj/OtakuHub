using System.Collections.Generic;
using System.Threading.Tasks;
using MangaReader.Core.Models;

namespace MangaReader.Core.Interfaces;

public interface IDatabaseService
{
    // Operaciones para la Biblioteca de Mangas
    Task<List<Manga>> GetLibraryMangasAsync();
    Task SaveMangaToLibraryAsync(Manga manga);
    Task RemoveMangaFromLibraryAsync(string mangaId);
    
    // Operaciones para el Historial y Seguimiento de Capítulos
    Task<List<Chapter>> GetChaptersForMangaAsync(string mangaId);
    Task SaveChaptersAsync(List<Chapter> chapters);
    Task UpdateChapterProgressAsync(string chapterId, bool isRead, int lastPageRead);
}