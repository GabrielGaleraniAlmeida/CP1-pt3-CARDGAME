namespace CardGame.Domain.Services;
using CardGame.Domain.Interfaces;
using CardGame.Domain.Models;

public class HighCardRule : IGameRule
{
    public Player? DetermineWinner(List<(Player Player, Card Card)> playedCards)
    {
        if (playedCards == null || !playedCards.Any()) return null;

        // Ordena pelas cartas de maior valor (Rank)
        var winnerEntry = playedCards
            .OrderByDescending(p => p.Card.Rank)
            .First();

        return winnerEntry.Player;
    }

    public bool IsMatchOver(GameMatch match)
    {
        // O jogo acaba quando os jogadores não têm mais cartas
        return !match.Players.Any(p => p.Hand.Count > 0);
    }
}