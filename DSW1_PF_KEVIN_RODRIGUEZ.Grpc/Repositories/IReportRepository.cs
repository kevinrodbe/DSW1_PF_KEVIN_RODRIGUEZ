using DSW1_PF_KEVIN_RODRIGUEZ.Protos;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Grpc.Repositories;

public interface IReportRepository
{
    Task<CashReportReply> GetCashReportAsync(DateTime from, DateTime to);
    Task<MemberReportReply?> GetMemberReportAsync(int memberId);
}
