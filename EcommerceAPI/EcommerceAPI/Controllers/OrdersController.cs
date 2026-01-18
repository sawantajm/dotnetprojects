using Azure;
using EcommerceAPI.DTOs;
using EcommerceAPI.DTOs.OrderDTOs;
using EcommerceAPI.Services.Iservices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost("CreateOrder")]

        public async Task<ActionResult<ApiResponse<OrderResponseDTO>>> CreateNewOrder([FromBody] OrderCreateDTO orderDto)
        {
            var _response = await _orderService.CreateOrderAsync(orderDto);
            if (_response.StatusCode != 200)
            {
                return StatusCode(_response.StatusCode, _response);
            }
            return Ok(_response);
        }

        [HttpGet("GetOrderByID/{id}")]
        public async Task<ActionResult<ApiResponse<OrderResponseDTO>>> GetOrderById(int id)
        {
            var _response = await _orderService.GetOrderByIdAsync(id);
            if (_response.StatusCode != 200)
            {
                return StatusCode(_response.StatusCode, _response);
            }
            return Ok(_response);
        }

        [HttpPut("UpdateOrderStatus")]
        public async Task<ActionResult<ApiResponse<ConfirmationResponseDTO>>> UpdateOrderStatus([FromBody] OrderStatusUpdateDTO statusDto)
        {
            var _response = await _orderService.UpdateOrderStatusAsync(statusDto);
            if (_response.StatusCode != 200)
            {
                return StatusCode(_response.StatusCode, _response);
            }
            return Ok(_response);
        }
        [HttpGet("GetAllOrders")]
        public async Task<ActionResult<ApiResponse<List<OrderResponseDTO>>>> GetAllOrders(int pageid, int pagesize)
        {
            var _response = await _orderService.GetAllOrdersAsync();

            if (_response.StatusCode != 200)
            {
                return StatusCode(_response.StatusCode, _response);
            }
            var _perpagerecored = _response.Data
                .Skip((pageid - 1) * pagesize)
                .Take(pagesize)
                .ToList();
            return Ok(_perpagerecored);
        }

        [HttpGet("GetOrderByCustomer/{CustomerId}")]
        public async Task<ActionResult<ApiResponse<List<OrderResponseDTO>>>> GetOrderByCustomer(int CustomerId)
        {
            var _GetCutomerOrder = await _orderService.GetOrdersByCustomerAsync(CustomerId);
            if (_GetCutomerOrder.StatusCode != 200)
            {
                return StatusCode(_GetCutomerOrder.StatusCode, _GetCutomerOrder);
            }
            return Ok(_GetCutomerOrder);
        }
    }
}
