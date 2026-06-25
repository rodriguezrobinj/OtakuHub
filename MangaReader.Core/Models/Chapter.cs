using System;

namespace MangaReader.Core.Models;

public class Chapter
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string MangaId { get; set; } = null!;
    public required string Title { get; set; }
    public required string Url { get; set; }
    public double ChapterNumber { get; set; }
    public DateTime UploadedAt { get; set; }
    public bool IsRead { get; set; }
    public int LastPageRead { get; set; }
}