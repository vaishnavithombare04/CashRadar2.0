using CashRadar.Models.Domain;
using CashRadar.Data;
using Microsoft.EntityFrameworkCore;

namespace CashRadar.Repositories
{
    public class IssueRepository: IIssueRepository
    {
        private readonly ApplicationDbContext _context;
        public IssueRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<IssueReport>> GetByCustomerIdAsync(string customerId)
        {
            var query = await _context.IssueReports
                .Include(i=>i.Atm)
                    .Where(a => a.CustomerId==customerId)
                  
                    .OrderByDescending(a=>a.CreatedAtUtc)
              .ToListAsync();
            return query;
        }

        public async Task<IssueReport?> GetByIdAndCustomerIdAsync(
    long issueId, string customerId)
        {
            var issue = await _context.IssueReports

                // Load associated ATM details
                .Include(i => i.Atm)

                // Load associated complaint history
                .Include(i => i.History)

                // Filter by complaint ID and customer ownership
                .Where(i => i.IssueId == issueId
                         && i.CustomerId == customerId)

                // Retrieve a single complaint
                .FirstOrDefaultAsync();

            return issue;
        }

        public async Task<bool> ReferenceExistsAsync(string referenceNumber)
        {
            var exists = await _context.IssueReports
                .AnyAsync(a => a.ReferenceNumber == referenceNumber);


                return exists;
        }

        

        public async Task AddAsync(IssueReport issue)
        {
             await _context.IssueReports.AddAsync(issue);
            
        }
    }
}
