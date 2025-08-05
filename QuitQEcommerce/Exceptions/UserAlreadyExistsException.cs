namespace QuitQEcommerce.Exceptions
{
    [Serializable]
    public class UserAlreadyExistsException : Exception
    {
        string message;
        public UserAlreadyExistsException()
        {
            message = "User with this username or email already exists.";
        }
        public UserAlreadyExistsException(string message) : base(message)
        {
            this.message = message;
        }

        public override string Message => message;
    }
}
