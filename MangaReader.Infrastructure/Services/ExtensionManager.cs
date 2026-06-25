using System.Collections.Generic;
using MangaReader.Core.Interfaces;
using MangaReader.Infrastructure.Extensions;

namespace MangaReader.Infrastructure.Services;

public class ExtensionManager : IExtensionManager
{
    private readonly List<IMangaExtension> _extensions;

    public ExtensionManager()
    {
        // Registramos manualmente las extensiones disponibles en el sistema
        _extensions = new List<IMangaExtension>
        {
            new MangaDemoExtension(),
            // En el futuro, cuando crees más extensiones, solo las añades aquí
            new LeerCapituloExtension() // ¡Tu nueva extensión real!
        };
    }

    public List<IMangaExtension> GetAvailableExtensions()
    {
        return _extensions;
    }
}