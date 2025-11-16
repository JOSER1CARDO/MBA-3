namespace Tech.Api.Authetications
{
    public interface IAppIdentityUser
    {
        Guid ObterUsuarioId();
        bool EstaAutenticado();
        bool Administrador();
        string ObterEmail();
    }
}
