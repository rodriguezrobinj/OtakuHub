using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MangaReader.Core.Interfaces;
using MangaReader.Core.Models;

namespace MangaReader.Core.ViewModels;

public partial class MangaDetailViewModel : ObservableObject
{
    private readonly IExtensionManager _extensionManager;
    private readonly IDatabaseService _databaseService;
    private Manga? _currentManga;

    [ObservableProperty]
    private string _mangaTitle = "Cargando...";

    // Cambiado a string? inicializado en null para proteger el motor de renderizado de Windows
    [ObservableProperty]
    private string? _mangaCoverUrl = null;

    [ObservableProperty]
    private string _mangaSourceName = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    public ObservableCollection<Chapter> Chapters { get; } = new();

    public MangaDetailViewModel(IExtensionManager extensionManager, IDatabaseService databaseService)
    {
        _extensionManager = extensionManager;
        _databaseService = databaseService;
    }

    public void Initialize(Manga manga)
    {
        _currentManga = manga;
        MangaTitle = manga.Title;
        
        // Si el CoverUrl está vacío o es nulo, le pasamos null explícito a XAML
        MangaCoverUrl = string.IsNullOrEmpty(manga.CoverUrl) ? null : manga.CoverUrl;
        MangaSourceName = manga.SourceName;
    }

    [RelayCommand]
    public async Task LoadMangaDetailsAsync()
    {
        if (_currentManga == null || IsLoading) return;

        IsLoading = true;
        Chapters.Clear();

        try
        {
            var extension = _extensionManager.GetAvailableExtensions()
                .FirstOrDefault(e => e.Name == _currentManga.SourceName);

            if (extension != null)
            {
                // Aquí se ejecuta la segunda petición HTTP a la página interna
                var webChapters = await extension.GetChaptersAsync(_currentManga.Url);
                var dbChapters = await _databaseService.GetChaptersForMangaAsync(_currentManga.Id);

                foreach (var webChapter in webChapters)
                {
                    webChapter.MangaId = _currentManga.Id;

                    var existingDbChapter = dbChapters.FirstOrDefault(c => c.Url == webChapter.Url);
                    if (existingDbChapter != null)
                    {
                        webChapter.Id = existingDbChapter.Id;
                        webChapter.IsRead = existingDbChapter.IsRead;
                        webChapter.LastPageRead = existingDbChapter.LastPageRead;
                    }

                    Chapters.Add(webChapter);
                }

                await _databaseService.SaveChaptersAsync(Chapters.ToList());
            }
        }
        catch (Exception ex)
        {
            // Captura cualquier error de scraping o red sin tumbar la aplicación
            System.Diagnostics.Debug.WriteLine($"[MangaReader Error] Fallo en extracción interna: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }
}