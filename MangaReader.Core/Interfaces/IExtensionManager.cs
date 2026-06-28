using System.Collections.Generic;
using MangaReader.Core.Models;

namespace MangaReader.Core.Interfaces;

public interface IExtensionManager
{
    List<IMangaExtension> GetAvailableExtensions();
}