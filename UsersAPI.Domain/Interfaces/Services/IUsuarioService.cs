using UsersAPI.Domain.Entities;

namespace UsersAPI.Domain.Interfaces.Services
{
    public interface IUsuarioService
    {
        Task<string> AuthAsync(string email, string senha);
        Task<Usuario> GetByIdAsync(int id);
        Task<Usuario> GetMeAsync();
        Task<List<Usuario>> GetAllAsync();
        Task<bool> CreateAsync(Usuario usuarioObj);
        Task<bool> UpdateAsync(Usuario usuarioObj);
        Task<bool> DeleteByIdAsync(int id);
    }
}
