namespace InstrumentService.Application.Exceptions
{
    public class ForbiddenAccessException : ApplicationException
    {
        public ForbiddenAccessException(string title, string message) : base(title, message)
        {
        }

        public ForbiddenAccessException(string message) : base("Forbidden Access", message) { }

        public ForbiddenAccessException() : base("Forbidden Access", "User does not have permission to access this resource.") { }
    }
}
