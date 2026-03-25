using CardGame.Domain.Services;
using CardGame.Domain.Models;
using Xunit;

namespace CardGame.Tests;

public class DeckTests
{
    [Fact]
    public void Deck_DeveTer52CartasAoIniciar()
    {
        var deck = new Deck();
        // Simular distribuição de todas as cartas
        int count = 0;
        try { while(true) { deck.Deal(); count++; } }
        catch { }
        
        Assert.Equal(52, count);
    }
}