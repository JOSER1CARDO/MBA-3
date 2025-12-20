using AutoMapper;
using Tech.Aluno.Application.ViewModel;
using Tech.Aluno.Domain.Entities;
using Tech.Core.SharedDTO.Aluno;

namespace Tech.Aluno.Application.AutoMapper
{
    public class ViewModelToDomainMappingProfile : Profile
    {
        public ViewModelToDomainMappingProfile()
        {
            CreateMap<AlunoViewModel, Domain.Entities.Aluno>();
            CreateMap<AtualizarAlunoViewModel, Domain.Entities.Aluno>();
            CreateMap<AlunoDto, Domain.Entities.Aluno>();


            CreateMap<MatriculaViewModel, Matricula>();
            CreateMap<MatriculaDto, Matricula>();


            CreateMap<CertificadoDto, Certificado>();


        }
    }
}
