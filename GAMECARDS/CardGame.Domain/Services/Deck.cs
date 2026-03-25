namespace CardGame.Domain.Services;
using CardGame.Domain.Models;
using CardGame.Domain.Enums;

public class Deck
{
    private readonly List<Card> _cards = new();
    private readonly Random _random = new();

    public Deck()
    {
        foreach (Suit s in Enum.GetValues(typeof(Suit)))
            foreach (Rank r in Enum.GetValues(typeof(Rank)))
                _cards.Add(new Card(s, r));
    }

    public void Shuffle()
    {
        for (int n = _cards.Count - 1; n > 0; n--)
        {
            int k = _random.Next(n + 1);
            (_cards[k], _cards[n]) = (_cards[n], _cards[k]);
        }
    }

    public Card Deal()
    {
        if (_cards.Count == 0) throw new InvalidOperationException("O baralho está vazio.");
        var card = _cards[0];
        _cards.RemoveAt(0);
        return card;
    }
}