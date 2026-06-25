using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MangaReader.Desktop.Views;
using Microsoft.UI.Xaml.Media;

namespace MangaReader.Desktop;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        this.InitializeComponent();
        
        // Efecto visual para que la ventana use el material Mica de Windows 11 (transparencia sutil)
        SystemBackdrop = new MicaBackdrop();
    }

    // Se ejecuta apenas carga el menú lateral
    private void NavView_Loaded(object sender, RoutedEventArgs e)
    {
        // Seleccionamos "Mi Biblioteca" por defecto al abrir la app
        NavView.SelectedItem = NavView.MenuItems[0];
        ContentFrame.Navigate(typeof(LibraryPage));
    }

    // Se ejecuta cuando el usuario hace clic en un botón del menú
    private void NavView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
    {
        if (args.IsSettingsInvoked)
        {
            // Aquí iría la pantalla de ajustes (SettingsPage) si la creamos en el futuro
            return;
        }

        // Leemos el "Tag" que le pusimos al botón en XAML para saber a dónde ir
        var invokedItemTag = args.InvokedItemContainer.Tag.ToString();

        if (invokedItemTag == "Library")
        {
            ContentFrame.Navigate(typeof(LibraryPage));
        }
        else if (invokedItemTag == "Explore")
        {
            if (invokedItemTag == "Library")
            {
                ContentFrame.Navigate(typeof(LibraryPage));
            }
            else if (invokedItemTag == "Explore")
            {
                ContentFrame.Navigate(typeof(ExplorePage));
            }
        }
    }
}