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
    
    // Añade este método debajo de tu AddManga_Click
    private async void SearchBox_QuerySubmitted(Microsoft.UI.Xaml.Controls.AutoSuggestBox sender, Microsoft.UI.Xaml.Controls.AutoSuggestBoxQuerySubmittedEventArgs args)
    {
        string query = args.QueryText;

        if (!string.IsNullOrWhiteSpace(query))
        {
            // Ejecutamos la búsqueda
            await ViewModel.SearchMangasAsync(query);
        }
        else
        {
            // Si el usuario borra la barra y da Enter, recargamos el catálogo popular
            ViewModel.LoadMangasCommand.Execute(null);
        }
    }
}