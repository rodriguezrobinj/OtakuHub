using Microsoft.EntityFrameworkCore;
using MangaReader.Core.Models;
using System;
using System.IO;

namespace MangaReader.Infrastructure.Data;

public class AppDbContext : DbContext
{
    // Tablas de nuestra base de datos
    public DbSet<Manga> Mangas { get; set; } = null!;
    public DbSet<Chapter> Chapters { get; set; } = null!;

    public AppDbContext()
    {
        // Se asegura de que el archivo SQLite se cree físicamente si no existe
        Database.EnsureCreated();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Definir la ruta donde se guardará la base de datos en Windows (AppData/Local/MangaReader)
        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string dbFolder = Path.Combine(localAppData, "MangaReader");
        
        // Crear la carpeta si no existe
        Directory.CreateDirectory(dbFolder);
        
        // Definir el nombre del archivo de la base de datos
        string dbPath = Path.Combine(dbFolder, "manga_library.db");
        
        // Configurar Entity Framework para usar SQLite con esa ruta
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }
}