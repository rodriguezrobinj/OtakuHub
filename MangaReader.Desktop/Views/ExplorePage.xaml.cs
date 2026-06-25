using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MangaReader.Core.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using MangaReader.Core.Models;

namespace MangaReader.Desktop.Views;

public partial class ExplorePage : Page
{
    public ExploreViewModel ViewModel { get; }

    public ExplorePage()
    {
        this.InitializeComponent();
        ViewModel = App.Services.GetRequiredService<ExploreViewModel>();
    }

    // Se dispara cuando damos clic en "Añadir a Biblioteca" en cualquier manga
    private void AddManga_Click(object sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        var manga = button?.Tag as Manga; // Rescatamos qué manga le pertenece a ese botón

        if (manga != null)
        {
            // Ejecutamos el comando para guardarlo en SQLite
            ViewModel.AddToLibraryCommand.Execute(manga);
            
            // Opcional: Cambiamos el texto para que sepas que se guardó
            button.Content = "¡Añadido!";
            button.IsEnabled = false;
        }
    }
}