using ZWine.Api.Extensions.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.UseServices(builder.Configuration);

var app = builder.Build();

app.UseApplication();

app.Run();
