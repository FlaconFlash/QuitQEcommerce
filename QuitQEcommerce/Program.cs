using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using QuitQEcommerce.Contexts;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Repositories;
using QuitQEcommerce.Services;
using QuitQEcommerce.Filters;
using System.Reflection;
using System.Text;
using log4net;
using QuitQEcommerce.Models;
using QuitQEcommerce.Models.DTOs.Auth;
using QuitQEcommerce.Models.DTOs.Authentication;
using QuitQEcommerce.Models.DTOs.Cart;
using QuitQEcommerce.Models.DTOs.Category;
using QuitQEcommerce.Models.DTOs.Common;
using QuitQEcommerce.Models.DTOs.Order;
using QuitQEcommerce.Models.DTOs.Product;
using QuitQEcommerce.Models.DTOs.Region;
using QuitQEcommerce.Models.DTOs.Seller;
using QuitQEcommerce.Models.DTOs.User;
using QuitQEcommerce.Mappers;
using QuitQEcommerce.Exceptions;
using System.Security.Claims;
using System.Collections.Generic;

var builder = WebApplication.CreateBuilder(args);
// Configure log4net
log4net.Config.XmlConfigurator.Configure(new FileInfo("log4net.config"));
try
{
    // Configuring DbContext
    builder.Services.AddDbContext<QuitQEcomContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("QuitQEcomConnection")));
    // Configuring JWT Authentication
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:SecretKey"])),
            ValidateIssuer = false,
            ValidateAudience = false
        };
    });
    builder.Services.AddCors(options => options.AddPolicy("DefaultCORS", opts => {
        opts.AllowAnyMethod()
            .AllowAnyHeader()
            .AllowAnyOrigin();
    }));
    builder.Services.AddControllers(options =>
    {
        options.Filters.Add<CustomExceptionFilter>();
    });
    builder.Services.AddEndpointsApiExplorer();
    // Configuring Swagger for JWT Authorization
    builder.Services.AddSwaggerGen(option =>
    {
        option.SwaggerDoc("v1", new OpenApiInfo { Title = "QuitQ E-commerce API", Version = "v1" });
        // Security scheme for JWT authentication
        option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            In = ParameterLocation.Header,
            Description = "Please enter a valid token",
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            BearerFormat = "JWT",
            Scheme = "Bearer"
        });
        //Global security to all endpoints
        option.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type=ReferenceType.SecurityScheme,
                        Id="Bearer"
                    }
                },
                new string[]{}
            }
        });
    });
    // Configuring AutoMapper
    builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());
    // Register Repositories for Dependency Injection
    builder.Services.AddScoped(typeof(IRepositoryDB<,>), typeof(RepositoryDB<,>));
    builder.Services.AddScoped<IAuthUserRepository, AuthUserRepository>();
    builder.Services.AddScoped<IUserRepository, UserRepository>();
    builder.Services.AddScoped<ISellerRepository, SellerRepository>();
    builder.Services.AddScoped<IProductRepository, ProductRepository>();
    builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
    builder.Services.AddScoped<ICartRepository, CartRepository>();
    builder.Services.AddScoped<ICartDetailsRepository, CartDetailsRepository>();
    builder.Services.AddScoped<IOrderRepository, OrderRepository>();
    builder.Services.AddScoped<IOrderDetailsRepository, OrderDetailsRepository>();
    builder.Services.AddScoped<IAddressRepository, AddressRepository>();
    builder.Services.AddScoped<ICityMasterRepository, CityMasterRepository>();
    builder.Services.AddScoped<IStateMasterRepository, StateMasterRepository>();
    builder.Services.AddScoped<ICountryMasterRepository, CountryMasterRepository>();
    builder.Services.AddScoped<IStatusMasterRepository, StatusMasterRepository>();
    builder.Services.AddScoped<IPeopleStatusMasterRepository, PeopleStatusMasterRepository>();
    builder.Services.AddScoped<IProductStatusMasterRepository, ProductStatusMasterRepository>();
    builder.Services.AddScoped<IOrderStatusMasterRepository, OrderStatusMasterRepository>();
    builder.Services.AddScoped<IProductImagesRepository, ProductImagesRepository>();
    // Register Services for Dependency Injection
    builder.Services.AddScoped<IAuthService, AuthService>();
    builder.Services.AddScoped<ITokenService, TokenService>();
    builder.Services.AddScoped<IUserService, UserService>();
    builder.Services.AddScoped<ISellerService, SellerService>();
    builder.Services.AddScoped<IProductService, ProductService>();
    builder.Services.AddScoped<ICategoryService, CategoryService>();
    builder.Services.AddScoped<ICartService, CartService>();
    builder.Services.AddScoped<IOrderService, OrderService>();
    builder.Services.AddScoped<IAddressService, AddressService>();
    builder.Services.AddScoped<IStatusService, StatusService>();
    var app = builder.Build();
    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        // Enables the Swagger JSON endpoint
        app.UseSwagger();
        // Configures the Swagger UI HTML page
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "QuitQ E-commerce API v1");
        });
    }
    // Redirects HTTP requests to HTTPS
    app.UseHttpsRedirection();
    app.UseCors("DefaultCORS");
    // Adds authentication middleware to the pipeline. Must be before UseAuthorization.
    app.UseAuthentication();
    // Adds authorization middleware to the pipeline.
    app.UseAuthorization();
    // Maps controller action methods to incoming HTTP requests.
    app.MapControllers();
    // Runs the application.
    app.Run();
}
catch (Exception ex)
{
    LogManager.GetLogger(typeof(Program)).Error("Application terminated unexpectedly", ex);
}