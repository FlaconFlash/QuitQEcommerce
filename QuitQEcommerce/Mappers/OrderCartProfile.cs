using AutoMapper;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Cart;
using QuitQEcommerce.Models.DTOs.Order;

namespace QuitQEcommerce.Mappers
{
    public class OrderCartProfile : Profile
    {
        public OrderCartProfile()
        {
            // Cart Mappings
            CreateMap<Cart, AddToCartDTO>().ReverseMap();
            CreateMap<Cart, UpdateCartItemDTO>().ReverseMap();

            CreateMap<Cart, CartItemDTO>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product != null ? src.Product.ProductName : string.Empty))
                .ForMember(dest => dest.ProductThumbnail, opt => opt.MapFrom(src => src.Product != null ? src.Product.ThumbnailImage : string.Empty))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.CartDetails != null && src.CartDetails.Any() ? src.CartDetails.FirstOrDefault().Price : 0.0)) // Assuming CartDetails exists and price is consistent
                .ForMember(dest => dest.Subtotal, opt => opt.MapFrom(src => (src.CartDetails != null && src.CartDetails.Any() ? src.CartDetails.FirstOrDefault().Price : 0.0) * src.Quantity));

            CreateMap<Cart, CartDTO>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.UserName : string.Empty))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.CartDetails != null ? src.CartDetails.Select(cd => new CartItemDTO
                {
                    CartId = cd.CartId,
                    ProductId = cd.ProductId,
                    ProductName = cd.Product != null ? cd.Product.ProductName : string.Empty,
                    ProductThumbnail = cd.Product != null ? cd.Product.ThumbnailImage : string.Empty,
                    Quantity = cd.Quantity,
                    Price = cd.Price,
                    Subtotal = cd.Quantity * cd.Price
                }).ToList() : new List<CartItemDTO>()))
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.CartDetails != null ? src.CartDetails.Sum(cd => cd.Quantity * cd.Price) : 0.0));


            // Order Mappings
            CreateMap<Order, OrderDTO>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.UserName : string.Empty))
                .ForMember(dest => dest.ShippingAddressDetails, opt => opt.MapFrom(src =>
                    src.ShippingAddress != null ?
                    $"{src.ShippingAddress.DoorNumber}, {src.ShippingAddress.StreetName}, {src.ShippingAddress.BuildingName}, {(src.ShippingAddress.CityMaster != null ? src.ShippingAddress.CityMaster.CityName : string.Empty)}, {src.ShippingAddress.Zipcode}" : string.Empty)) // Modified this line
                .ForMember(dest => dest.OrderStatusName, opt => opt.MapFrom(src => src.OrderStatusMaster != null ? src.OrderStatusMaster.StatusName : string.Empty))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderDetails != null ? src.OrderDetails.Select(od => new OrderItemDTO
                {
                    ProductId = od.ProductId,
                    ProductName = od.Product != null ? od.Product.ProductName : string.Empty,
                    Quantity = od.Quantity,
                    Price = od.Price,
                    Subtotal = od.Quantity * od.Price
                }).ToList() : new List<OrderItemDTO>()))
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.OrderDetails != null ? src.OrderDetails.Sum(od => od.Quantity * od.Price) : 0.0));

            CreateMap<OrderDetails, OrderItemDTO>().ReverseMap();
            CreateMap<UpdateOrderStatusDTO, Order>().ReverseMap();
        }
    }
}