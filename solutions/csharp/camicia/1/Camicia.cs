using System;
using System.Collections.Generic;
using System.Linq;

public static class Camicia
{
    public enum GameStatus
    {
        Finished,
        Loop
    }

    public record GameResult(GameStatus Status, int Tricks, int Cards);

    public static GameResult SimulateGame(string[] playerA, string[] playerB)
    {
        var deckA = new Queue<string>(playerA);
        var deckB = new Queue<string>(playerB);
        var seenStates = new HashSet<string>();

        int currentPlayer = 0; // 0 = Гравець A, 1 = Гравець B
        int tricks = 0;
        int cardsPlayed = 0;

        while (deckA.Count > 0 && deckB.Count > 0)
        {
            string state = $"{currentPlayer}:{SerializeDeck(deckA)}|{SerializeDeck(deckB)}";
            if (!seenStates.Add(state))
            {
                return new GameResult(GameStatus.Loop, tricks, cardsPlayed);
            }

            var pile = new List<string>();
            int penalty = 0;
            int penaltyOwner = -1;

            while (true)
            {
                var activeDeck = currentPlayer == 0 ? deckA : deckB;

                if (activeDeck.Count == 0)
                {
                    int winner = 1 - currentPlayer;
                    CollectPile(winner == 0 ? deckA : deckB, pile);
                    tricks++;
                    currentPlayer = winner;
                    break;
                }

                string card = activeDeck.Dequeue();
                pile.Add(card);
                cardsPlayed++;

                int cardPenalty = GetPenalty(card);

                if (cardPenalty > 0)
                {
                    penalty = cardPenalty;
                    penaltyOwner = currentPlayer;
                    currentPlayer = 1 - currentPlayer;
                }
                else if (penalty > 0)
                {
                    penalty--;
                    if (penalty == 0)
                    {
                        CollectPile(penaltyOwner == 0 ? deckA : deckB, pile);
                        tricks++;
                        currentPlayer = penaltyOwner;
                        break;
                    }
                }
                else
                {
                    currentPlayer = 1 - currentPlayer;
                }
            }
        }

        return new GameResult(GameStatus.Finished, tricks, cardsPlayed);
    }

    private static int GetPenalty(string card) => card switch
    {
        "J" => 1,
        "Q" => 2,
        "K" => 3,
        "A" => 4,
        _ => 0
    };

    private static void CollectPile(Queue<string> winnerDeck, List<string> pile)
    {
        foreach (string card in pile)
        {
            winnerDeck.Enqueue(card);
        }
    }

    private static string SerializeDeck(Queue<string> deck) =>
        string.Concat(deck.Select(card => GetPenalty(card) > 0 ? card : "N"));
}