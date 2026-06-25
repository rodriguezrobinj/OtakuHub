using System.Collections.Generic;

namespace MangaReader.Core.Interfaces;

public interface IExtensionManager
{
    List<IMangaExtension> GetAvailableExtensions();
}