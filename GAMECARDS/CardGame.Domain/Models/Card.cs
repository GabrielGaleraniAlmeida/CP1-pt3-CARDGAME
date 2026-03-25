namespace CardGame.Domain.Models;
using CardGame.Domain.Enums;

public record Card(Suit Suit, Rank Rank)
{
    public override string ToString() => $"{Rank} of {Suit}";
}