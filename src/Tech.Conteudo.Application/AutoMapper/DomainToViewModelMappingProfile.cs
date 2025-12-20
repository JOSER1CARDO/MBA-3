using AutoMapper;
using Tech.Conteudo.Application.ViewModel;
using Tech.Conteudo.Domain.Entities;
using Tech.Core.SharedDTO.Conteudo;

namespace Tech.Conteudo.Application.AutoMapper
{
    public class DomainToViewModelMappingProfile: Profile
    {
        public DomainToViewModelMappingProfile()
        {
            CreateMap<Curso, CursoViewModel>();
            CreateMap<Curso, AtualizaCursoViewModel>();

            CreateMap<Curso, CursoDto>()
                .ForMember(dest => dest.CargaHoraria,
                           opt => opt.MapFrom(src => src.Aulas != null ? src.Aulas.Sum(a => (int)a.TempoDeAula) : 0))
                .ForMember(dest => dest.QuantidadeAulas,
                           opt => opt.MapFrom(src => src.Aulas != null ? src.Aulas.Count : 0))
                .ReverseMap()
                .ForMember(dest => dest.Aulas, opt => opt.Ignore()); 

            CreateMap<Aula, AulaViewModel>();
            CreateMap<Aula, AtualizaAulaViewModel>();
            CreateMap<Aula, AulaDto>().ReverseMap();
        }
    }
}
