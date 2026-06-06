using Delivery_Management_System.Interface.Admin.V1.Order;
using Delivery_Management_System.Models;
using Delivery_Management_System.dto;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Authorization;

// using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;

namespace Delivery_Management_System.Controller.Admin.V1.Order
{
    /// <summary>
    /// Handles order management endpoints for the admin dashboard.
    /// </summary>
    [ApiController]
    [Route("api/admin/v1/orders")]
    [Authorize]
    public class OrderController : ControllerBase
    {

        private readonly IOrder _orderService;

        public OrderController(IOrder orderService)
        {
            _orderService = orderService;
        }


        /// <summary>
        /// Returns all available delivery orders.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync<Orders>();
            return Ok(orders);
        }

        /// <summary>
        /// Returns one order by its unique identifier.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _orderService.GetOrderByIdAsync<Orders>(id);
            if (order == null)
            {
                return NotFound();
            }
            return Ok(order);
        }


        /// <summary>
        /// Creates a new delivery order.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderdto order)
        {
            var createdOrder = await _orderService.CreateOrderAsync<Orders>(order);
            return CreatedAtAction(nameof(GetOrderById), new { id = createdOrder.Id }, createdOrder);
        }


        /// <summary>
        /// Updates an existing delivery order.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, [FromBody] UpdateOrderdto order)
        {
            var updatedOrder = await _orderService.UpdateOrderAsync<Orders>(id, order);
            if (updatedOrder == null)
            {
                return NotFound();
            }
            return Ok(updatedOrder);
        }

        /// <summary>
        /// Deletes an order from the system.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var deletedOrder = await _orderService.DeleteOrderAsync<Orders>(id);
            if (deletedOrder == null)
            {
                return NotFound();
            }
            return Ok(deletedOrder);
        }
    }
}