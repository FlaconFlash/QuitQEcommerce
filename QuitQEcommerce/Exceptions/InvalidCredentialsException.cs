namespace QuitQEcommerce.Exceptions
{
    [Serializable]
    public class InvalidCredentialsException : Exception
    {
        string message;
        public InvalidCredentialsException()
        {
            message = "Invalid username or password.";
        }
        public InvalidCredentialsException(string message) : base(message)
        {
            this.message = message;
        }

        public override string Message => message;
    }
}
