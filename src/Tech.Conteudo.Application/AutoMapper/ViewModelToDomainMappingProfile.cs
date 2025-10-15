using AutoMapper;
using Tech.Conteudo.Application.ViewModel;
using Tech.Conteudo.Domain.Entities;

namespace Tech.Conteudo.Application.AutoMapper
{
    public class ViewModelToDomainMappingProfile : Profile
    {
        public ViewModelToDomainMappingProfile()
        {
            CreateMap<CursoViewModel, Curso>();
            CreateMap<AtualizaCursoViewModel, CursoViewModel>();
            CreateMap<AtualizaCursoViewModel, Curso>();

            CreateMap<AulaViewModel, Aula>();
            CreateMap<AtualizaAulaViewModel, AulaViewModel>();
            CreateMap<AtualizaAulaViewModel, Aula>();
        }
    }
}
