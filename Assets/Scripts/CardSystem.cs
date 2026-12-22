using UnityEngine;
using System.Collections.Generic;

public class CardSystem : MonoBehaviour
{
    [SerializeField] private EnergyManager energyManager;

    [SerializeField] private CardData[] deck = new CardData[6];

    [SerializeField] private List<CardData> hand = new List<CardData>();
    [SerializeField] private List<CardData> queue = new List<CardData>();

    [SerializeField] private int selectedSlot = -1;

    public CardData NextCard => queue[0];

    public CardData SelectedCard =>
        selectedSlot >= 0 ? hand[selectedSlot] : null;

    private void Awake()
    {
        hand.Clear();
        queue.Clear();

        for (int i = 0; i < deck.Length; i++)
        {
            if (i < 4)
                hand.Add(deck[i]);
            else
                queue.Add(deck[i]);
        }

        selectedSlot = -1;
    }

    public CardData GetCard(int index)
    {
        return hand[index];
    }

    public bool SelectCard(int index)
    {
        if (index < 0 || index >= hand.Count)
            return false;

        if (energyManager.CurrentEnergy < hand[index].energyCost)
            return false;

        selectedSlot = index;
        return true;
    }

    public bool TryUseSelectedCard()
    {
        if (SelectedCard == null)
            return false;

        CardData usedCard = SelectedCard;

        if (!energyManager.TrySpendEnergy(usedCard.energyCost))
            return false;

        hand[selectedSlot] = queue[0];

        queue.RemoveAt(0);
        queue.Add(usedCard);

        selectedSlot = -1;

        return true;
    }
}