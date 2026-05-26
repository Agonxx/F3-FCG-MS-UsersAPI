using MassTransit;
using Microsoft.Extensions.Configuration;
using Shared.Contracts.Events;
using UsersAPI.Domain.DTOs;
using UsersAPI.Domain.Entities;
using UsersAPI.Domain.Interfaces.Repositories;
using UsersAPI.Domain.Interfaces.Services;
using UsersAPI.Domain.Interfaces.Utils;

namespace UsersAPI.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repo;
        private readonly ICryptoUtils _cryptoUtils;
        private readonly ITokenService _tokenService;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly ISqsPublisher _sqsPublisher;
        private readonly string _sqsQueueUrl;

        public UsuarioService(IUsuarioRepository repo, ICryptoUtils cryptoUtils, ITokenService tokenService, IPublishEndpoint publishEndpoint, ISqsPublisher sqsPublisher, IConfiguration configuration)
        {
            _repo = repo;
            _cryptoUtils = cryptoUtils;
            _tokenService = tokenService;
            _publishEndpoint = publishEndpoint;
            _sqsPublisher = sqsPublisher;
            _sqsQueueUrl = configuration["AWS:SqsUserCreatedQueueUrl"];
        }

        public async Task<string> AuthAsync(string email, string senha)
        {
            var senhaCrypto = _cryptoUtils.EncryptString(senha);
            var usuario = await _repo.GetByEmailAndPassword(email, senhaCrypto);

            if (usuario is null)
                throw new Exception("Usuário não encontrado");

            return _tokenService.GerarToken(usuario.Id, usuario.Nome, usuario.Email, usuario.Nivel, usuario.CadastradoEm);
        }

        public async Task<Usuario> GetByIdAsync(int id)
        {
            var user = await _repo.GetById(id);

            if (user is null)
                throw new Exception("Usuário não encontrado");

            return user;
        }

        public async Task<Usuario> GetMeAsync()
        {
            var user = await _repo.GetMe();

            if (user is null)
                throw new Exception("Usuário não encontrado");

            return user;
        }

        public async Task<List<Usuario>> GetAllAsync()
        {
            return await _repo.GetAll();
        }

        public async Task<bool> CreateAsync(Usuario usuarioObj)
        {
            var emailExiste = await _repo.EmailExists(usuarioObj.Email);

            if (emailExiste)
                throw new Exception("Email já cadastrado no sistema");

            usuarioObj.SenhaHash = _cryptoUtils.EncryptString(usuarioObj.SenhaHash);

            var ret = await _repo.Create(usuarioObj);

            if (ret)
            {
                var userCreatedEvent = new UserCreatedEvent
                {
                    UserId = usuarioObj.Id,
                    Nome = usuarioObj.Nome,
                    Email = usuarioObj.Email,
                    CriadoEm = DateTime.UtcNow
                };

                // Publica no RabbitMQ (NotificationsAPI legada - mantido para compatibilidade)
                await _publishEndpoint.Publish(userCreatedEvent);

                // Publica no SQS para a AWS Lambda
                if (!string.IsNullOrEmpty(_sqsQueueUrl) && _sqsQueueUrl.StartsWith("https://"))
                    await _sqsPublisher.PublishAsync(_sqsQueueUrl, userCreatedEvent);
            }

            return ret;
        }

        public async Task<bool> UpdateAsync(Usuario usuarioObj)
        {
            var existe = await _repo.GetById(usuarioObj.Id);

            if (existe is null)
                throw new Exception("Usuário não encontrado");

            var emailExiste = await _repo.EmailExists(usuarioObj.Email, usuarioObj.Id);

            if (emailExiste)
                throw new Exception("Email já cadastrado no sistema");

            usuarioObj.SenhaHash = _cryptoUtils.EncryptString(usuarioObj.SenhaHash);

            return await _repo.Update(usuarioObj);
        }

        public async Task<bool> DeleteByIdAsync(int id)
        {
            if (id <= 0)
                return false;

            return await _repo.DeleteById(id);
        }
    }
}
