using Microsoft.AspNetCore.Identity;
using Tech.Core.DomainObjects;

namespace Tech.Auth.Domain.Entities
{
    public class AuthUser :  IAggregateRoot
    {
        public Guid Id { get; set; }

        public string Email { get; set; } = null!;
        public string Nome { get; set; } = null!;
        public bool Ativo { get; set; } = true;
        public bool Adm { get; set; } = true;

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    }
}
