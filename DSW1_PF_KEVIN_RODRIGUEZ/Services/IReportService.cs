using DSW1_PF_KEVIN_RODRIGUEZ.Models;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Services;

public interface IReportService
{
    Task<ServiceResult<CashReport>> GetCashReportAsync(DateTime from, DateTime to);
    Task<ServiceResult<MemberReport>> GetMemberReportAsync(int memberId);
}
