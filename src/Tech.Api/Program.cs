using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using ProtoBuf.Meta;
using Tech.Api.Configuration;
using Tech.Conteudo.Application.AutoMapper;
using Tech.Conteudo.Application.Interfaces;
using Tech.Conteudo.Application.Services;
using Tech.Conteudo.Data.Repositories;
using Tech.Conteudo.Domain.Interface;
using Tech.Core.Communication.Mediator;
using Tech.Core.Data.EventSourcing;
using Tech.Core.Messages.CommonMessages.Notifications;
using Tech.EventSourcing;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder
    .AddApiConfig()
    .AddCorsConfig()
    .AddSwaggerConfig()
    .AddDbContextConfig();

builder.Services.AddScoped<IMediatorHandler, MediatorHandler>();
builder.Services.AddScoped<INotificationHandler<DomainNotification>, DomainNotificationHandler>();

builder.Services.AddScoped<IEventStoreService, EventStoreService>();
builder.Services.AddScoped<IEventSourcingRepository, EventSourcingRepository>();

//curso
builder.Services.AddScoped<ICursoRepository, CursoRepository>();
builder.Services.AddScoped<ICursoAppService, CursoAppService>();

//aula
builder.Services.AddScoped<IAulaRepository, AulaRepository>();
builder.Services.AddScoped<IAulaAppService, AulaAppService>();


builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());




builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
});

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
