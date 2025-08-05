namespace QuitQEcommerce.Exceptions
{
    public class NoSuchEntityException : Exception
    {
        string message;
        public NoSuchEntityException()
        {
            message = "No such entity found.";
        }
        public NoSuchEntityException(string message) : base(message)
        {
            this.message = message;
        }

        public override string Message => message;
    }
}
