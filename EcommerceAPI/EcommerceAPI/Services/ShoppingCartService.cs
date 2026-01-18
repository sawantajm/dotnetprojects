using EcommerceAPI.Data;
using EcommerceAPI.DTOs;
using EcommerceAPI.DTOs.ShoppingCartDTOs;
using EcommerceAPI.Models;
using EcommerceAPI.Services.Iservices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Services
{
    public class ShoppingCartService : IShoppingCartService
    {
        private readonly ApplicationDbContext _applicationContext;
        public ShoppingCartService(ApplicationDbContext applicationDbContext)
        {
            _applicationContext = applicationDbContext;
        }

        public async Task<ApiResponse<CartResponseDTO>> AddToCartAsync(AddToCartDTO addToCartDTO)
        {
            try
            {
                var product = await _applicationContext.Products.FindAsync(addToCartDTO.ProductId);
                if (product == null)
                {
                    return new ApiResponse<CartResponseDTO>(404, $"Product with id {addToCartDTO.ProductId} not found.");
                }

                if(product.StockQuantity < addToCartDTO.Quantity)
                {
                    return new ApiResponse<CartResponseDTO>(400, $"Only {product.StockQuantity} units of {product.Name} are available.");
                }
                var cart = await _applicationContext.Carts
                     .Include(c => c.CartItems)
                         .ThenInclude(ci => ci.Product)
                     .FirstOrDefaultAsync(c => c.CustomerId == addToCartDTO.CustomerId && !c.IsCheckOut);

                if (cart == null)
                {
                    cart = new Cart
                    {
                        CustomerId = addToCartDTO.CustomerId,
                        IsCheckOut = false,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        CartItems = new List<CartItem>()
                    };
                    // Add the new cart to the database and save changes to generate an Id.
                    _applicationContext.Carts.Add(cart);
                    await _applicationContext.SaveChangesAsync();
                }
                var existingCartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == addToCartDTO.ProductId);
                if (existingCartItem != null)
                {
                    // If the new total quantity exceeds stock, return an error.
                    if (existingCartItem.Quantity + addToCartDTO.Quantity > product.StockQuantity)
                    {
                        return new ApiResponse<CartResponseDTO>(400, $"Adding {addToCartDTO.Quantity} exceeds available stock.");
                    }
                    // Update the quantity and recalculate the total price for this cart item.
                    existingCartItem.Quantity += addToCartDTO.Quantity;
                    existingCartItem.TotalPrice = (existingCartItem.UnitPrice - existingCartItem.Discount) * existingCartItem.Quantity;
                    existingCartItem.UpdatedAt = DateTime.UtcNow;
                    // Mark the cart item as modified.
                    _applicationContext.CartItems.Update(existingCartItem);
                }
                else
                {
                    // Calculate discount per unit, if applicable.
                    var discount = product.DiscountPercentage > 0 ? product.Price * product.DiscountPercentage / 100 : 0;
                    // Create a new CartItem with the product and quantity details.
                    var cartItem = new CartItem
                    {
                        CartId = cart.Id,
                        ProductId = product.Id,
                        Quantity = addToCartDTO.Quantity,
                        UnitPrice = product.Price,
                        Discount = discount,
                        TotalPrice = (product.Price - discount) * addToCartDTO.Quantity,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };
                    // Add the new cart item to the database context.
                    _applicationContext.CartItems.Add(cartItem);
                }
                // Update the cart's last updated timestamp.
                cart.UpdatedAt = DateTime.UtcNow;
                _applicationContext.Carts.Update(cart);
                await _applicationContext.SaveChangesAsync();
                // Reload the cart with the latest details (including related CartItems and Products).
                cart = await _applicationContext.Carts
                    .Include(c => c.CartItems)
                        .ThenInclude(ci => ci.Product)
                    .FirstOrDefaultAsync(c => c.Id == cart.Id) ?? new Cart();
                // Map the cart entity to the DTO, which includes price calculations.
                var cartDTO = MapCartDto(cart);
                return new ApiResponse<CartResponseDTO>(200, cartDTO);
            }
            catch (Exception ex)
            {
                // Return error response in case of exceptions.
                return new ApiResponse<CartResponseDTO>(500, $"An unexpected error occurred while processing your request, Error: {ex.Message}");
            }
        }
                
        public async Task<ApiResponse<ConfirmationResponseDTO>> ClearCartAsync(int customerId)
        {
            try
            {

                var cart = await _applicationContext.Carts.
                    Include(c => c.CartItems).
                    FirstOrDefaultAsync(c => c.CustomerId == customerId && !c.IsCheckOut);
                if (cart == null)
                {
                    return new ApiResponse<ConfirmationResponseDTO>(404, $"Cart for Customer with id {customerId} not found.");
                }
                if(cart.CartItems.Any())
                {
                    _applicationContext.CartItems.RemoveRange(cart.CartItems);
                    cart.UpdatedAt = DateTime.UtcNow;
                    //_applicationContext.Carts.Update(cart);
                    await _applicationContext.SaveChangesAsync();
                }

                return new ApiResponse<ConfirmationResponseDTO>(200, $"Cart has been ceard sucessfully,,");
            }
            catch (Exception ex)
            {
                return new ApiResponse<ConfirmationResponseDTO>(500, $"An unexpected error occurred while processing your request, Error: {ex.Message}");
            }
        }

        public async Task<ApiResponse<CartResponseDTO>> GetCartByCustomerIdAsync(int customerId)
        {
            try
            {
                var GetCart = await _applicationContext.Carts
                                        .Include(C => C.CartItems)
                                        .ThenInclude(ci => ci.Product)
                                        .FirstOrDefaultAsync(c => c.CustomerId == customerId && !c.IsCheckOut);
                if (GetCart == null)
                {
                    var emptyCartDTO = new CartResponseDTO
                    {
                        CustomerId = customerId,
                        IsCheckedOut = false,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        CartItems = new List<CartItemResponseDTO>(),
                        TotalBasePrice = 0,
                        TotalDiscount = 0,
                        TotalAmount = 0
                    };

                    return new ApiResponse<CartResponseDTO>(200, emptyCartDTO);
                }
                var cartDTO = MapCartDto(GetCart);

                return new ApiResponse<CartResponseDTO>(200, cartDTO);

            }
            catch (Exception ex)
            {
                return new ApiResponse<CartResponseDTO>(500, $"An unexpected error occurred while processing your request, Error: {ex.Message}");
            }
        }

        public async Task<ApiResponse<CartResponseDTO>> RemoveCartItemAsync(RemoveCartItemDTO removeCartItemDTO)
        { 
            var cart= await _applicationContext.CartItems
                .Include(ci => ci.Cart)
                .FirstOrDefaultAsync(ci => ci.Id == removeCartItemDTO.CartItemId && ci.Cart.CustomerId == removeCartItemDTO.CustomerId && !ci.Cart.IsCheckOut);
            if (cart == null)
            {
                return new ApiResponse<CartResponseDTO>(404, $"Cart Item with id {removeCartItemDTO.CartItemId} for Customer with id {removeCartItemDTO.CustomerId} not found.");
            }

            _applicationContext.CartItems.Remove(cart);
            cart.Cart.UpdatedAt = DateTime.UtcNow;
            _applicationContext.Carts.Update(cart.Cart);
            await _applicationContext.SaveChangesAsync();

            var updatedCart = await _applicationContext.Carts
                                        .Include(c => c.CartItems)
                                        .ThenInclude(ci => ci.Product)
                                        .FirstOrDefaultAsync(c => c.Id == cart.CartId) ?? new Cart();

            return new ApiResponse<CartResponseDTO>(200, MapCartDto(updatedCart));
        }

        public async Task<ApiResponse<CartResponseDTO>> UpdateCartItemAsync(UpdateCartItemDTO updateCartItemDTO)
        {
            try
            {
                var UpdateCart = await _applicationContext.Carts.Include(c => c.CartItems)
                                                                .ThenInclude(ci => ci.Product)
                                                                .FirstOrDefaultAsync(c => c.CustomerId == updateCartItemDTO.CustomerId && !c.IsCheckOut);
                if (UpdateCart == null)
                {
                    return new ApiResponse<CartResponseDTO>(404, $"Cart for Customer with id {updateCartItemDTO.CustomerId} not found.");
                }

                var CartItem = UpdateCart.CartItems.FirstOrDefault(ci => ci.CartId == updateCartItemDTO.CartItemId);
                if (CartItem == null)
                {
                    return new ApiResponse<CartResponseDTO>(404, $"Cart Ite,m Not Found..");
                }

                if(updateCartItemDTO.Quantity> CartItem.Product.StockQuantity)
                {
                    return new ApiResponse<CartResponseDTO>(400, $"Only {CartItem.Product.StockQuantity} units of {CartItem.Product.Name} are available.");
                }
               
                CartItem.Quantity = updateCartItemDTO.Quantity;
                CartItem.TotalPrice = (CartItem.UnitPrice - CartItem.Discount) * CartItem.Quantity;
                CartItem.UpdatedAt = DateTime.UtcNow;
                _applicationContext.CartItems.Update(CartItem);

                UpdateCart.UpdatedAt = DateTime.UtcNow;
                _applicationContext.Carts.Update(UpdateCart);
                await _applicationContext.SaveChangesAsync();

                return new ApiResponse<CartResponseDTO>(200, MapCartDto(UpdateCart));
            }
            catch (Exception ex)
            {
                return new ApiResponse<CartResponseDTO>(500, $"An unexpected error occurred while processing your request, Error: {ex.Message}");
            }
            
        }


        private CartResponseDTO MapCartDto(Cart cart)
        {
            var CartItemsDto = cart.CartItems?.Select(ci => new CartItemResponseDTO
            {
                Id = ci.Id,
                ProductId = ci.ProductId,
                ProdcutName = ci.Product?.Name,
                Quantity = ci.Quantity,
                UnitPrice = ci.UnitPrice,
                Discount = ci.Discount,
                TotalPrice = ci.TotalPrice

            }).ToList() ?? new List<CartItemResponseDTO>();

            decimal totalBasePrice = 0;
            decimal totalDiscount = 0;
            decimal totalAmount = 0;
            foreach(var item in CartItemsDto)
            {
                totalBasePrice += item.UnitPrice * item.Quantity;
                totalDiscount += item.Discount;
                totalAmount += item.TotalPrice;
            }

            return new CartResponseDTO
            {
                Id = cart.Id,
                CustomerId = cart.CustomerId,
                IsCheckedOut = cart.IsCheckOut,
                CreatedAt = cart.CreatedAt,
                UpdatedAt = cart.UpdatedAt,
                CartItems = CartItemsDto,
                TotalBasePrice = totalBasePrice,
                TotalDiscount = totalDiscount,
                TotalAmount = totalAmount
            };

        }
    }
}
