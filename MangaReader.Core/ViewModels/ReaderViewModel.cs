using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Net.Http;
using CommunityToolkit.Mvvm.ComponentModel;

namespace MangaReader.Core.ViewModels;

public partial class ReaderViewModel : ObservableObject
{
    private static readonly HttpClient _httpClient = new HttpClient();

    [ObservableProperty]
    private string _chapterTitle = "Cargando capítulo...";

    [ObservableProperty]
    private bool _isLoading;

    public ObservableCollection<byte[]> PageImageBytes { get; } = new();

    public ReaderViewModel()
    {
        if (!_httpClient.DefaultRequestHeaders.Contains("User-Agent"))
        {
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0.0.0 Safari/537.36");
        }
    }

    // Método que recibe las URLs inyectadas
    public async Task ProcessExtractedUrlsAsync(List<string> imageUrls, string referer)
    {
        PageImageBytes.Clear();
        foreach (var url in imageUrls)
        {
            await DownloadImageBytesAsync(url, referer);
        }
        IsLoading = false;
    }

    private async Task DownloadImageBytesAsync(string imageUrl, string referer)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, imageUrl);
            request.Headers.Add("Referer", referer);

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var bytes = await response.Content.ReadAsByteArrayAsync();
                PageImageBytes.Add(bytes);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error de red: {ex.Message}");
        }
    }
}