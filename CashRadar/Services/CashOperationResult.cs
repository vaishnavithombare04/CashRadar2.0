namespace CashRadar.Services
{
    public enum CashOperationErrorType
    {
        None,
        Validation,
        NotFound,
        InsufficientNotes,
        ConcurrencyConflict,
        Overflow
    }

    public sealed class CashOperationResult
    {
        public bool Succeeded { get; private init; }
        public CashOperationErrorType ErrorType { get; private init; }
        public long? CashUpdateId { get; private init; }
        public decimal? TotalEstimatedCash { get; private init; }
        public string? Message { get; private init; }
        public IReadOnlyList<string> Errors { get; private init; } = [];

        public static CashOperationResult Success(long cashUpdateId, decimal totalEstimatedCash, string message) => new()
        {
            Succeeded = true,
            ErrorType = CashOperationErrorType.None,
            CashUpdateId = cashUpdateId,
            TotalEstimatedCash = totalEstimatedCash,
            Message = message
        };

        public static CashOperationResult Failure(
            CashOperationErrorType errorType,
            string message,
            IReadOnlyList<string>? errors = null) => new()
        {
            Succeeded = false,
            ErrorType = errorType,
            Message = message,
            Errors = errors ?? [message]
        };
    }
}
