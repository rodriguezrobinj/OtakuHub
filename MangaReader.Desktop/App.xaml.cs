using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using MangaReader.Core.Interfaces;
using MangaReader.Core.ViewModels;
using MangaReader.Infrastructure.Services;

namespace MangaReader.Desktop;

/// <summary>
/// Proporciona un comportamiento específico de la aplicación para complementar la clase Application predeterminada.
/// </summary>
public partial class App : Application
{
    /// <summary>
    /// Proveedor de servicios global de la aplicación (Contenedor IoC).
    /// </summary>
    public static IServiceProvider Services { get; private set; } = null!;
    
    private Window? m_window;

    /// <summary>
    /// Inicializa el objeto de aplicación de destino. Esta es la primera línea de código creado
    /// que se ejecuta y, como tal, es el equivalente lógico de main() o WinMain().
    /// </summary>
    public App()
    {
        this.InitializeComponent();
        
        // 1. Crear la colección de servicios para la Inyección de Dependencias
        var serviceCollection = new ServiceCollection();

        // 2. Registrar Servicios Core e Infraestructura (Singletons: una sola instancia en memoria)
        serviceCollection.AddSingleton<IDatabaseService, SqliteDatabaseService>();
        serviceCollection.AddSingleton<IExtensionManager, ExtensionManager>();

        // 3. Registrar los ViewModels que controlarán nuestras pantallas
        serviceCollection.AddSingleton<LibraryViewModel>();
        serviceCollection.AddTransient<ExploreViewModel>();
        serviceCollection.AddTransient<MangaDetailViewModel>();
        serviceCollection.AddTransient<ReaderViewModel>();
        // En el futuro registraremos aquí más ViewModels (ej: ReaderViewModel)

        // 4. Construir el proveedor de servicios global
        Services = serviceCollection.BuildServiceProvider();
        
        this.UnhandledException += (sender, e) =>
        {
            // Imprime el error exacto y la línea de código en la consola de Rider
            System.Diagnostics.Debug.WriteLine($"\n\n[🔥 EXPLOSIÓN INTERCEPTADA] {e.Message}");
            System.Diagnostics.Debug.WriteLine($"[TRAZA] {e.Exception.StackTrace}\n\n");
            
            // Le dice a Windows: "Ya manejé el error, por favor NO cierres la aplicación"
            e.Handled = true; 
        };
    }

    /// <summary>
    /// Se invoca cuando la aplicación se inicia normalmente con el usuario final.
    /// </summary>
    /// <param name="args">Detalles sobre la solicitud y el proceso de inicio.</param>
    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        m_window = new MainWindow();
        m_window.Activate();
    }
}