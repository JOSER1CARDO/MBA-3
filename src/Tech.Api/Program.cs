using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using ProtoBuf.Meta;
using Tech.Aluno.Application.Commands.CadastroAluno;
using Tech.Aluno.Application.Commands.ConcluirCurso;
using Tech.Aluno.Application.Commands.Matricular;
using Tech.Aluno.Application.Commands.RegistrarAulaAssistida;
using Tech.Aluno.Application.Interfaces;
using Tech.Aluno.Application.Queries;
using Tech.Aluno.Application.Services;
using Tech.Aluno.Data.Repositories;
using Tech.Aluno.Domain.Interface;
using Tech.Api.Authetications;
using Tech.Api.Configuration;
using Tech.Auth.Application.Interfaces;
using Tech.Auth.Application.Services;
using Tech.Auth.Data.Repositories;
using Tech.Auth.Domain.Interface;
using Tech.Conteudo.Application.AutoMapper;
using Tech.Conteudo.Application.Interfaces;
using Tech.Conteudo.Application.Services;
using Tech.Conteudo.Data.Repositories;
using Tech.Conteudo.Domain.Interface;
using Tech.Core.Communication.Mediator;
using Tech.Core.Communication.Mediator.AlunoCommands;
using Tech.Core.Data.EventSourcing;
using Tech.Core.Messages.CommonMessages.Notifications;
using Tech.EventSourcing;
using Tech.Faturamento.Data.Repositories;
using Tech.Faturamento.Domain.Interface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder
    .AddApiConfig()
    .AddCorsConfig()
    .AddSwaggerConfig()
    .AddDbContextConfig()
    .AddIdentityConfig();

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

//Auth
builder.Services.AddScoped<IAuthUserRepository, AuthUserRepository>();
builder.Services.AddScoped<IAuthUserAppService, AuthUserAppService>();
builder.Services.AddScoped<IAppIdentityUser, AppIdentityUser>();

//Aluno
builder.Services.AddScoped<IAlunoRepository, AlunoRepository>();
builder.Services.AddScoped<IAlunoAppService, AlunoAppService>();
builder.Services.AddScoped<IRequestHandler<CadastroAlunoCommand, bool>, CadastroAlunoCommandHandler>();
builder.Services.AddScoped<IRequestHandler<RegistrarAulaAssistidaCommand, bool>, RegistrarAulaAssistidaCommandHandler>();
builder.Services.AddScoped<IRequestHandler<ConcluirCursoCommand, bool>, ConcluirCursoCommandHandler>();

//Matricula
builder.Services.AddScoped<IMatriculaRepository, MatriculaRepository>();
builder.Services.AddScoped<IMatriculaAppService, MatriculaAppService>();
builder.Services.AddScoped<IAlunoQuery, AlunoQueryService>();
builder.Services.AddScoped<IRequestHandler<MatricularAlunoCommand, bool>, MatricularAlunoCommandHandler>();


//FATURAMENTO
builder.Services.AddScoped<IDadosPagamentoRepository, PagamentoRepository>();



//Auto Mapper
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

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
