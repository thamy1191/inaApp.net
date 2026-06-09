using inaApp.Common.Interface;
using inaApp.Services;
using inaApp.Repository;
using inaApp.Api.Extencions;


var builder = WebApplication.CreateBuilder(args);

//inyecciones 

builder.Services.AddAplicationServices(builder.Configuration);


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
