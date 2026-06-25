using MangaReader.Core.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MangaReader.Core.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace MangaReader.Desktop.Views;

public partial class LibraryPage : Page
{
    // Propiedad fuertemente tipada para que el archivo XAML pueda hacer x:Bind de alto rendimiento
    public LibraryViewModel ViewModel { get; }

    public LibraryPage()
    {
        this.InitializeComponent();
        
        // Resolvemos el ViewModel de manera profesional desde el contenedor de Inyección de Dependencias
        ViewModel = App.Services.GetRequiredService<LibraryViewModel>();

        // Nos suscribimos al evento de carga de la página
        this.Loaded += LibraryPage_Loaded;
    }

    private async void LibraryPage_Loaded(object sender, RoutedEventArgs e)
    {
        // Ejecuta el comando asíncrono del ViewModel para leer SQLite en un hilo secundario
        await ViewModel.LoadLibraryCommand.ExecuteAsync(null);
    }
    
    private void MangaGrid_ItemClick(object sender, ItemClickEventArgs e)
    {
        var selectedManga = e.ClickedItem as Manga;
        if (selectedManga != null)
        {
            // Navegamos al detalle pasándole el objeto manga como parámetro
            this.Frame.Navigate(typeof(MangaDetailPage), selectedManga);
        }
    }
}