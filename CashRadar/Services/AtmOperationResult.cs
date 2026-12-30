namespace CashRadar.Services
{
    public enum AtmOperationErrorType
    {
        None,
        Validation,
        DuplicateCode,
        NotFound,
        ConcurrencyConflict
    }

    public sealed class AtmOperationResult
    {
        public bool Succeeded { get; private init; }
        public AtmOperationErrorType ErrorType { get; private init; }
        public long? AtmId { get; private init; }
        public string? Message { get; private init; }
        public IReadOnlyDictionary<string, string> FieldErrors { get; private init; } = new Dictionary<string, string>();

        public static AtmOperationResult Success(long atmId, string? message = null) => new()
        {
            Succeeded = true,
            ErrorType = AtmOperationErrorType.None,
            AtmId = atmId,
            Message = message
        };

        public static AtmOperationResult Failure(
            AtmOperationErrorType errorType,
            string message,
            IReadOnlyDictionary<string, string>? fieldErrors = null) => new()
        {
            Succeeded = false,
            ErrorType = errorType,
            Message = message,
            FieldErrors = fieldErrors ?? new Dictionary<string, string>()
        };
    }
}
