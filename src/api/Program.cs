using Microsoft.EntityFrameworkCore;
using PetFinder.Data;
using PetFinder.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("PetFinderDb"));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "PetFinder API", 
        Version = "v1",
        Description = "API for PetFinder application - helping pets find their homes"
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "PetFinder API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated();
    
    if (!context.Users.Any())
    {
        context.Users.AddRange(
            new User
            {
                Name = "João Silva",
                Email = "joao@example.com",
                Password = "password123",
                Telephone = "+55 11 99999-9999",
                Type = UserType.Owner,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Name = "Maria Santos",
                Email = "maria@example.com",
                Password = "password123",
                Telephone = "+55 11 88888-8888",
                Type = UserType.Finder,
                CreatedAt = DateTime.UtcNow
            }
        );
        context.SaveChanges();
    }
}

app.Run();
