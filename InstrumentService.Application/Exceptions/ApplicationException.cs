namespace InstrumentService.Application.Exceptions
{
    public class ApplicationException : Exception
    {

        protected ApplicationException(string title, string message) : base(message)
        {
            Title = title;
        }
        public string Title { get; private set; }
    }
}
