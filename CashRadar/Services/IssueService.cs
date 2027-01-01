using CashRadar.Data;
using CashRadar.Models.Domain;
using CashRadar.Models.Enums;
using CashRadar.Repositories;
using CashRadar.ViewModels.Issue;

namespace CashRadar.Services
{
    public class IssueService : IIssueService
    {
        // Dependencies
        private readonly IIssueRepository issueRepository;
        private readonly IAtmRepository atmRepository;
        private readonly IAuditService auditService;
        private readonly ApplicationDbContext context;

        // Constructor dependency injection
        public IssueService(
            IIssueRepository issueRepository,
            IAtmRepository atmRepository,
            IAuditService auditService,
            ApplicationDbContext context)
        {
            this.issueRepository = issueRepository;
            this.atmRepository = atmRepository;
            this.auditService = auditService;
            this.context = context;
        }

        // Create a new customer complaint
        public async Task<string> CreateIssueAsync(
            IssueReportViewModel model, string customerId)
        {
            // Step 1: Validate customer ID
            if (string.IsNullOrWhiteSpace(customerId))
            {
                throw new InvalidOperationException(
                    "Invalid customer.");
            }

            // Step 2: Retrieve the selected ATM
            var atm = await atmRepository
                .GetByIdAsync(model.AtmId);

            // Validate ATM existence and active status
            if (atm == null || !atm.IsActive)
            {
                throw new InvalidOperationException(
                    "ATM does not exist or is inactive.");
            }

            // Step 3: Validate issue type
            if (model.IssueType == null ||
                !Enum.IsDefined(model.IssueType.Value))
            {
                throw new InvalidOperationException(
                    "Please select a valid issue type.");
            }

            // Step 4: Validate description
            if (string.IsNullOrWhiteSpace(model.Description))
            {
                throw new InvalidOperationException(
                    "Description is required.");
            }

            var description = model.Description.Trim();

            if (description.Length > 1000)
            {
                throw new InvalidOperationException(
                    "Description cannot exceed 1000 characters.");
            }

            // Step 5: Generate unique reference number
            var referenceNumber =
                await GenerateReferenceNumberAsync();

            // Use the same timestamp for related records
            var currentTime = DateTime.UtcNow;

            // Step 6: Map ViewModel to domain entity
            var issue = new IssueReport
            {
                ReferenceNumber = referenceNumber,
                AtmId = model.AtmId,
                CustomerId = customerId,
                IssueType = model.IssueType.Value,
                Description = description,
                Status = IssueStatus.Open,
                CreatedAtUtc = currentTime,
                UpdatedAtUtc = currentTime
            };

            // Step 7: Start a database transaction
            await using var transaction =
                await context.Database.BeginTransactionAsync();

            try
            {
                // Step 8: Add complaint to change tracker
                await issueRepository.AddAsync(issue);

                // Save complaint and obtain generated IssueId
                await context.SaveChangesAsync();

                // Step 9: Create initial issue history
                var history = new IssueHistory
                {
                    IssueId = issue.IssueId,
                    OldStatus = null,
                    NewStatus = IssueStatus.Open,
                    ChangedByUserId = customerId,
                    Notes = "Issue reported by customer.",
                    ChangedAtUtc = currentTime
                };

                // Add history to change tracker
                await context.IssueHistories.AddAsync(history);

                // Step 10: Record audit activity
                // Verify this method signature against
                // your teammate's IAuditService implementation.
                await auditService.StageAsync(
                    customerId,
                    "ISSUE_CREATED",
                    "IssueReport",
                    issue.IssueId.ToString(),
                    $"Issue created: {referenceNumber}"
                );

                // Save history and pending audit changes
                await context.SaveChangesAsync();

                // Step 11: Commit all database operations
                await transaction.CommitAsync();

                // Step 12: Return complaint reference number
                return referenceNumber;
            }
            catch
            {
                // Undo database changes if any operation fails
                await transaction.RollbackAsync();

                // Forward exception to the calling method
                throw;
            }
        }

        // Generate a unique complaint reference number
        private async Task<string> GenerateReferenceNumberAsync()
        {
            string referenceNumber;

            do
            {
                // Generate current UTC date
                string date =
                    DateTime.UtcNow.ToString("yyyyMMdd");

                // Generate a random identifier
                string randomId = Guid.NewGuid()
                    .ToString("N")
                    .ToUpperInvariant();

                // Combine date and random identifier
                referenceNumber = $"ISS-{date}-{randomId}";

            }
            // Generate again if reference already exists
            while (await issueRepository
                .ReferenceExistsAsync(referenceNumber));

            return referenceNumber;
        }

        // Retrieve a particular complaint belonging
        // to the authenticated customer
        public async Task<IssueReport?> GetIssueDetailsAsync(
            long issueId, string customerId)
        {
            var issue = await issueRepository
                .GetByIdAndCustomerIdAsync(issueId, customerId);

            return issue;
        }

        // Retrieve all complaints belonging to a customer
        public async Task<List<IssueReport>> GetMyIssueAsync(
            string customerId)
        {
            var issues = await issueRepository
                .GetByCustomerIdAsync(customerId);

            return issues;
        }
    }
}