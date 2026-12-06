using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Services;

public interface IPaymentService
{
    Task<ServiceResult<Payment>> RegisterAsync(PaymentRequest request);
}
