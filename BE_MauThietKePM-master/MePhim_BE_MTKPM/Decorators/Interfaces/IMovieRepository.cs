using MePhim_BE_MTKPM.Models;

namespace MePhim_BE_MTKPM.Decorators.Interfaces;

/// <summary>
/// Base interface dùng để Decorator wraps Repository (e.g. CachedMovieRepository)
/// </summary>
public interface IDecoratable<T>
{
    // Marker interface cho Decorator pattern
}
