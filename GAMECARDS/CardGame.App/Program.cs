// CardGame.App/Program.cs
using CardGame.Domain.Models;
using CardGame.Domain.Services;
using CardGame.Domain.Interfaces;

// 1. Setup
var deck = new CardGame.Domain.Services.Deck();
deck.Shuffle();

var p1 = new Player("IA_Alpha");
var p2 = new Player("Human_User");

// 2. Distribuir 3 cartas
for (int i = 0; i < 3; i++) {
    p1.Hand.Add(deck.Deal());
    p2.Hand.Add(deck.Deal());
}

var match = new GameMatch { Players = { p1, p2 } };
// Note que passamos a regra via interface
var engine = new GameEngine(match, new HighCardRule());

Console.WriteLine("--- Iniciando Partida ---");

// 3. Loop de Jogo
while (p1.Hand.Count > 0) {
    var c1 = p1.Hand[0];
    var c2 = p2.Hand[0];

    Console.WriteLine($"{p1.Name} jogou {c1} | {p2.Name} jogou {c2}");

    engine.PlayCard(p1, c1);
    engine.PlayCard(p2, c2);

    // No seu código, FinishRound espera uma lista de tuplas
    var roundWinner = engine.FinishRound(new List<(Player, Card)> { (p1, c1), (p2, c2) });
    Console.WriteLine($"Vencedor da rodada: {roundWinner?.Name ?? "Empate"}");
}

// 4. Persistência
MatchPersistence.SaveToFile(match, "match_history.json");
Console.WriteLine("\nSucesso! Confira o arquivo 'match_history.json'.");