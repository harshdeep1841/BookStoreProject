using System.Security.Claims;
using BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs.Payment;

namespace BookStoreApp.Controllers;
[Authorize(Roles = "User")]
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    // POST: api/payment/create
    [HttpPost("create")]
    public async Task<IActionResult> CreatePayment()
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { message = "Invalid user identity." });

        try
        {
            var payment = await _paymentService.CreatePaymentAsync(userId);
            return Ok(payment);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // POST: api/payment/{paymentId}/process
    [HttpPost("{paymentId:guid}/process")]
    public async Task<IActionResult> ProcessPayment(
        Guid paymentId,
        [FromBody] ProcessPaymentRequest request)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { message = "Invalid user identity." });

        try
        {
            var payment = await _paymentService.ProcessPaymentAsync(
                userId,
                paymentId,
                request);

            return Ok(payment);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/payment/{paymentId}
    [HttpGet("{paymentId:guid}")]
    public async Task<IActionResult> GetPayment(Guid paymentId)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { message = "Invalid user identity." });

        try
        {
            var payment = await _paymentService.GetPaymentByIdAsync(
                userId,
                paymentId);

            return Ok(payment);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    // GET: api/payment/history
    [HttpGet("history")]
    public async Task<IActionResult> GetPaymentHistory()
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { message = "Invalid user identity." });

        var payments = await _paymentService.GetPaymentHistoryAsync(userId);

        return Ok(payments);
    }

    // Extract authenticated user's ID from JWT
    private bool TryGetUserId(out Guid userId)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(userIdClaim, out userId);
    }
}
