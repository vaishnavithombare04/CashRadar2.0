using CashRadar.Models.Domain;

namespace CashRadar.Repositories
{
    public interface IIssueRepository
    {
        // 1. Add a new complaint
        Task AddAsync(IssueReport issue);

        // 2. Retrieve all complaints of a customer
        Task<List<IssueReport>> GetByCustomerIdAsync(string customerId);

        // 3. Retrieve a specific complaint belonging
        //    to a particular customer
        Task<IssueReport?> GetByIdAndCustomerIdAsync(long issueId, string customerId);
        // 4. Check whether a reference already exists
        Task<bool> ReferenceExistsAsync(string referenceNumber);
    }
}
