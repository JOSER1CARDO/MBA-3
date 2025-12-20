using AutoMapper;
using Tech.Conteudo.Application.ViewModel;
using Tech.Conteudo.Domain.Entities;

namespace Tech.Conteudo.Application.AutoMapper
{
    public class ViewModelToDomainMappingProfile : Profile
    {
        public ViewModelToDomainMappingProfile()
        {
            CreateMap<CursoViewModel, Curso>()
    .ForMember(dest => dest.DataCriacao, opt => opt.Ignore())
    .ForMember(dest => dest.Aulas, opt => opt.Ignore())
    .ForMember(dest => dest.Id, opt => opt.Ignore())
    .ForMember(dest => dest.Notificacoes, opt => opt.Ignore());

            CreateMap<AtualizaCursoViewModel, CursoViewModel>();

            CreateMap<AtualizaCursoViewModel, Curso>()
                .ForMember(dest => dest.DataCriacao, opt => opt.Ignore())
                .ForMember(dest => dest.Aulas, opt => opt.Ignore())
                .ForMember(dest => dest.Notificacoes, opt => opt.Ignore());

            // Aula
            CreateMap<AulaViewModel, Aula>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Curso, opt => opt.Ignore())
                .ForMember(dest => dest.Notificacoes, opt => opt.Ignore());

            CreateMap<AtualizaAulaViewModel, AulaViewModel>();

            CreateMap<AtualizaAulaViewModel, Aula>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Curso, opt => opt.Ignore())
                .ForMember(dest => dest.Notificacoes, opt => opt.Ignore());
        }
    }
}
