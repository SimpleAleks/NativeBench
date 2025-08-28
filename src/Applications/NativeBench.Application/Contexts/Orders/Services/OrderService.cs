using System.Text.Json;
using Microsoft.Extensions.Options;
using NativeBench.Application.Contexts.Orders.Repositories;
using NativeBench.Application.Contexts.Products.Services;
using NativeBench.Application.Contexts.Users.Services;
using NativeBench.Application.Mappers;
using NativeBench.Contracts.Contexts.Orders;

namespace NativeBench.Application.Contexts.Orders.Services;

/// <inheritdoc />
public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly IProductService _productService;
    private readonly IUserService _userService;
    private readonly JsonSerializerOptions _jsonSerializerOptions;
    private readonly IMapper _mapper;

    /// <summary>
    /// Инициализирует экземпляр <see cref="OrderService"/>.
    /// </summary>
    public OrderService(
        IOrderRepository orderRepository,
        IOrderItemRepository orderItemRepository,
        IProductService productService,
        IUserService userService,
        IOptions<JsonSerializerOptions> jsonSerializerOptions,
        IMapper mapper
    )
    {
        _orderRepository = orderRepository;
        _orderItemRepository = orderItemRepository;
        _productService = productService;
        _userService = userService;
        _jsonSerializerOptions = jsonSerializerOptions.Value;
        _mapper = mapper;
    }

    /// <inheritdoc />
    public async Task<OrderFullDto?> CreateAsync(OrderCreateDto dto, CancellationToken cancellationToken)
    {
        if (dto.Products is null)
        {
            throw new ArgumentNullException(nameof(dto.Products), "Не был передан список товаров");
        }
        
        var userBalance = await _userService.GetBalanceAsync(dto.UserId, cancellationToken);

        if (!userBalance.HasValue)
        {
            throw new ArgumentException($"Пользователь с UserId '{dto.UserId}' не найден", nameof(dto.UserId));
        }
        
        var products = await _productService.GetByIdsAsync(dto.Products.Keys, cancellationToken);

        if (products.Length == 0)
        {
            throw new ArgumentException("Не найдено ни одного продукта", nameof(dto.Products));
        }

        var exceptProducts = dto.Products.ExceptBy(products.Select(x => x.Id), x => x.Key);
        
        if (exceptProducts.Any())
        {
            throw new ArgumentException(
                $"Не все продукты были найдены. Не найденные: {JsonSerializer.Serialize(exceptProducts, _jsonSerializerOptions.GetTypeInfo(exceptProducts.GetType()))}");
        }

        var totalPrice = products.Select(x => dto.Products[x.Id] * x.Price).Sum();

        if (userBalance.Value - totalPrice < 0)
        {
            throw new ArgumentException($"У пользователя недостаточно средств. UserBalance: '{userBalance}', TotalPrice: '{totalPrice}'", nameof(userBalance));
        }

        var createModel = _mapper.Map(dto, OrderStatusContracts.Created, totalPrice);
        
        var orderId = await _orderRepository.CreateAsync(createModel, cancellationToken);
        
        await _orderItemRepository.LinkOrderWithProducts(orderId, dto.Products, cancellationToken);
        
        await _userService.UpdateBalanceAsync(dto.UserId, userBalance.Value - totalPrice, cancellationToken);

        return await GetById(orderId, cancellationToken);
    }

    /// <inheritdoc />
    public Task<OrderFullDto?> GetById(int id, CancellationToken cancellationToken)
    {
        return _orderRepository.GetById(id, cancellationToken);
    }
}