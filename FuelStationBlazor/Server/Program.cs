using FuelStationBlazor.Server.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;
using System;
using System.IO;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Регистрация сервисов
builder.Services.AddDbContext<FuelsContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("FuelSqlite")));

builder.Services.AddControllers();

// Razor Pages нужны странице /Error, на которую перенаправляет UseExceptionHandler.
// Без них /Error не существует, и при ошибке клиент получал 405 вместо 500.
builder.Services.AddRazorPages();

// Клиент может размещаться на другом адресе (dev-сервер, GitHub Pages), поэтому разрешаем CORS.
// Регистрация должна быть именно здесь: внутри лямбды AddSwaggerGen она выполнялась бы
// уже после построения контейнера сервисов и не действовала бы.
builder.Services.AddCors(policy =>
{
    policy.AddPolicy("CorsPolicy", opt => opt
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "FuelStation API",
        Description = "Данные об операциях на топливной базе",
        //TermsOfService = new Uri("https://go.microsoft.com/fwlink/?LinkID=206977"),
        Contact = new OpenApiContact
        {
            Name = "Asenchik Oleg",
            Email = string.Empty,
            Url = new Uri("https://github.com/Olgasn/FuelStationWebApi")
        }
    });

    // Подключаем XML-комментарии контроллеров к описанию Swagger
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

// Конвейер обработки запросов
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "FuelStation API V1");
});

if (app.Environment.IsDevelopment())
{
    // страница с подробностями об ошибке в Development включается автоматически
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error");
}

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

// UseRouting вызывается явно, чтобы CORS работал после маршрутизации (иначе порядок middleware изменится)
app.UseRouting();
app.UseCors("CorsPolicy");

app.MapRazorPages();
app.MapControllers().RequireCors("CorsPolicy");
app.MapFallbackToFile("index.html");

app.Run();
