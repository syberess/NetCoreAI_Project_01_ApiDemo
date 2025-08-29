using NetCoreAI_Project_01_ApiDemo.Services;   // MongoDbService ve MongoSettings için
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// 1) MongoDB ayarlarýný oku (appsettings.json -> "MongoSettings")
builder.Services.Configure<MongoSettings>(
    builder.Configuration.GetSection("MongoSettings"));

// 2) Mongo servislerini ekle (DbContext yerine bunu kullanacaðýz)
builder.Services.AddSingleton<MongoDbService>();

// 3) MVC & Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 4) Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
