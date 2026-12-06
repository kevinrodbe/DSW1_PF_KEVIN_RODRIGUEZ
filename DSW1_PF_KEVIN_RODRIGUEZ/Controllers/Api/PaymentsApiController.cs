using Microsoft.AspNetCore.Mvc;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;
using DSW1_PF_KEVIN_RODRIGUEZ.Services;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Controllers.Api;

[Route("api/payments")]
public class PaymentsApiController(IPaymentService paymentService) : ApiControllerBase
{
    [HttpPost]
    public async Task<ActionResult<Payment>> Register(PaymentRequest request)
    {
        var result = await paymentService.RegisterAsync(request);
        return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : Failure(result);
    }
}
