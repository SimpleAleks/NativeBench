using System.Diagnostics.CodeAnalysis;

namespace NativeBench.Application.Mapper;

public interface IMyMapper
{
    [return: NotNullIfNotNull(nameof(source))]
    TDestination? Map<TSource, TDestination>(TSource? source);
}