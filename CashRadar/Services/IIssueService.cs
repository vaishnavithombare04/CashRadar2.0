using CashRadar.Models.Domain;
using CashRadar.ViewModels.Issue;

namespace CashRadar.Services
{
    public interface IIssueService
    {
        public Task<string> CreateIssueAsync(IssueReportViewModel model, string customerId);
        public Task<List<IssueReport>> GetMyIssueAsync(string customerId);


        public Task<IssueReport?> GetIssueDetailsAsync(long issueId, string customerId);
    }
}
