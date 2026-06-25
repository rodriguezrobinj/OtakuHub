using System;
using System.Collections.Generic;

namespace MangaReader.Core.Models;

public class Manga
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public required string Title { get; set; }
    public required string Url { get; set; }
    public string? CoverUrl { get; set; }
    public string? Synopsis { get; set; }
    public string? Author { get; set; }
    public List<string> Genres { get; set; } = new();
    public string SourceName { get; set; } = string.Empty; 
    public DateTime InitializedAt { get; set; } = DateTime.UtcNow;
}