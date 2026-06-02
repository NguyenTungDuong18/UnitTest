using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TetPee.Service.Models;
using TetPee.Service.Order;

namespace TetPee.Api.Controllers;

[Authorize]
[ApiController]
[Route("[controller]")]
public class OrderController : ControllerBase
{
    private readonly IService _orderService;

    public OrderController(IService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost("")]
    public async Task<IActionResult> CreateOrder(Request.CreateOrderRequest request)
    {
        var result = await _orderService.CreateOrder(request);
        return Ok(ApiResponseFactory.SuccessResponse(result, "Order created", HttpContext.TraceIdentifier));
    }

    [HttpPost("sepay/webhook")]
    public async Task<IActionResult> SepayWebhook(Request.SepayWebhookRequest request)
    {
        await _orderService.SepayWebhookHandler(request);
        return Ok(ApiResponseFactory.SuccessResponse("", "Webhook response", HttpContext.TraceIdentifier));
    }
    [HttpDelete("")]
    // tìm những sản phẩm chúa trong cart với các id sau productIds của UserId
    // tìm được rồi thì xóa đi 
    // _dbContext.RemoveRange();
    public async Task<IActionResult> CancelOrder([FromQuery] Guid productId)
    {

        // await _orderService.CancelOrder(productId);
        return Ok(ApiResponseFactory.SuccessResponse("", "Order cancelled", HttpContext.TraceIdentifier));
    }
}