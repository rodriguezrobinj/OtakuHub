using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MangaReader.Core.Interfaces;
using MangaReader.Core.Models;

namespace MangaReader.Core.ViewModels;

public partial class ExploreViewModel : ObservableObject
{
    private readonly IExtensionManager _extensionManager;
    private readonly IDatabaseService _databaseService;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private IMangaExtension? _selectedExtension;

    public ObservableCollection<IMangaExtension> AvailableExtensions { get; } = new();
    public ObservableCollection<Manga> ExploreMangas { get; } = new();

    public ExploreViewModel(IExtensionManager extensionManager, IDatabaseService databaseService)
    {
        _extensionManager = extensionManager;
        _databaseService = databaseService;
        
        // Cargar las extensiones al abrir la pantalla
        LoadExtensions();
    }

    private void LoadExtensions()
    {
        var extensions = _extensionManager.GetAvailableExtensions();
        foreach (var ext in extensions)
        {
            AvailableExtensions.Add(ext);
        }
        
        // Seleccionar la primera extensión por defecto
        SelectedExtension = AvailableExtensions.FirstOrDefault();
    }

    // Este comando se ejecutará para hacer Web Scraping de la página seleccionada
    [RelayCommand]
    public async Task LoadMangasAsync()
    {
        if (SelectedExtension == null || IsLoading) return;

        IsLoading = true;
        ExploreMangas.Clear();

        try
        {
            // Ejecutamos el método de Scraping que programamos (página 1 de los populares)
            var mangas = await SelectedExtension.GetPopularMangasAsync(1);
            
            foreach (var manga in mangas)
            {
                ExploreMangas.Add(manga);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error haciendo scraping: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    // Este comando guardará el manga en la base de datos local
    [RelayCommand]
    public async Task AddToLibraryAsync(Manga manga)
    {
        if (manga == null) return;
        await _databaseService.SaveMangaToLibraryAsync(manga);
    }
    
    // Este método se ejecutará cuando el usuario presione "Enter" en la barra de búsqueda
    public async Task SearchMangasAsync(string query)
    {
        if (SelectedExtension == null || IsLoading) return;

        IsLoading = true;
        ExploreMangas.Clear();

        try
        {
            // Ejecutamos la búsqueda (por defecto traemos la página 1)
            var mangas = await SelectedExtension.SearchMangaAsync(query, 1);
            
            foreach (var manga in mangas)
            {
                ExploreMangas.Add(manga);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error en la búsqueda: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }
}