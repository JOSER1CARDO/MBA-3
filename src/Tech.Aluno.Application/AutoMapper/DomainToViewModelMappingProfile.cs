using AutoMapper;
using Tech.Aluno.Application.ViewModel;
using Tech.Aluno.Domain.Entities;
using Tech.Core.SharedDTO.Aluno;
using Tech.Core.SharedDTO.Conteudo;

namespace Tech.Aluno.Application.AutoMapper
{
    internal class DomainToViewModelMappingProfile:Profile
    {
        public DomainToViewModelMappingProfile()
        {
            CreateMap<Domain.Entities.Aluno, AlunoViewModel>();
            CreateMap<Domain.Entities.Aluno, AtualizarAlunoViewModel>();
            CreateMap<Domain.Entities.Aluno, AlunoDto>();

            CreateMap<Matricula, MatriculaViewModel>();
            CreateMap<Matricula, MatriculaDto>();


            CreateMap<Certificado, CertificadoDto>();

        }
    }
}
