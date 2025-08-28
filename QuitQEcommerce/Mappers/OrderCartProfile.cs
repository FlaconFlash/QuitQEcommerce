using AutoMapper;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Cart;
using QuitQEcommerce.Models.DTOs.Order;
using System.Collections.Generic;
using System.Linq;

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
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.CartDetails != null && src.CartDetails.Any() ? src.CartDetails.FirstOrDefault().Price : 0.0))
                .ForMember(dest => dest.Subtotal, opt => opt.MapFrom(src => (src.CartDetails != null && src.CartDetails.Any() ? src.CartDetails.FirstOrDefault().Price : 0.0) * src.Quantity));

            CreateMap<Cart, CartDTO>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.UserName : string.Empty))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.CartDetails != null ? src.CartDetails.Select(cd => new OrderItemDTO
                {
                    ProductId = cd.ProductId,
                    ProductName = cd.Product != null ? cd.Product.ProductName : string.Empty,
                    Quantity = cd.Quantity,
                    Price = cd.Price,
                    Subtotal = cd.Quantity * cd.Price,
                    SellerId = cd.Product != null ? cd.Product.SellerId : 0
                }).ToList() : new List<OrderItemDTO>()))
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.CartDetails != null ? src.CartDetails.Sum(cd => cd.Quantity * cd.Price) : 0.0));


            // Order Mappings
            CreateMap<Order, OrderDTO>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.UserName : string.Empty))
                .ForMember(dest => dest.ShippingAddressDetails, opt => opt.MapFrom(src =>
                    src.ShippingAddress != null ?
                    $"{src.ShippingAddress.DoorNumber}, {src.ShippingAddress.StreetName}, {src.ShippingAddress.BuildingName}, {(src.ShippingAddress.CityMaster != null ? src.ShippingAddress.CityMaster.CityName : string.Empty)}, {src.ShippingAddress.Zipcode}" : string.Empty))
                .ForMember(dest => dest.OrderStatusName, opt => opt.MapFrom(src => src.OrderStatusMaster != null ? src.OrderStatusMaster.StatusName : string.Empty))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderDetails))
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.OrderDetails != null ? src.OrderDetails.Sum(od => od.Quantity * od.Price) : 0.0));

            // Corrected mapping to be more explicit
            CreateMap<OrderDetails, OrderItemDTO>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product != null ? src.Product.ProductName : string.Empty))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
                // The Subtotal property should be calculated, not directly mapped
                .ForMember(dest => dest.Subtotal, opt => opt.MapFrom(src => src.Quantity * src.Price))
                // This is the crucial fix that ensures SellerId is mapped correctly from the nested Product entity
                .ForMember(dest => dest.SellerId, opt => opt.MapFrom(src => src.Product != null ? src.Product.SellerId : 0));

            CreateMap<UpdateOrderStatusDTO, Order>().ReverseMap();
        }
    }
}