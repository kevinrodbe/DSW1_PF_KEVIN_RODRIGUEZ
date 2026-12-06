using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using DSW1_PF_KEVIN_RODRIGUEZ.Hubs;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Models.Requests;
using DSW1_PF_KEVIN_RODRIGUEZ.Repositories;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Services;

public class PaymentService(IPaymentRepository paymentRepository, IHubContext<NotificationsHub> hubContext) : IPaymentService
{
    private const string AlreadyPaid = "Alguna deuda no existe o ya fue pagada. No se registró el pago";

    public async Task<ServiceResult<Payment>> RegisterAsync(PaymentRequest request)
    {
        Payment? payment;
        try
        {
            payment = await paymentRepository.CreateAsync(request.DebtIds.Distinct().Order().ToList(), request.Notes);
        }
        catch (SqlException exception) when (exception.IsDuplicate() || exception.IsDeadlock())
        {
            return ServiceResult<Payment>.Conflict(AlreadyPaid);
        }

        if (payment is null)
        {
            return ServiceResult<Payment>.Conflict(AlreadyPaid);
        }

        await hubContext.Clients.All.SendAsync("PaymentRegistered", payment.Id, payment.TotalAmount);
        return ServiceResult<Payment>.Ok(payment);
    }
}
