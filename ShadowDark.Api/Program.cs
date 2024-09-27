using ShadowDark.Core;
using ShadowDark.Core.Domain.Models;
using ShadowDark.Core.Domain.Models.Items;
using ShadowDark.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services
    .AddOptions<MongoDbOptions>()
    .BindConfiguration("MongoDb");

builder.Services.AddScoped<IDataProvider<Item>, MongoDbDataProvider<Item>>(); 
builder.Services.AddScoped<IDataProvider<Language>, MongoDbDataProvider<Language>>(); 
builder.Services.AddScoped<IDataProvider<Ancestry>, MongoDbDataProvider<Ancestry>>(); 

var app = builder.Build();

app.UseCors("AllowAll");

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();


app.Run();
