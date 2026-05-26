namespace UsersAPI.Domain.Interfaces.Services
{
    public interface ITokenService
    {
        string GerarToken(int id, string nome, string email, ETipoUsuario nivel, DateTime cadastradoEm);
    }
}
