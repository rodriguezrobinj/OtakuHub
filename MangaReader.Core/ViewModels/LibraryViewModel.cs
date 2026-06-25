using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MangaReader.Core.Interfaces;
using MangaReader.Core.Models;

namespace MangaReader.Core.ViewModels;

public partial class LibraryViewModel : ObservableObject
{
    private readonly IDatabaseService _databaseService;
    private readonly IExtensionManager _extensionManager;

    // Esta propiedad notificará automáticamente a la vista de Windows si la app está cargando datos
    [ObservableProperty]
    private bool _isLoading;

    // Colección optimizada para hilos que actualiza la interfaz gráfica automáticamente cuando cambia
    public ObservableCollection<Manga> LibraryMangas { get; } = new();

    // Inyección de dependencias a través del constructor profesional
    public LibraryViewModel(IDatabaseService databaseService, IExtensionManager extensionManager)
    {
        _databaseService = databaseService ?? throw new ArgumentNullException(nameof(databaseService));
        _extensionManager = extensionManager ?? throw new ArgumentNullException(nameof(extensionManager));
    }

    /// <summary>
    /// Comando asíncrono para cargar los mangas guardados en la base de datos local SQLite.
    /// </summary>
    [RelayCommand]
    public async Task LoadLibraryAsync()
    {
        if (IsLoading) return;

        IsLoading = true;
        LibraryMangas.Clear();

        try
        {
            // Simula un retraso mínimo o espera la lectura asíncrona de SQLite
            var dbMangas = await _databaseService.GetLibraryMangasAsync();

            foreach (var manga in dbMangas)
            {
                LibraryMangas.Add(manga);
            }
        }
        catch (Exception ex)
        {
            // Aquí se conectará posteriormente un servicio de diálogos o logs para Windows
            System.Diagnostics.Debug.WriteLine($"Error al cargar la biblioteca: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Elimina un manga de la biblioteca local de forma segura.
    /// </summary>
    [RelayCommand]
    public async Task RemoveMangaFromLibraryAsync(string mangaId)
    {
        if (string.IsNullOrEmpty(mangaId)) return;

        await _databaseService.RemoveMangaFromLibraryAsync(mangaId);
        
        // Buscamos el elemento en memoria para removerlo de la interfaz instantáneamente
        var mangaToRemove = System.Linq.Enumerable.FirstOrDefault(LibraryMangas, m => m.Id == mangaId);
        if (mangaToRemove != null)
        {
            LibraryMangas.Remove(mangaToRemove);
        }
    }
}