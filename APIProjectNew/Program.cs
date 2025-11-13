using APIProjectNew_Core.Interface.IRepositories;
using APIProjectNew_Core.Interface.IServices;
using APIProjectNew_Core.Repositories;
using APIProjectNew_Core.Services;
using APIProjectNew_Model.Model;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<SaveUpdateRequestLog>();
builder.Services.AddHttpContextAccessor();
// Repositories
builder.Services.AddScoped<IUserLoginRepository, UserLoginRepository>();
builder.Services.AddScoped<IMasterProductRepository,MasterProductRepository>();


// Services
builder.Services.AddScoped<IUserLoginService, UserLoginService>();
builder.Services.AddScoped<IMasterProductService, MasterProductService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
