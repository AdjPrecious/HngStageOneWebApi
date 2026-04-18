var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var app = builder.Build();

// Configure the HTTP request pipeline.

app.MapGet("/", () => Results.Ok(new { message = "API is running" }));

app.MapGet("/health", () => Results.Ok(new { message = "healthy" }));

app.MapGet("/me", () => Results.Ok(new
{
    name = "Adjerese Precious",
    email = "adjereseprecious9@gmail.com",
    github = "https://github.com/adjprecious"
}));


app.Run();

