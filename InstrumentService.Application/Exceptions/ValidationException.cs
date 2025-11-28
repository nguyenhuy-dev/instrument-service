namespace InstrumentService.Application.Exceptions
{
    public class ValidationException : ApplicationException
    {

        public ValidationException(IReadOnlyDictionary<string, string[]> errorsDictionary) : base("Validation Failure", "Validation failed")
        {
            ErrorsDictionary = errorsDictionary;
        }

        public ValidationException(IReadOnlyDictionary<string, string[]> errorsDictionary, string message) : base("Validation Failure", message)
        {
            ErrorsDictionary = errorsDictionary;
        }
        public IReadOnlyDictionary<string, string[]> ErrorsDictionary { get; }
    }
}
