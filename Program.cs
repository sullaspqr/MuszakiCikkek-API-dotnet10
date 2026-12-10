using Microsoft.Extensions.FileProviders;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddCors(c => { c.AddPolicy("AllowOrigin", options => options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()); });

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

var app = builder.Build();
app.MapOpenApi();

// Configure the HTTP request pipeline.
// Engedélyezd a statikus fájlok kiszolgálását, ha a wwwroot-on kívûl más mappát használsz:
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, "Images")),
    RequestPath = "/images"
});
app.UseSwagger();
    app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseCors(options => options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
app.UseAuthorization();
app.MapScalarApiReference(options =>
{
    options.WithTitle("Mûszaki cikkek API");
});
app.MapControllers();
// Health check Render számára
app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    application = "MuszakiCikkTipusok API"
}));

// Render PORT változó kezelése
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
app.Run($"http://0.0.0.0:{port}");
