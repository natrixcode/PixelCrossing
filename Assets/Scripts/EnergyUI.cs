using UnityEngine;
using UnityEngine.UI;

public class EnergyUI : MonoBehaviour
{
    [SerializeField] private EnergyManager energyManager;
    [SerializeField] private RectTransform energyBar;

    [SerializeField] private Color filledColor = Color.cyan;
    [SerializeField] private Color emptyColor =
        new Color32(40, 55, 75, 255);

    private Image[] segments;

    private void Start()
    {
        segments = new Image[EnergyManager.MaxEnergy];

        for (int i = 0; i < segments.Length; i++)
        {
            GameObject segment = new GameObject(
                "Segment_" + (i + 1),
                typeof(RectTransform),
                typeof(Image)
            );

            segment.transform.SetParent(energyBar, false);

            segments[i] = segment.GetComponent<Image>();
            segments[i].raycastTarget = false;
        }
    }

    private void Update()
    {
        for (int i = 0; i < segments.Length; i++)
        {
            segments[i].color =
                i < energyManager.CurrentEnergy
                ? filledColor
                : emptyColor;
        }
    }
}