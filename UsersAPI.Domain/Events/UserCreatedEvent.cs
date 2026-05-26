namespace Shared.Contracts.Events
{
    public record UserCreatedEvent
    {
        public int UserId { get; init; }
        public string Nome { get; init; }
        public string Email { get; init; }
        public DateTime CriadoEm { get; init; }
    }
}
