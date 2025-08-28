using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NativeBench.Application.Contexts.Orders.Repositories;
using NativeBench.Application.Contexts.Orders.Services;
using NativeBench.Application.Contexts.Products.Repositories;
using NativeBench.Application.Contexts.Products.Services;
using NativeBench.Application.Contexts.Users.Repositories;
using NativeBench.Application.Contexts.Users.Services;
using NativeBench.Applications.Handlers.Contexts.Orders.OrderCreate;
using NativeBench.Infrastructure.ComponentRegistrar.Behaviours;
using NativeBench.Infrastructure.ComponentRegistrar.MapperProfiles;
using NativeBench.Infrastructure.DataAccess.Contexts.Orders.Repositories;
using NativeBench.Infrastructure.DataAccess.Contexts.Products.Repositories;
using NativeBench.Infrastructure.DataAccess.Contexts.Users.Repositories;
using NativeBench.Infrastructure.DataAccess.DbContexts;
using NativeBench.Infrastructure.Repositories;

namespace NativeBench.Infrastructure.ComponentRegistrar.ComponentRegistrars;

public static class ComponentRegistrar
{
    public static void AddNativeBenchComponents(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddPostgresEf(configuration);
        services.AddMapper();
        services.AddServices();
        services.AddRepositories();
        services.AddMediator();
    }

    private static void AddServices(this IServiceCollection services)
    {
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IProductService, ProductService>();
    }

    private static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderItemRepository, OrderItemRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
    }

    private static void AddMediator(this IServiceCollection services)
    {
        services.AddMediatR(conf =>
        {
            conf.AddOpenBehavior(typeof(TransactionBehaviour<,>), ServiceLifetime.Scoped);
            conf.RegisterServicesFromAssemblyContaining<OrderCreateRequest>();
        });
    }

    private static void AddPostgresEf(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<NativeBenchDbContext>(opt =>
            opt.UseNpgsql(configuration.GetConnectionString("Postgres")));
        
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<DbContext>(sp => sp.GetRequiredService<NativeBenchDbContext>());
    }

    private static void AddMapper(this IServiceCollection services)
    {
        services.AddAutoMapper(ConfigureAutoMapper);

        void ConfigureAutoMapper(IMapperConfigurationExpression configure)
        {
            configure.AddProfile<OrderProfile>();
            configure.AddProfile<UserProfile>();
            configure.AddProfile<ProductProfile>();
        }
    }
}