namespace CardGame.Domain.Interfaces;
using CardGame.Domain.Models;

public interface IGameRule
{
    Player? DetermineWinner(List<(Player Player, Card Card)> playedCards);
    bool IsMatchOver(GameMatch match);
}