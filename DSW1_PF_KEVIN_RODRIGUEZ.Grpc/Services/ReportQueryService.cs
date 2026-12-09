using System.Globalization;
using Grpc.Core;
using DSW1_PF_KEVIN_RODRIGUEZ.Grpc.Repositories;
using DSW1_PF_KEVIN_RODRIGUEZ.Protos;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Grpc.Services;

public class ReportQueryService(IReportRepository reportRepository) : ReportQuery.ReportQueryBase
{
    public override async Task<CashReportReply> GetCashReport(CashReportRequest request, ServerCallContext context)
    {
        if (!DateTime.TryParse(request.From, CultureInfo.InvariantCulture, out var from) ||
            !DateTime.TryParse(request.To, CultureInfo.InvariantCulture, out var to) ||
            from.Date > to.Date)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "El periodo no es válido"));
        }

        return await reportRepository.GetCashReportAsync(from, to);
    }

    public override async Task<MemberReportReply> GetMemberReport(MemberReportRequest request, ServerCallContext context)
    {
        return await reportRepository.GetMemberReportAsync(request.MemberId)
            ?? throw new RpcException(new Status(StatusCode.NotFound, "Socio no encontrado"));
    }
}
