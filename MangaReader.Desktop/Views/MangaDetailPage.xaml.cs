using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Media.Imaging;
using MangaReader.Core.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using MangaReader.Core.Models;

namespace MangaReader.Desktop.Views;

public partial class MangaDetailPage : Page
{
    public MangaDetailViewModel ViewModel { get; }

    public MangaDetailPage()
    {
        ViewModel = App.Services.GetRequiredService<MangaDetailViewModel>();
        this.InitializeComponent();
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        
        if (e.Parameter is Manga selectedManga)
        {
            ViewModel.Initialize(selectedManga);

            // Inyección manual y segura de la imagen de portada
            if (!string.IsNullOrEmpty(ViewModel.MangaCoverUrl))
            {
                try
                {
                    CoverImage.Source = new BitmapImage(new Uri(ViewModel.MangaCoverUrl));
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"No se pudo cargar la imagen: {ex.Message}");
                }
            }
            
            await ViewModel.LoadMangaDetailsCommand.ExecuteAsync(null);
        }
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        if (this.Frame.CanGoBack)
        {
            this.Frame.GoBack();
        }
    }

    private void ChapterList_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is Chapter chapter)
        {
            // Empaquetamos el capítulo exacto y el nombre de la extensión en un arreglo de objetos
            var parameters = new object[] { chapter, ViewModel.MangaSourceName };
            
            // Navegamos al Visor de Lectura
            this.Frame.Navigate(typeof(ReaderPage), parameters);
        }
    }
}