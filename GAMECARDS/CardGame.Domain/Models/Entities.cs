namespace CardGame.Domain.Models;

public class Player
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; set; }
    public List<Card> Hand { get; } = new();
    
    public Player(string name) => Name = name;
}

public record RoundHistory(int RoundNumber, Guid PlayerId, Card CardPlayed, DateTime Timestamp);

public class GameMatch
{
    public Guid MatchId { get; } = Guid.NewGuid();
    public List<Player> Players { get; init; } = new();
    public List<RoundHistory> History { get; } = new();
    public DateTime StartedAt { get; } = DateTime.UtcNow;
}