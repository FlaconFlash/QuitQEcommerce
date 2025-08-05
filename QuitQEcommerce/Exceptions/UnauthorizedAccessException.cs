namespace QuitQEcommerce.Exceptions
{
    [Serializable]
    public class UnauthorizedAccessException : Exception
    {
        string message;
        public UnauthorizedAccessException()
        {
            message = "You are not authorized to perform this action.";
        }
        public UnauthorizedAccessException(string message) : base(message)
        {
            this.message = message;
        }

        public override string Message => message;
    }

}
