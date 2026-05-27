using Microsoft.EntityFrameworkCore;
using ProductMgtCrud.Data;
using ProductMgtCrud.Service;
using ProductMgtCrud.Service.Interface;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Serve Swagger UI at application root and use a relative endpoint so it works under IIS virtual paths
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("./swagger/v1/swagger.json", "API v1");
    c.RoutePrefix = string.Empty; // serve UI at root: https://host:port/
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();