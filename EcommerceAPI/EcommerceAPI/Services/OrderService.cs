using System.Security.Cryptography;
using EcommerceAPI.Data;
using EcommerceAPI.DTOs;
using EcommerceAPI.DTOs.OrderDTOs;
using EcommerceAPI.Models;
using EcommerceAPI.Services.Iservices;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;

        private static readonly Dictionary<OrderStatus, List<OrderStatus>> _AllowTransactions = new()
        {
            { OrderStatus.Pending, new List<OrderStatus> { OrderStatus.Processing, OrderStatus.Canceled } },
            { OrderStatus.Processing, new List<OrderStatus> { OrderStatus.Shipped, OrderStatus.Canceled } },
            { OrderStatus.Shipped, new List<OrderStatus> { OrderStatus.Delivered } },
            { OrderStatus.Delivered, new List<OrderStatus>() },
            { OrderStatus.Canceled, new List<OrderStatus>() }
        };
        public OrderService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<ApiResponse<OrderResponseDTO>> CreateOrderAsync(OrderCreateDTO orderDto)
        {
            try
            {
                // Validate customer exists or not.  
                var IsCustomerExists = await _context.Customers.FirstOrDefaultAsync(c => c.Id == orderDto.CustomerId);
                if (IsCustomerExists == null)
                {
                    return new ApiResponse<OrderResponseDTO>(404, $"Customer not exist");
                }
                // Validate Billing and Shipping Address  
                var IsBillingAddressExists = await _context.Addresses.FirstOrDefaultAsync(a => a.Id == orderDto.BillingAddressId);
                if (IsBillingAddressExists == null && IsBillingAddressExists.CustomerId != orderDto.CustomerId)
                {
                    return new ApiResponse<OrderResponseDTO>(404, $"Billing Address is invalid or does not belong to the customer.");
                }
                var IsShippingAddressExists = await _context.Addresses.FirstOrDefaultAsync(a => a.Id == orderDto.ShippingAddressId);
                if (IsShippingAddressExists == null && IsShippingAddressExists.CustomerId != orderDto.CustomerId)
                {
                    return new ApiResponse<OrderResponseDTO>(404, $"Shipping Address is invalid or does not belong to the customer.");
                }
                // Initialize financial tracking  
                decimal _TotalBasedAmmount = 0;
                decimal _TotalDiscount = 0;
                decimal _shippingCost = 10.0m; // Flat shipping cost for example  
                decimal _TotalAmmount = 0;
                var orderNumber = GenerateOrderNumber();

                // List to hold order items.  
                var OrderItem = new List<OrderItem>();
                foreach (var item in orderDto.OrderItems)
                {
                    // Check if the product exists.  
                    var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == item.ProductId);
                    if (product == null)
                    {
                        return new ApiResponse<OrderResponseDTO>(404, $"Product with id {item.ProductId} not found.");
                    }

                    // Check Stock is available or not  
                    if (product.StockQuantity < item.Quantity)
                    {
                        return new ApiResponse<OrderResponseDTO>(400, $"Insufficient stock for product {product.Name}. Available stock: {product.StockQuantity}");
                    }

                    // Calculate base price, discount, and total price for the order item.  
                    decimal _BasePrice = product.Price * item.Quantity;
                    decimal _Discount = (product.DiscountPercentage / 100m) * _BasePrice;
                    decimal _TotalPrice = _BasePrice - _Discount;

                    // Create Order Item  
                    var NewOrder = new OrderItem
                    {
                        ProductId = product.Id,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price,
                        Discount = _Discount,
                        TotalPrice = _TotalPrice
                    };
                    OrderItem.Add(NewOrder);

                    // Update financial tracking variables.  
                    _TotalBasedAmmount += _BasePrice;
                    _TotalAmmount += _Discount;

                    // Reduce product stock  
                    product.StockQuantity -= item.Quantity;
                    _context.Products.Update(product);
                }
                // Calculate Total Amount  
                _TotalAmmount = _TotalBasedAmmount - _TotalDiscount + _shippingCost;
                var Order = new Order
                {
                    OrderNumber = orderNumber,
                    CustomerId = orderDto.CustomerId,
                    BillingAddressId = orderDto.BillingAddressId,
                    ShippingAddressId = orderDto.ShippingAddressId,
                    OrderDate = DateTime.UtcNow,
                    TotalBaseAmount = _TotalBasedAmmount,
                    TotalDiscountAmount = _TotalDiscount,
                    ShippingCost = _shippingCost,
                    TotalAmount = _TotalAmmount,
                    OrderStatus = OrderStatus.Pending,
                    OrderItems = OrderItem
                };
                _context.Orders.Add(Order);

                // Mark the customer's active cart as checked out (if it exists).  
                var _cardCheckout = await _context.Carts
                    .FirstOrDefaultAsync(c => c.CustomerId == orderDto.CustomerId && !c.IsCheckOut);
                if (_cardCheckout != null)
                {
                    _cardCheckout.IsCheckOut = true;
                    _cardCheckout.UpdatedAt = DateTime.UtcNow;
                    _context.Carts.Update(_cardCheckout);
                }

                // Save All Changes  
                await _context.SaveChangesAsync();
                // Map Order to response DTO to show  
                var OrderResponse = MapOrderToDTO(Order, IsCustomerExists, IsBillingAddressExists, IsShippingAddressExists);
                return new ApiResponse<OrderResponseDTO>(200, OrderResponse);
            }
            catch (Exception ex)
            {
                return new ApiResponse<OrderResponseDTO>(500, $"Internal Server Error: {ex.Message}");
            }
        }

        public async Task<ApiResponse<List<OrderResponseDTO>>> GetAllOrdersAsync()
        {
            try
            {
                var perpageOrders = await _context.Orders
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                    .Include(o => o.Customer)
                    .Include(o => o.BillingAddress)
                    .Include(o => o.ShippingAddress)
                    .AsNoTracking()
                    .ToListAsync();

                var orderList = perpageOrders.Select(o => MapOrderToDTO(o, o.Customer, o.BillingAddress, o.ShippingAddress)).ToList();
                return new ApiResponse<List<OrderResponseDTO>>(200, orderList);
            }

            catch (Exception ex)
            {
                return new ApiResponse<List<OrderResponseDTO>>(500, $"An unexpected error occurred while processing your request, Error: {ex.Message}");

            }

        }


        public async Task<ApiResponse<OrderResponseDTO>> GetOrderByIdAsync(int orderId)
        {
           var _GetOrderbyId = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Include(o => o.Customer)
                .Include(o => o.BillingAddress)
                .Include(o => o.ShippingAddress)
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (_GetOrderbyId == null)
            {
                return new ApiResponse<OrderResponseDTO>(404, $"Order with id {orderId} not found.");
            }

            var OrderResponse = MapOrderToDTO(_GetOrderbyId, _GetOrderbyId.Customer, _GetOrderbyId.BillingAddress, _GetOrderbyId.ShippingAddress);
            return new ApiResponse<OrderResponseDTO>(200, OrderResponse);

        }

        public async Task<ApiResponse<List<OrderResponseDTO>>> GetOrdersByCustomerAsync(int customerId)
        {
            try
            {
                var _getOrderbyCustomer = await _context.Customers
                                .Include(c => c.Orders)
                .ThenInclude(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Include(c => c.Orders)
                .ThenInclude(o => o.BillingAddress)
                .Include(c => c.Orders)
                .ThenInclude(o => o.ShippingAddress)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == customerId);
                if (_getOrderbyCustomer == null)
                {
                    return new ApiResponse<List<OrderResponseDTO>>(404, $"Customer with id {customerId} not found.");
                }

                return new ApiResponse<List<OrderResponseDTO>>(200, _getOrderbyCustomer.Orders
                    .Select(o => MapOrderToDTO(o, _getOrderbyCustomer, o.BillingAddress, o.ShippingAddress)).ToList());
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<OrderResponseDTO>>(500, $"An unexpected error occurred while processing your request, Error: {ex.Message}");
            }
            

        }

        public async Task<ApiResponse<ConfirmationResponseDTO>> UpdateOrderStatusAsync(OrderStatusUpdateDTO statusDto)
        {
            try
            {
                var _Orderexist = await _context.Orders.FirstOrDefaultAsync(o => o.Id == statusDto.OrderId);
                if (_Orderexist == null)
                {
                    return new ApiResponse<ConfirmationResponseDTO>(404, "Order not Found.");
                }
                var currentstatus = _Orderexist.OrderStatus;
                var newStatus = statusDto.Status;

                //Validate Status Trasition

                if(!_AllowTransactions.TryGetValue(currentstatus,out var allowstatus))
                {
                    return new ApiResponse<ConfirmationResponseDTO>(404, "Current order status is invalid.");
                }
                if (!allowstatus.Contains(newStatus))
                {
                    return new ApiResponse<ConfirmationResponseDTO>(400, $"Can not change {currentstatus} to {newStatus}.");
                }
                //update Order staus

                _Orderexist.OrderStatus = newStatus;
                _context.Orders.Update(_Orderexist);
                await _context.SaveChangesAsync();

                return new ApiResponse<ConfirmationResponseDTO>(200, new ConfirmationResponseDTO
                {
                    Message = $"Order status updated successfully to {newStatus}." 
                });
            }
            catch (Exception ex)
            {
                return new ApiResponse<ConfirmationResponseDTO>(500, $"An unexpected error occurred while processing your request, Error: {ex.Message}");
            }
        }

        private string GenerateOrderNumber()
        {
            return $"ORD-{DateTime.UtcNow.ToString("yyyyMMdd-HHMSS")}-{RandomNumber(1000, 9999)}";
        }
        private int RandomNumber(int max, int min)
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                var bytes = new byte[4];
                rng.GetBytes(bytes);
                return Math.Abs(BitConverter.ToInt32(bytes, 0) % (max - min + 1)) + min;
            }
        }

        // Move the MapOrderToDTO method outside of the CreateOrderAsync method to make it accessible throughout the class.  
        private OrderResponseDTO MapOrderToDTO(Order order, Customer customer, Address billingAddress, Address shippingAddress)
        {
            // Map Order Item  
            var _OrderItem = order.OrderItems.Select(oi => new OrderItemResponseDTO
            {
                Id = oi.Id,
                ProductId = oi.ProductId,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice,
                Discount = oi.Discount,
                TotalPrice = oi.TotalPrice
            }).ToList();

            // Create and return the DTO.  
            return new OrderResponseDTO
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                OrderDate = order.OrderDate,
                CutomerId = order.CustomerId,
                BillingAddressId = order.BillingAddressId,
                ShippingAddressId = order.ShippingAddressId,
                TotalBaseAmount = order.TotalBaseAmount,
                TotalDiscountAmount = order.TotalDiscountAmount,
                ShippingCost = order.ShippingCost,
                TotalAmount = Math.Round(order.TotalAmount, 2),
                Status = order.OrderStatus,
                OrderItem = _OrderItem
            };
        }
    }
}