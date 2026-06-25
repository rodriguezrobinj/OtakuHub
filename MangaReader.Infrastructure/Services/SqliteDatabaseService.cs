using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MangaReader.Core.Interfaces;
using MangaReader.Core.Models;
using MangaReader.Infrastructure.Data;

namespace MangaReader.Infrastructure.Services;

public class SqliteDatabaseService : IDatabaseService
{
    public async Task<List<Manga>> GetLibraryMangasAsync()
    {
        using var context = new AppDbContext();
        return await context.Mangas.OrderBy(m => m.Title).ToListAsync();
    }

    public async Task SaveMangaToLibraryAsync(Manga manga)
    {
        using var context = new AppDbContext();
        // Evitamos duplicados antes de insertar
        if (!await context.Mangas.AnyAsync(m => m.Id == manga.Id || m.Url == manga.Url))
        {
            await context.Mangas.AddAsync(manga);
            await context.SaveChangesAsync();
        }
    }

    public async Task RemoveMangaFromLibraryAsync(string mangaId)
    {
        using var context = new AppDbContext();
        var manga = await context.Mangas.FindAsync(mangaId);
        if (manga != null)
        {
            context.Mangas.Remove(manga);
            
            // Eliminación en cascada manual de sus capítulos para mantener optimizada la BD
            var chapters = context.Chapters.Where(c => c.MangaId == mangaId);
            context.Chapters.RemoveRange(chapters);
            
            await context.SaveChangesAsync();
        }
    }

    public async Task<List<Chapter>> GetChaptersForMangaAsync(string mangaId)
    {
        using var context = new AppDbContext();
        return await context.Chapters
            .Where(c => c.MangaId == mangaId)
            .OrderByDescending(c => c.ChapterNumber)
            .ToListAsync();
    }

    public async Task SaveChaptersAsync(List<Chapter> chapters)
    {
        using var context = new AppDbContext();
        foreach (var chapter in chapters)
        {
            // Validamos por URL para no duplicar capítulos si la fuente se actualiza
            if (!await context.Chapters.AnyAsync(c => c.Url == chapter.Url))
            {
                await context.Chapters.AddAsync(chapter);
            }
        }
        await context.SaveChangesAsync();
    }

    public async Task UpdateChapterProgressAsync(string chapterId, bool isRead, int lastPageRead)
    {
        using var context = new AppDbContext();
        var chapter = await context.Chapters.FindAsync(chapterId);
        if (chapter != null)
        {
            chapter.IsRead = isRead;
            chapter.LastPageRead = lastPageRead;
            await context.SaveChangesAsync();
        }
    }
}