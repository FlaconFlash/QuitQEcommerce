namespace QuitQEcommerce.Exceptions
{
    public class NoEntriesInCollectionException : Exception
    {
        string message;
        public NoEntriesInCollectionException()
        {
            message = "No entries found in the collection.";
        }
        public NoEntriesInCollectionException(string message) : base(message)
        {
            this.message = message;
        }

        public override string Message => message;
    }
}
