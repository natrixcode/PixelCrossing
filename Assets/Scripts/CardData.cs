using UnityEngine;

[CreateAssetMenu(fileName = "NewCard", menuName = "Game/Card")]
public class CardData : ScriptableObject
{
    public string cardName;
    public int energyCost;
    public Sprite cardIcon;
    public GameObject prefab;
    public bool isSpell;
}