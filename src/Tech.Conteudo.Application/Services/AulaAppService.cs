using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Conteudo.Application.Interfaces;
using Tech.Conteudo.Application.ViewModel;
using Tech.Conteudo.Data.Repositories;
using Tech.Conteudo.Domain.Entities;
using Tech.Conteudo.Domain.Interface;
using Tech.Core.DomainObjects;
using Tech.Core.SharedDTO.Conteudo;

namespace Tech.Conteudo.Application.Services
{
    public class AulaAppService : IAulaAppService
    {
        private readonly IAulaRepository _aulaRepository;
        private readonly IMapper _mapper;

        public AulaAppService(IAulaRepository aulaRepository,
                                IMapper mapper)
        {
            _aulaRepository = aulaRepository;
            _mapper = mapper;
        }


        public async Task<Guid> CadastrarAulaAsync(AulaViewModel dto)
        {
            var curso = _mapper.Map<Aula>(dto);
            await _aulaRepository.AdicionarAsync(curso);

            await _aulaRepository.UnitOfWork.Commit();
            return curso.Id;
        }

        public async Task AtualizarAulaAsync(Guid cursoId, AtualizaAulaViewModel dto)
        {
            var curso = _mapper.Map<Aula>(dto);
            await _aulaRepository.AtualizarAsync(curso);

            await _aulaRepository.UnitOfWork.Commit();
        }

        public async Task<AulaDto> ObterPorIdAsync(Guid aulaId)
        {
            var aula = await _aulaRepository.ObterPorIdAsync(aulaId)
                         ?? throw new DomainException("Aula não encontrado");

            return _mapper.Map<AulaDto>(aula);
        }

        public async Task<IEnumerable<AulaDto>> ObterTodosAsync()
        {
            var aula = await _aulaRepository.ObterTodosAsync();
            return _mapper.Map<IEnumerable<AulaDto>>(aula);
        }



    }
}
