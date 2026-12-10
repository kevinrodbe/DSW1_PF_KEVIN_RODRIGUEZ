using System.Globalization;
using Grpc.Core;
using DSW1_PF_KEVIN_RODRIGUEZ.Models;
using DSW1_PF_KEVIN_RODRIGUEZ.Protos;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Services;

public class ReportService(ReportQuery.ReportQueryClient client, ILogger<ReportService> logger) : IReportService
{
    public async Task<ServiceResult<CashReport>> GetCashReportAsync(DateTime from, DateTime to)
    {
        try
        {
            var reply = await client.GetCashReportAsync(new CashReportRequest
            {
                From = from.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                To = to.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            });

            var items = reply.Items.Select(item => new CashReportItem
            {
                PaymentId = item.PaymentId,
                PaidAt = ParseDate(item.PaidAt),
                DebtId = item.DebtId,
                StallCode = item.StallCode,
                OwnerName = item.OwnerName,
                ConceptName = item.ConceptName,
                Amount = ParseAmount(item.Amount)
            }).ToList();

            return ServiceResult<CashReport>.Ok(new CashReport
            {
                From = from.Date,
                To = to.Date,
                TotalAmount = items.Sum(item => item.Amount),
                PaymentCount = items.Select(item => item.PaymentId).Distinct().Count(),
                Items = items
            });
        }
        catch (RpcException exception)
        {
            return ToFailure<CashReport>(exception);
        }
    }

    public async Task<ServiceResult<MemberReport>> GetMemberReportAsync(int memberId)
    {
        try
        {
            var reply = await client.GetMemberReportAsync(new MemberReportRequest { MemberId = memberId });
            var pending = reply.Debts.Where(debt => debt.PaidAt == "").Select(ToDebt).ToList();
            var paid = reply.Debts.Where(debt => debt.PaidAt != "").Select(ToDebt).ToList();

            return ServiceResult<MemberReport>.Ok(new MemberReport
            {
                MemberId = reply.MemberId,
                DocumentNumber = reply.DocumentNumber,
                FullName = reply.FullName,
                TotalPending = pending.Sum(debt => debt.Amount),
                TotalPaid = paid.Sum(debt => debt.Amount),
                Stalls = reply.Stalls.Select(stall => new MemberReportStall
                {
                    Id = stall.Id,
                    Code = stall.Code,
                    Description = stall.Description
                }).ToList(),
                PendingDebts = pending,
                PaidDebts = paid
            });
        }
        catch (RpcException exception)
        {
            return ToFailure<MemberReport>(exception);
        }
    }

    private ServiceResult<T> ToFailure<T>(RpcException exception)
    {
        switch (exception.StatusCode)
        {
            case StatusCode.NotFound:
                return ServiceResult<T>.NotFound(exception.Status.Detail);
            case StatusCode.InvalidArgument:
                return ServiceResult<T>.Invalid(exception.Status.Detail);
            default:
                logger.LogError(exception, "Error al consumir el servicio gRPC");
                return ServiceResult<T>.Unavailable("El servicio de reportes no está disponible");
        }
    }

    private static MemberReportDebt ToDebt(DebtReply debt) => new()
    {
        Id = debt.Id,
        StallCode = debt.StallCode,
        ConceptName = debt.ConceptName,
        Amount = ParseAmount(debt.Amount),
        IssuedAt = ParseDate(debt.IssuedAt),
        PaidAt = debt.PaidAt == "" ? null : ParseDate(debt.PaidAt)
    };

    private static DateTime ParseDate(string value) => DateTime.Parse(value, CultureInfo.InvariantCulture);

    private static decimal ParseAmount(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);
}
