using Microsoft.EntityFrameworkCore;
using UsersAPI.Domain.DTOs;
using UsersAPI.Domain.Entities;
using UsersAPI.Domain.Interfaces.Repositories;
using UsersAPI.Infrastructure.Data;

namespace UsersAPI.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly UsersDbContext _db;
        private readonly InfoToken _infoToken;

        public UsuarioRepository(UsersDbContext db, InfoToken infoToken)
        {
            _db = db;
            _infoToken = infoToken;
        }

        public async Task<Usuario> GetByEmailAndPassword(string email, string senha)
        {
            return await _db.Usuarios
                .Where(w => EF.Functions.Like(w.Email, email) && w.SenhaHash == senha)
                .FirstOrDefaultAsync();
        }

        public async Task<Usuario> GetMe()
        {
            return await _db.Usuarios
                .Where(u => u.Id == _infoToken.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<Usuario> GetById(int id)
        {
            return await _db.Usuarios
                .Where(u => u.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> DeleteById(int id)
        {
            var changes = await _db.Usuarios.Where(w => w.Id == id).ExecuteDeleteAsync();
            return changes > 0;
        }

        public async Task<List<Usuario>> GetAll()
        {
            return await (from users in _db.Usuarios select users).ToListAsync();
        }

        public async Task<bool> Create(Usuario usuarioObj)
        {
            _db.Usuarios.Add(usuarioObj);
            var changes = await _db.SaveChangesAsync();
            return changes > 0;
        }

        public async Task<bool> Update(Usuario usuarioObj)
        {
            _db.Usuarios.Update(usuarioObj);
            var changes = await _db.SaveChangesAsync();
            return changes > 0;
        }

        public async Task<bool> EmailExists(string email, int excludeId = 0)
        {
            return await _db.Usuarios.AnyAsync(x => x.Email == email && x.Id != excludeId);
        }
    }
}
