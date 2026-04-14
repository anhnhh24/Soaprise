using Application.IService;
using Application.Ultilities;
using Domain.Models;
using Domain.RequestDTO;
using Domain.ResponseDTO;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using System.IO;
using File = Domain.Models.File;

namespace Application.Service
{
    public class OrderService : IOrderService
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderItem> _orderItemRepository;
        private readonly IRepository<ProductVariant> _variantRepository;
        private readonly IRepository<File> _fileRepository;

        public OrderService(
            IRepository<Order> orderRepository,
            IRepository<OrderItem> orderItemRepository,
            IRepository<ProductVariant> variantRepository,
            IRepository<File> fileRepository)
        {
            _orderRepository = orderRepository;
            _orderItemRepository = orderItemRepository;
            _variantRepository = variantRepository;
            _fileRepository = fileRepository;
        }

        public async Task<BaseResponseDTO<OrderDTO>> CreateOrderAsync(OrderCreateDTO request)
        {
            try
            {
                if (request.Items == null || request.Items.Count == 0)
                {
                    return new BaseResponseDTO<OrderDTO>
                    {
                        Status = 400,
                        Message = "Order must contain at least one item.",
                        Data = null
                    };
                }

                var variantIds = request.Items.Select(i => i.VariantId).Distinct().ToList();
                var variants = await _variantRepository.GetListAsync(
                    filter: v => variantIds.Contains(v.Id),
                    include: q => q.Include(v => v.Product)
                );

                if (variants.Count() != variantIds.Count)
                {
                    return new BaseResponseDTO<OrderDTO>
                    {
                        Status = 400,
                        Message = "One or more variants are invalid.",
                        Data = null
                    };
                }

                decimal subTotal = 0m;
                var now = DateTime.UtcNow;

                decimal shippingFee = request.ShippingMethod?.Equals("Express", StringComparison.OrdinalIgnoreCase) == true ? 30000m : 0m;
                decimal discountAmount = 0m;

                var order = new Order
                {
                    Id = Guid.NewGuid(),
                    OrderNumber = Common.GenerateOrderNumber(now),
                    UserId = request.UserId,
                    OrderStatus = "Pending",
                    PaymentStatus = "Pending",
                    PaymentMethod = request.PaymentMethod,
                    ShippingFullName = request.ShippingFullName,
                    ShippingPhone = request.ShippingPhone,
                    ShippingAddress = request.ShippingAddress,
                    ShippingMethod = request.ShippingMethod,
                    ShippingCode = null,
                    CouponCode = request.CouponCode,
                    CustomerNotes = request.CustomerNotes,
                    AdminNotes = null,
                    OrderDate = now,
                    ConfirmedAt = null,
                    DeliveredAt = null,
                    UpdatedAt = now,
                    SubTotal = 0m,
                    DiscountAmount = 0m,
                    ShippingFee = 0m,
                    TotalAmount = 0m
                };

                await _orderRepository.AddAsync(order);

                var orderItems = new List<OrderItem>();
                foreach (var item in request.Items)
                {
                    var variant = variants.First(v => v.Id == item.VariantId);

                    var unitPrice = variant.Price;
                    var totalPrice = unitPrice * item.Quantity;
                    subTotal += totalPrice;

                    orderItems.Add(new OrderItem
                    {
                        Id = Guid.NewGuid(),
                        OrderId = order.Id,
                        ProductId = variant.ProductId,
                        VariantId = variant.Id,
                        ProductName = variant.Product.Name,
                        VariantName = variant.VariantName,
                        VariantSku = variant.VariantSku,
                        UnitPrice = unitPrice,
                        Quantity = item.Quantity,
                        TotalPrice = totalPrice,
                        CreatedAt = now
                    });
                }

                order.SubTotal = subTotal;
                order.DiscountAmount = discountAmount;
                order.ShippingFee = shippingFee;
                order.TotalAmount = subTotal - discountAmount + shippingFee;

                foreach (var oi in orderItems)
                {
                    await _orderItemRepository.AddAsync(oi);
                }
                await _orderRepository.UpdateAsync(order);

                var created = await _orderRepository.GetOneAsync(
                    filter: o => o.Id == order.Id,
                    include: q => q.Include(o => o.OrderItems)
                );

                if (created == null)
                {
                    return new BaseResponseDTO<OrderDTO>
                    {
                        Status = 500,
                        Message = "Failed to retrieve created order.",
                        Data = null
                    };
                }

                // Load images for products in this order
                var createdProductIds = created.OrderItems.Select(oi => oi.ProductId).Distinct().ToList();
                var images = await _fileRepository.GetListAsync(
                    f => f.UploadedBy.HasValue && createdProductIds.Contains(f.UploadedBy.Value)
                );
                var imagesByProduct = images
                    .GroupBy(f => f.UploadedBy!.Value)
                    .ToDictionary(g => g.Key, g => g.ToList());

                var dto = MapToDto(created, imagesByProduct);
                return new BaseResponseDTO<OrderDTO>
                {
                    Status = 201,
                    Message = "Order created successfully.",
                    Data = dto
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<OrderDTO>
                {
                    Status = 500,
                    Message = $"Internal server error: {ex.Message}",
                    Data = null
                };
            }
        }
        public async Task<BaseResponseDTO<IEnumerable<OrderDTO>>> GetAllOrderAsync()
        {
            try
            {
                var orders = await _orderRepository.GetListAsync(
                    orderBy: q => q.OrderByDescending(o => o.OrderDate),
                    include: q => q.Include(o => o.OrderItems)
                );

                var allProductIds = orders
                    .SelectMany(o => o.OrderItems.Select(oi => oi.ProductId))
                    .Distinct()
                    .ToList();

                var images = allProductIds.Count > 0
                    ? await _fileRepository.GetListAsync(f => f.UploadedBy.HasValue && allProductIds.Contains(f.UploadedBy.Value))
                    : new List<File>();

                var imagesByProduct = images
                    .GroupBy(f => f.UploadedBy!.Value)
                    .ToDictionary(g => g.Key, g => g.ToList());

                var result = orders.Select(o => MapToDto(o, imagesByProduct)).ToList();

                return new BaseResponseDTO<IEnumerable<OrderDTO>>
                {
                    Status = 200,
                    Message = result.Any() ? "Orders retrieved successfully." : "No orders found.",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<IEnumerable<OrderDTO>>
                {
                    Status = 500,
                    Message = $"Internal server error: {ex.Message}",
                    Data = null
                };
            }
        }
        public async Task<BaseResponseDTO<OrderDTO>> GetByIdAsync(Guid orderId)
        {
            try
            {
                var order = await _orderRepository.GetOneAsync(
                    filter: o => o.Id == orderId,
                    include: q => q.Include(o => o.OrderItems)
                );

                if (order == null)
                {
                    return new BaseResponseDTO<OrderDTO>
                    {
                        Status = 404,
                        Message = "Order not found.",
                        Data = null
                    };
                }

                // Load images for products in this order
                var productIds = order.OrderItems.Select(oi => oi.ProductId).Distinct().ToList();
                var images = await _fileRepository.GetListAsync(
                    f => f.UploadedBy.HasValue && productIds.Contains(f.UploadedBy.Value)
                );
                var imagesByProduct = images
                    .GroupBy(f => f.UploadedBy!.Value)
                    .ToDictionary(g => g.Key, g => g.ToList());

                return new BaseResponseDTO<OrderDTO>
                {
                    Status = 200,
                    Message = "Order retrieved successfully.",
                    Data = MapToDto(order, imagesByProduct)
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<OrderDTO>
                {
                    Status = 500,
                    Message = $"Internal server error: {ex.Message}",
                    Data = null
                };
            }
        }

        public async Task<BaseResponseDTO<IEnumerable<OrderDTO>>> GetByUserAsync(Guid userId)
        {
            try
            {
                var orders = await _orderRepository.GetListAsync(
                    filter: o => o.UserId == userId,
                    orderBy: q => q.OrderByDescending(o => o.OrderDate),
                    include: q => q.Include(o => o.OrderItems)
                );

                // Load images once for all products across orders
                var allProductIds = orders
                    .SelectMany(o => o.OrderItems.Select(oi => oi.ProductId))
                    .Distinct()
                    .ToList();

                var images = await _fileRepository.GetListAsync(
                    f => f.UploadedBy.HasValue && allProductIds.Contains(f.UploadedBy.Value)
                );
                var imagesByProduct = images
                    .GroupBy(f => f.UploadedBy!.Value)
                    .ToDictionary(g => g.Key, g => g.ToList());

                var result = orders.Select(o => MapToDto(o, imagesByProduct)).ToList();

                return new BaseResponseDTO<IEnumerable<OrderDTO>>
                {
                    Status = 200,
                    Message = result.Any() ? "Orders retrieved successfully." : "No orders found.",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<IEnumerable<OrderDTO>>
                {
                    Status = 500,
                    Message = $"Internal server error: {ex.Message}",
                    Data = null
                };
            }
        }

        public async Task<BaseResponseDTO<bool>> UpdateOrderStatusAsync(Guid orderId, string newStatus)
        {
            try
            {
                var order = await _orderRepository.GetByIdAsync(orderId);
                if (order == null)
                {
                    return new BaseResponseDTO<bool>
                    {
                        Status = 404,
                        Message = "Order not found.",
                        Data = false
                    };
                }

                order.OrderStatus = newStatus;
                order.UpdatedAt = DateTime.UtcNow;

                if (string.Equals(newStatus, "Confirmed", StringComparison.OrdinalIgnoreCase))
                {
                    order.ConfirmedAt = DateTime.UtcNow;

                    if (string.IsNullOrWhiteSpace(order.ShippingCode))
                    {
                        order.ShippingCode = await GenerateUniqueShippingCodeAsync(order.ShippingMethod, order.Id);
                    }
                }

                if (string.Equals(newStatus, "Delivered", StringComparison.OrdinalIgnoreCase))
                {
                    order.DeliveredAt = DateTime.UtcNow;
                }

                await _orderRepository.UpdateAsync(order);

                return new BaseResponseDTO<bool>
                {
                    Status = 200,
                    Message = "Order status updated.",
                    Data = true
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 500,
                    Message = $"Internal server error: {ex.Message}",
                    Data = false
                };
            }
        }

        private static string GenerateShippingCode(DateTime utcNow, string? shippingMethod, Guid orderId)
        {
            string prefix = shippingMethod?.ToLowerInvariant() switch
            {
                "express" => "EXP",
                "standard" => "STD",
                _ => "SHP"
            };

            var datePart = utcNow.ToString("yyMMdd");
            var idBytes = orderId.ToByteArray();
            var id6 = Convert.ToHexString(idBytes.AsSpan(0, 6));

            var raw = $"{prefix}{datePart}{id6}";
            var checksum = Common.ComputeChecksum(raw);

            return $"{prefix}-{datePart}-{id6}-{checksum}";
        }

        private async Task<string> GenerateUniqueShippingCodeAsync(string? shippingMethod, Guid orderId, CancellationToken ct = default)
        {
            const int maxAttempts = 5;
            for (int i = 0; i < maxAttempts; i++)
            {
                var code = GenerateShippingCode(DateTime.UtcNow, shippingMethod, orderId);
                var exists = await _orderRepository.GetOneAsync(o => o.ShippingCode == code);
                if (exists == null) return code;

                await Task.Delay(10, ct);
            }

            var fallback = GenerateShippingCode(DateTime.UtcNow, shippingMethod, orderId) + "-" + Common.RandomAlphaNum(2);
            return fallback;
        }

        private static OrderDTO MapToDto(Order order, IDictionary<Guid, List<File>>? imagesByProduct = null)
        {
            return new OrderDTO
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                UserId = order.UserId,
                OrderStatus = order.OrderStatus,
                PaymentStatus = order.PaymentStatus,
                PaymentMethod = order.PaymentMethod,
                SubTotal = order.SubTotal,
                DiscountAmount = order.DiscountAmount,
                ShippingFee = order.ShippingFee,
                TotalAmount = order.TotalAmount,
                ShippingFullName = order.ShippingFullName,
                ShippingPhone = order.ShippingPhone,
                ShippingAddress = order.ShippingAddress,
                ShippingMethod = order.ShippingMethod,
                ShippingCode = order.ShippingCode,
                CouponCode = order.CouponCode,
                CustomerNotes = order.CustomerNotes,
                AdminNotes = order.AdminNotes,
                OrderDate = order.OrderDate,
                ConfirmedAt = order.ConfirmedAt,
                DeliveredAt = order.DeliveredAt,
                UpdatedAt = order.UpdatedAt,
                Items = order.OrderItems.Select(oi =>
                {
                    var imgs = imagesByProduct != null && imagesByProduct.TryGetValue(oi.ProductId, out var files)
                        ? files.Select(f => new FileDTO
                        {
                            Id = f.Id,
                            FileName = f.FileName,
                            FilePath = f.FilePath,
                            FileType = f.FileType,
                            FileSize = f.FileSize,
                            UploadedBy = f.UploadedBy,
                            CreatedAt = f.CreatedAt
                        }).ToList()
                        : new List<FileDTO>();

                    return new OrderItemDTO
                    {
                        Id = oi.Id,
                        ProductId = oi.ProductId,
                        VariantId = oi.VariantId,
                        ProductName = oi.ProductName,
                        VariantName = oi.VariantName,
                        VariantSku = oi.VariantSku,
                        UnitPrice = oi.UnitPrice,
                        Quantity = oi.Quantity,
                        TotalPrice = oi.TotalPrice,
                        ImageUrl = imgs.FirstOrDefault()?.FilePath
                    };
                }).ToList()
            };
        }
    }
}