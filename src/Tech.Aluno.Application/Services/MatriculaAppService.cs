using AutoMapper;
using Tech.Aluno.Application.Interfaces;
using Tech.Aluno.Application.ViewModel;
using Tech.Aluno.Data.Repositories;
using Tech.Aluno.Domain.Entities;
using Tech.Aluno.Domain.Interface;
using Tech.Core.DomainObjects;
using Tech.Core.SharedDTO.Aluno;

namespace Tech.Aluno.Application.Services
{
    public class MatriculaAppService : IMatriculaAppService
    {
        private readonly IMatriculaRepository _matriculaRepository;
        private readonly IMapper _mapper;

        public MatriculaAppService(IMatriculaRepository matriculaRepository,
                            IMapper mapper)
        {
            _mapper = mapper;
            _matriculaRepository = matriculaRepository;
        }

        public async Task<Guid> CadastrarMatriculaAsync(MatriculaViewModel dto)
        {


            var matricula = _mapper.Map<Matricula>(dto);
            matricula.CriarData();
            matricula.statusPendentePagamento();
            await _matriculaRepository.AdicionarAsync(matricula);

            await _matriculaRepository.UnitOfWork.Commit();
            return matricula.Id;
        }

        public async Task<MatriculaDto> ObterPorIdAsync(Guid matriculaId)
        {
            var matricula = await _matriculaRepository.ObterPorIdAsync(matriculaId)
                         ?? throw new DomainException("matricula não encontrado");

            return _mapper.Map<MatriculaDto>(matricula);
        }


    }
}
