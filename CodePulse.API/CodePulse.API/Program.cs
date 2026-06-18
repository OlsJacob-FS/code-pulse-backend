using CodePulse.API.Data;
using CodePulse.API.Respositories.Implementation;
using CodePulse.API.Respositories.Interface;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container. 

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("CodePulseConectionString"));
});

builder.Services.AddScoped<ICategoryRespository, CategoryRepository>();

var app = builder.Build();

// 3. Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    // Generate the openapi.json file
    app.UseSwagger();

    // Serve the interactive web UI dashboard
    app.UseSwaggerUI(options =>
    {
        // Re-routes Swagger directly to the app root URL (optional)
        // options.RoutePrefix = string.Empty; 
    });
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors(options =>
{
    options.AllowAnyHeader();
    options.AllowAnyMethod();
    options.AllowAnyOrigin();
});

app.UseAuthorization();

app.MapControllers();

app.Run();
