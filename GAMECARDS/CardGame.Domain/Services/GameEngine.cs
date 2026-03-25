namespace CardGame.Domain.Services;
using CardGame.Domain.Models;
using CardGame.Domain.Interfaces;

public class GameEngine
{
    private readonly GameMatch _match;
    private readonly IGameRule _rules;

    public GameEngine(GameMatch match, IGameRule rules)
    {
        _match = match;
        _rules = rules;
    }

    public void PlayCard(Player player, Card card)
    {
        // Validação Crítica: O jogador realmente tem essa carta?
        if (!player.Hand.Contains(card))
            throw new InvalidOperationException($"{player.Name} não possui a carta {card}.");

        // Execução
        player.Hand.Remove(card);
        
        // Registro no Histórico (Requisito de Auditoria/ML)
        var log = new RoundHistory(
            _match.History.Count + 1, 
            player.Id, 
            card, 
            DateTime.UtcNow
        );
        _match.History.Add(log);
    }

    public Player? FinishRound(List<(Player Player, Card Card)> cardsInTable)
    {
        return _rules.DetermineWinner(cardsInTable);
    }
}