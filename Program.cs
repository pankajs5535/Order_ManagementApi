using Microsoft.EntityFrameworkCore;
using Order_ManagementApi.Data;
using Order_ManagementApi.Middleware;
using Order_ManagementApi.Repositories;
using Order_ManagementApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi


// CORS CONFIGURATION
builder.Services.AddCors(options =>
{
    //  for Port:3000)
    options.AddPolicy("DevPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:3000") // No trailing slash!
              .AllowAnyHeader()
              .AllowAnyMethod();
    });

    // Policy for production
    options.AddPolicy("NoLocalhost", policy =>
    {
        policy.WithOrigins("https://your-production-domain.com")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});


// DATABASE CONNECTION
builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);


// Repositories & Services
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService,ProductService>();


builder.Services.AddOpenApi();

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Global Exception Middleware
app.UseMiddleware<ExceptionMiddleware>();


app.UseHttpsRedirection();

app.UseRouting();

if (app.Environment.IsDevelopment())
{
    app.UseCors("DevPolicy");
}
else
{
    app.UseCors("NoLocalhost");
}


app.UseAuthorization();

//app.UseMiddleware<ExceptionMiddleware>();


app.MapControllers();

app.Run();
