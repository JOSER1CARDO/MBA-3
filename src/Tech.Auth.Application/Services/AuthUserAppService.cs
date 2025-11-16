using AutoMapper;
using Tech.Auth.Application.Interfaces;
using Tech.Auth.Domain.Entities;
using Tech.Auth.Domain.Interface;

namespace Tech.Auth.Application.Services
{
    public class AuthUserAppService : IAuthUserAppService
    {
        private readonly IAuthUserRepository _authUserRepository;
        private readonly IMapper _mapper;

        public AuthUserAppService(IAuthUserRepository authUserRepository,
                                IMapper mapper)
        {
            _authUserRepository = authUserRepository;
            _mapper = mapper;
        }

        public async Task AdicionarAsync(AuthUser aluno)
        {
            await _authUserRepository.AdicionarAsync(aluno);
        }



    }
}
