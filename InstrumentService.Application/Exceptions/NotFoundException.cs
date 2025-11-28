namespace InstrumentService.Application.Exceptions
{
    public class NotFoundException : ApplicationException
    {
        public NotFoundException(string title, string message) : base(title, message)
        {
        }

        public NotFoundException(string key, object value) : base("Not Found", $"'{key}' {value} was not found.") { }
    }
}
