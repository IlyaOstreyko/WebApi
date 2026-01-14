using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using WebApp2.Contexts;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin() // Разрешает запросы с любых источников
               .AllowAnyMethod() // Разрешает любые HTTP-методы (GET, POST и т.д.)
               .AllowAnyHeader(); // Разрешает любые заголовки
    });
});
//builder.WebHost.UseUrls("http://0.0.0.0:5000");
builder.Services.AddResponseCompression(options =>
{
    options.Providers.Add<GzipCompressionProvider>();
    options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(new[] { "application/json" });
    options.EnableForHttps = true;
});

//builder.Services.AddDbContext<ApplicationContext>(options => options.UseNpgsql("Host=192.168.7.37;Port=5432;Database=jlob;Username=postgres;Password=1111", o => o.UseNetTopologySuite()));
var app = builder.Build();
app.UseCors("AllowAll");
app.UseResponseCompression();
//app.UseRouting();
app.UseAuthorization();
//app.UseEndpoints(endpoints =>
//{
//    endpoints.MapControllers(); // подключаем маршрутизацию на контроллеры
//});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.MapControllers();

app.Run();
