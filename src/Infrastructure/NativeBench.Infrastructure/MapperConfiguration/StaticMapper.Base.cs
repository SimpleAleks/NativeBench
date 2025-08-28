using Riok.Mapperly.Abstractions;

namespace NativeBench.Infrastructure.MapperConfiguration;

[Mapper(EnumMappingStrategy = EnumMappingStrategy.ByValue)]
public static partial class StaticMapper
{
    public static partial TDestination Map<TSource, TDestination>(TSource source);
    public static partial IQueryable<TDestination> ProjectTo<TSource, TDestination>(this IQueryable<TSource> source);
}