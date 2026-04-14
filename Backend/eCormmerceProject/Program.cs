using Application.Cloudinary;
using Application.Email;
using Application.IService;
using Application.OTP;
using Application.Redis;
using Application.Service;
using Application.Token;
using Domain.Converter;
using Domain.Models;
using Domain.RequestDTO;
using Domain.ResponseDTO;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#region Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<EcommerceCosmeticsContext>(options =>
 options.UseNpgsql(connectionString));
#endregion

#region Cloudinary
builder.Services.Configure<CloudinarySettings>(builder.Configuration.GetSection("CloudinarySettings"));
#endregion

#region CORS
builder.Services.AddCors(options =>
{
 options.AddDefaultPolicy(policy =>
 {
 policy.WithOrigins(
 "http://localhost:3000", 
 "http://localhost:3001",
 "http://localhost:5047",
 "http://localhost:5000", 
 "http://localhost:5001", 
 "http://localhost:8000", 
 "http://localhost:8080", 

 "http://3.27.196.97:4000",
 "http://3.27.196.97:443",
 "http://soaprise.mnhduc.site"
 ) // Tạm thời cho phép tất cả
 .AllowAnyHeader()
 .AllowAnyMethod()
 .AllowCredentials();
 });
});
#endregion

#region Services
builder.Services.AddScoped<EcommerceCosmeticsContext>();
builder.Services.AddScoped<CloudinaryDotNet.Cloudinary>();
builder.Services.AddScoped(typeof(IConverter<,>), typeof(Domain.Converter.Converter<,>));
builder.Services.AddScoped(typeof(Infrastructure.Repository.IRepository<>), typeof(Infrastructure.Repository.Repository<>));
builder.Services.AddScoped<IAddressService, AddressService>();
builder.Services.AddScoped<IUserAddressService, UserAddressService>();
builder.Services.AddScoped<IBrandService, BrandService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IOtpService, OtpService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IConverter<User, UserResponseDTO>, UserConverter>();
builder.Services.AddScoped<IConverter<UserAddress, UserAddressDTO>, UserAddressConverter>();
builder.Services.AddScoped<IConverter<Product, ProductResponseDto>, ProductResponseConverter>();
builder.Services.AddScoped<IProductVariantService, ProductVariantService>();
builder.Services.AddScoped<IConverter<ProductVariant, ProductVariantResponseDto>, ProductVariantResponseConverter>();
builder.Services.AddScoped<IShoppingCartService, ShoppingCartService>();
builder.Services.AddScoped<ICouponService, CouponService>();
#endregion

#region Authentication
builder.Services.AddAuthentication(options =>
{
 options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
 options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
 options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
 options.SaveToken = true;
 options.RequireHttpsMetadata = false;
 options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
 {
 ValidateIssuer = true,
 ValidateAudience = true,
 ValidateLifetime = true,
 ValidateIssuerSigningKey = true,
 ClockSkew = TimeSpan.Zero,
 ValidAudience = builder.Configuration["JWT:ValidAudience"],
 ValidIssuer = builder.Configuration["JWT:ValidIssuer"],
 IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Secret"] ?? "")),
 NameClaimType = ClaimTypes.NameIdentifier,
 RoleClaimType = ClaimTypes.Role
 };
 options.Events = new JwtBearerEvents
 {
 OnMessageReceived = context =>
 {
 if (context.Request.Cookies.ContainsKey("accessToken"))
 {
 context.Token = context.Request.Cookies["accessToken"];
 }
 return Task.CompletedTask;
 }
 };
});
#endregion

#region Redis
// Always register IConnectionMultiplexer first
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
 var configuration = builder.Configuration.GetSection("Redis")["ConnectionString"];
 if (string.IsNullOrEmpty(configuration))
 {
 throw new InvalidOperationException("Redis connection string is not configured.");
 }
 return ConnectionMultiplexer.Connect(configuration);
});

// Then register RedisService
builder.Services.AddScoped<IRedisService, RedisService>();
#endregion

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
 app.UseSwagger();
 app.UseSwaggerUI();
}

app.UseCors();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();