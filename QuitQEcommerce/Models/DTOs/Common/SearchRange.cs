namespace QuitQEcommerce.Models.DTOs.Common
{
    public class SearchRange<T> where T : IComparable<T>
    {
        public T? MinValue { get; set; }
        public T? MaxValue { get; set; }
    }
}
