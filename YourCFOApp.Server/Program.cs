using Microsoft.EntityFrameworkCore;
using YourCFOApp.Server.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
});

// Add Entity Framework - Use in-memory database for now
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("YourCFOAppDb"));

// Future PostgreSQL configuration
// var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL");
// if (!string.IsNullOrEmpty(connectionString))
// {
//     builder.Services.AddDbContext<AppDbContext>(options =>
//         options.UseNpgsql(connectionString));
// }

// Add authentication services
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/api/auth/login";
        options.LogoutPath = "/api/auth/logout";
    });

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}

app.Run("http://0.0.0.0:5000");
