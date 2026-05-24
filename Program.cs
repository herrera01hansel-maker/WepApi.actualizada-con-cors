using Microsoft.Extensions.DependencyInjection;
using Webapi.Business.Interfaces;
using Webapi.Business.Services;
using WebApi.Business.Interfaces;
using WebApi.Business.Services;
using WebApi.DataAccess.Interfaces;
using WebApi.DataAccess.Repositories;
using WebAPI.DataAccess.Interfaces;
using WebAPI.DataAccess.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuración de servicios de la API
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Inyección de Dependencias (Sin paréntesis y con mayúsculas correctas)
builder.Services.AddScoped<ICategoryService, CategoryService>();

builder.Services.AddScoped<ICategoryRepository>(sp =>
    new CategoryRepository(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IWarehousesRepository, WarehouseRepository>();
// --- REGISTROS DE Supplier ---
builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();
builder.Services.AddScoped<ISupplierService, SupplierService>();

// Registros de Product Variant
builder.Services.AddScoped<IProductVariantRepository, ProductVariantRepository>();
builder.Services.AddScoped<IProductVariantService, ProductVariantService>();

// // Registros de Color
builder.Services.AddScoped<IColorRepository>(sp =>
    new ColorRepository(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IColorService, ColorService>();

// Registros de Size
builder.Services.AddScoped<ISizeRepository>(sp =>
    new SizeRepository(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ISizeService, SizeService>();

builder.Services.AddScoped<ISeasonRepository>(sp =>
    new SeasonRepository(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<ISeasonService, SeasonService>();

builder.Services.AddScoped<IGenderRepository>(sp =>
    new GenderRepository(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IGenderService, GenderService>();
builder.Services.AddScoped<IProductRepository>(sp =>
    new ProductRepository(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddScoped<ISaleRepository>(sp =>
    new SaleRepository(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<ISaleService, SaleService>();
var app = builder.Build();
// 3. Configuración del "Encendido" (Middleware)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("ModaUrbanaCors"); 
app.UseAuthorization();
app.MapControllers();
app.Run();