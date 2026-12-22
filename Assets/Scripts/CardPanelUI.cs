using UnityEngine;
using UnityEngine.UI;

public class CardPanelUI : MonoBehaviour
{
    [SerializeField] private CardSystem cardSystem;
    [SerializeField] private Button[] buttons = new Button[4];
    [SerializeField] private Image[] icons = new Image[4];
    [SerializeField] private Image nextIcon;

    private readonly Color normalColor = new Color32(48, 70, 94, 255);
    private readonly Color selectedColor = new Color32(75, 225, 255, 255);

    private void Start()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            int slot = i;
            buttons[i].transition = Selectable.Transition.None;
            buttons[i].onClick.AddListener(() => cardSystem.SelectCard(slot));
        }
    }

    private void LateUpdate()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            CardData card = cardSystem.GetCard(i);
            ShowIcon(icons[i], card);
            buttons[i].image.color = card == cardSystem.SelectedCard
                ? selectedColor
                : normalColor;
        }

        ShowIcon(nextIcon, cardSystem.NextCard);
    }

    private void ShowIcon(Image image, CardData card)
    {
        image.sprite = card.cardIcon;
        image.preserveAspect = true;
        image.enabled = card.cardIcon != null;
    }
}
