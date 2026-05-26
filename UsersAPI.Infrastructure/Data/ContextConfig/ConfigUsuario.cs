using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UsersAPI.Domain;
using UsersAPI.Domain.Entities;

namespace UsersAPI.Infrastructure.Data.ContextConfig
{
    public class ConfigUsuario : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.HasData(new[]
            {
                new Usuario {
                    Id = 1,
                    Nome = "Admin FCG",
                    Email = "admin@fcg.com",
                    Nivel = ETipoUsuario.Administrador,
                    SenhaHash = "IuL0vUhf2mtqMeh2otN5GQ==",
                    CadastradoEm = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    Ativo = true
                },
                new Usuario {
                    Id = 2,
                    Nome = "User FCG",
                    Email = "user@fcg.com",
                    Nivel = ETipoUsuario.Usuario,
                    SenhaHash = "BxZkP2nHgsa2DbpyDZLDRQ==",
                    CadastradoEm = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    Ativo = true
                },
            });
        }
    }
}
