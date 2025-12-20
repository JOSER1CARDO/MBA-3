using MediatR;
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
using Tech.Auth.Application.Interfaces;
using Tech.Auth.Application.Services;
using Tech.Auth.Data.Repositories;
using Tech.Auth.Domain.Interface;
using Tech.Conteudo.Application.Interfaces;
using Tech.Conteudo.Application.Services;
using Tech.Conteudo.Data.Repositories;
using Tech.Conteudo.Domain.Interface;
using Tech.Core.Communication.Mediator;
using Tech.Core.Communication.Mediator.AlunoCommands;
using Tech.Core.Data.EventSourcing;
using Tech.Core.Messages.CommonMessages.Notifications;
using Tech.EventSourcing;
using Tech.Faturamento.Application.Commands.RegistrarPagamento;
using Tech.Faturamento.Data.Repositories;
using Tech.Faturamento.Domain.Interface;

namespace Tech.Api.Configuration
{
    public static class DependencyInjectionConfig
    {
        public static IServiceCollection ResolveDependencies(this IServiceCollection services)
        {
            // Core & Mediator
            services.AddScoped<IMediatorHandler, MediatorHandler>();
            services.AddScoped<INotificationHandler<DomainNotification>, DomainNotificationHandler>();

            // Event Sourcing
            services.AddScoped<IEventStoreService, EventStoreService>();
            services.AddScoped<IEventSourcingRepository, EventSourcingRepository>();

            // Conteúdo (Curso/Aula)
            services.AddScoped<ICursoRepository, CursoRepository>();
            services.AddScoped<ICursoAppService, CursoAppService>();
            services.AddScoped<IAulaRepository, AulaRepository>();
            services.AddScoped<IAulaAppService, AulaAppService>();

            // Auth
            services.AddScoped<IAuthUserRepository, AuthUserRepository>();
            services.AddScoped<IAuthUserAppService, AuthUserAppService>();
            services.AddScoped<IAppIdentityUser, AppIdentityUser>();

            // Aluno
            services.AddScoped<IAlunoRepository, AlunoRepository>();
            services.AddScoped<IAlunoAppService, AlunoAppService>();

            // Aluno - Commands Handlers
            services.AddScoped<IRequestHandler<CadastroAlunoCommand, bool>, CadastroAlunoCommandHandler>();
            services.AddScoped<IRequestHandler<RegistrarAulaAssistidaCommand, bool>, RegistrarAulaAssistidaCommandHandler>();
            services.AddScoped<IRequestHandler<ConcluirCursoCommand, bool>, ConcluirCursoCommandHandler>();

            // Matricula
            services.AddScoped<IMatriculaRepository, MatriculaRepository>();
            services.AddScoped<IMatriculaAppService, MatriculaAppService>();
            services.AddScoped<IAlunoQuery, AlunoQueryService>();
            services.AddScoped<IRequestHandler<MatricularAlunoCommand, bool>, MatricularAlunoCommandHandler>();

            // Faturamento
            services.AddScoped<IDadosPagamentoRepository, PagamentoRepository>();
            services.AddScoped<IRequestHandler<RegistrarPagamentoCommand, bool>, RegistrarPagamentoCommandHandler>();

            return services;
        }
    }
}
