using ShadowDark.Core;
using ShadowDark.Core.Domain.Models;
using ShadowDark.Core.Domain.Models.Creatures;
using ShadowDark.Core.Domain.Models.Items;
using ShadowDark.Core.Domain.Models.Spells;
using ShadowDark.Persistence;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT") ?? "80";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        var enumConverter = new JsonStringEnumConverter();
        options.JsonSerializerOptions.Converters.Add(enumConverter);
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

builder.Services
    .AddOptions<MongoDbOptions>()
    .BindConfiguration("MongoDb");

builder.Services.AddScoped<IDataProvider<Item>, MongoDbDataProvider<Item>>(); 
builder.Services.AddScoped<IDataProvider<Language>, MongoDbDataProvider<Language>>(); 
builder.Services.AddScoped<IDataProvider<Ancestry>, MongoDbDataProvider<Ancestry>>(); 
builder.Services.AddScoped<IDataProvider<WeaponProperty>, MongoDbDataProvider<WeaponProperty>>(); 
builder.Services.AddScoped<IDataProvider<Weapon>, MongoDbDataProvider<Weapon>>(); 
builder.Services.AddScoped<IDataProvider<Armor>, MongoDbDataProvider<Armor>>(); 
builder.Services.AddScoped<IDataProvider<Class>, MongoDbDataProvider<Class>>();
builder.Services.AddScoped<IDataProvider<Mount>, MongoDbDataProvider<Mount>>();
builder.Services.AddScoped<IDataProvider<Monster>, MongoDbDataProvider<Monster>>();
builder.Services.AddScoped<IDataProvider<Title>, MongoDbDataProvider<Title>>();
builder.Services.AddScoped<IDataProvider<Spell>, MongoDbDataProvider<Spell>>();

var app = builder.Build();

app.UseCors("AllowAll");

app.UseSwagger();
app.UseSwaggerUI();
app.MapHealthChecks("/health");
app.MapControllers();


app.Run();
