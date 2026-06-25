using System;
using System.Collections.ObjectModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Media.Imaging;
using MangaReader.Core.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using MangaReader.Core.Models;
using Windows.Storage.Streams;
using Microsoft.Web.WebView2.Core;

namespace MangaReader.Desktop.Views;

public partial class ReaderPage : Page
{
    public ReaderViewModel ViewModel { get; }
    public ObservableCollection<BitmapImage> DisplayImages { get; } = new();
    private bool _isCascadeModeActivated = false; // Bandera para controlar el estado

    public ReaderPage()
    {
        ViewModel = App.Services.GetRequiredService<ReaderViewModel>();
        this.InitializeComponent();

        ViewModel.PageImageBytes.CollectionChanged += async (s, e) =>
        {
            if (e.NewItems != null)
            {
                foreach (byte[] bytes in e.NewItems) await RenderImageAsync(bytes);
            }
        };
    }

    private async System.Threading.Tasks.Task RenderImageAsync(byte[] bytes)
    {
        try
        {
            var ras = new InMemoryRandomAccessStream();
            using (var dw = new DataWriter(ras.GetOutputStreamAt(0)))
            {
                dw.WriteBytes(bytes);
                await dw.StoreAsync();
            }
            var bitmap = new BitmapImage();
            await bitmap.SetSourceAsync(ras);
            DisplayImages.Add(bitmap);
        }
        catch { }
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        
        if (e.Parameter is object[] parameters && parameters.Length > 0)
        {
            if (parameters[0] is Chapter chapter)
            {
                DisplayImages.Clear();
                ViewModel.ChapterTitle = chapter.Title;
                ViewModel.IsLoading = true;
                _isCascadeModeActivated = false;

                await ScraperWebView.EnsureCoreWebView2Async();
                ScraperWebView.Source = new Uri(chapter.Url);
            }
        }
    }

    private async void ScraperWebView_NavigationCompleted(WebView2 sender, CoreWebView2NavigationCompletedEventArgs args)
    {
        if (args.IsSuccess)
        {
            try
            {
                // Si aún no hemos activado el modo "Todo en uno", lo hacemos primero
                if (!_isCascadeModeActivated)
                {
                    System.Diagnostics.Debug.WriteLine("[🤖] Forzando modo 'Cascada'...");
                    string switchJs = @"
                        var select = document.querySelector('.loadImgType');
                        if (select && select.value != '1') {
                            select.value = '1';
                            select.dispatchEvent(new Event('change'));
                        }
                    ";
                    await ScraperWebView.ExecuteScriptAsync(switchJs);
                    _isCascadeModeActivated = true;
                    
                    // Le damos 2 segundos al navegador para que descargue y dibuje el resto de imágenes
                    await System.Threading.Tasks.Task.Delay(2000);
                }

                // Ahora sí, extraemos todas las imágenes del DOM actualizado
                string extractJs = @"
                    (function() {
                        var imgs = document.querySelectorAll('.comic_wraCon img, .chapter-content-inner img');
                        var urls = [];
                        for(var i = 0; i < imgs.length; i++) {
                            var src = imgs[i].getAttribute('data-original') || imgs[i].getAttribute('data-src') || imgs[i].getAttribute('src');
                            if(src && !src.includes('logo')) urls.push(src);
                        }
                        return JSON.stringify(urls);
                    })();
                ";

                string jsonResult = await ScraperWebView.ExecuteScriptAsync(extractJs);
                
                if (!string.IsNullOrEmpty(jsonResult) && jsonResult != "null" && jsonResult != "\"[]\"")
                {
                    jsonResult = System.Text.RegularExpressions.Regex.Unescape(jsonResult).Replace("\\/", "/");
                    
                    var regex = new System.Text.RegularExpressions.Regex(@"(https?://[^""'\s]+)");
                    var matches = regex.Matches(jsonResult);

                    var urls = new System.Collections.Generic.List<string>();
                    foreach (System.Text.RegularExpressions.Match match in matches)
                    {
                        if (!urls.Contains(match.Value)) urls.Add(match.Value);
                    }

                    System.Diagnostics.Debug.WriteLine($"\n[🤖 MOTOR CHROMIUM] Hack exitoso. {urls.Count} imágenes extraídas.\n");

                    if (urls.Count > 0)
                    {
                        await ViewModel.ProcessExtractedUrlsAsync(urls, "https://www.leercapitulo.co");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error JS: {ex.Message}");
            }
        }
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        if (this.Frame.CanGoBack) this.Frame.GoBack();
    }
}