using AdvancedDevSample.Api.Middlewares;
using AdvancedDevSample.Application.Decorators;
using AdvancedDevSample.Application.Interface;
using AdvancedDevSample.Application.Services;
using AdvancedDevSample.Domain.Interfaces.Products;
using AdvancedDevSample.Infrastructure.Repositories;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//builder.Services.AddSwaggerGen(options =>
//{
//    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
//    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

//    options.IncludeXmlComments(xmlPath);
//});

//builder.Services.AddSwaggerGen(options =>
//{
//    var basePath = AppContext.BaseDirectory;
//    options.IncludeXmlComments(Path.Combine(basePath, "AdvancedDevSample.Api.xml"));
//    options.IncludeXmlComments(Path.Combine(basePath, "AdvancedDevSample.Application.xml"));
//});

builder.Services.AddSwaggerGen(options =>
{
    var basePath = AppContext.BaseDirectory;

    foreach (var xmlFile in Directory.GetFiles(basePath, "*.xml"))
    {
        options.IncludeXmlComments(xmlFile);
    }
});

// ===== Dépendances Application =====
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<ProductServiceAsync>();
builder.Services.AddScoped<IProductServiceAsync>(sp =>
{
    var inner = sp.GetRequiredService<ProductServiceAsync>();
    var logger = sp.GetRequiredService<ILogger<LoggingProductServiceDecorator>>();

    return new LoggingProductServiceDecorator(inner, logger);
});

// ===== Dépendances Infrastructure =====
builder.Services.AddScoped<IProductRepository, EfProductRepository>();
builder.Services.AddScoped<IProductRepositoryAsync, EfAsyncProductRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.MapControllers();

app.Run();
