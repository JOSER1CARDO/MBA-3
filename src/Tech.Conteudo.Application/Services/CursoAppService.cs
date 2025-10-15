using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Conteudo.Application.Interfaces;
using Tech.Conteudo.Application.ViewModel;
using Tech.Conteudo.Domain.Entities;
using Tech.Conteudo.Domain.Interface;
using Tech.Core.DomainObjects;
using Tech.Core.SharedDTO.Conteudo;

namespace Tech.Conteudo.Application.Services
{
    public class CursoAppService : ICursoAppService
    {
        private readonly ICursoRepository _cursoRepository;
        private readonly IMapper _mapper;

        public CursoAppService(ICursoRepository cursoRepository,
                                IMapper mapper)
        {
            _cursoRepository = cursoRepository;
            _mapper = mapper;
        }




        public async Task<Guid> CadastrarCursoAsync(CursoViewModel dto)
        {
            var curso =  _mapper.Map<Curso>(dto);
            await _cursoRepository.AdicionarAsync(curso);

            await _cursoRepository.UnitOfWork.Commit();
            return curso.Id;
        }

        public async Task AtualizarCursoAsync(Guid cursoId, AtualizaCursoViewModel dto)
        {
            var curso = _mapper.Map<Curso>(dto);
            await _cursoRepository.AtualizarAsync(curso);

            await _cursoRepository.UnitOfWork.Commit();
        }



        public async Task<CursoDto> DesativarCursoAsync(Guid cursoId)
        {
            var curso = await _cursoRepository.ObterPorIdAsync(cursoId) ?? throw new DomainException("Curso não encontrado");

            curso.Desativar();
            await _cursoRepository.AtualizarAsync(curso);
            await _cursoRepository.UnitOfWork.Commit();

            return _mapper.Map<CursoDto>(curso);
        }

        public async Task<CursoDto> AtivarCursoAsync(Guid cursoId)
        {
            var curso = await _cursoRepository.ObterPorIdAsync(cursoId)?? throw new DomainException("Curso não encontrado");

            curso.Ativar();
            await _cursoRepository.AtualizarAsync(curso);
            await _cursoRepository.UnitOfWork.Commit();

            return _mapper.Map<CursoDto>(curso);
        }


        public async Task<IEnumerable<CursoDto>> ObterAtivosAsync()
        {
            var cursos = await _cursoRepository.ObterAtivosAsync();
            return _mapper.Map<IEnumerable<CursoDto>>(cursos);
        }

        public async Task<CursoDto> ObterPorIdAsync(Guid cursoId)
        {
            var curso = await _cursoRepository.ObterPorIdAsync(cursoId)
                         ?? throw new DomainException("Curso não encontrado");

            return _mapper.Map<CursoDto>(curso);
        }

        public async Task<IEnumerable<CursoDto>> ObterTodosAsync()
        {
            var cursos = await _cursoRepository.ObterTodosAsync();
            return _mapper.Map<IEnumerable<CursoDto>>(cursos);
        }
    }
}
