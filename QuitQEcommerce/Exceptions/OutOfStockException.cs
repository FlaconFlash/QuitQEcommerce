namespace QuitQEcommerce.Exceptions
{
    [Serializable]
    public class OutOfStockException : Exception
    {
        string message;
        public OutOfStockException()
        {
            message = "Product is out of stock or requested quantity exceeds available stock.";
        }
        public OutOfStockException(string message) : base(message)
        {
            this.message = message;
        }

        public override string Message => message;
    }
}
