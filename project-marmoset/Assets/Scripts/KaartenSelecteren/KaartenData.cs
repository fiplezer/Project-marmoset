using UnityEngine;

[CreateAssetMenu]
public class KaartenData : ScriptableObject
{
    public int CardID; //ID van het kaart
    public string CardName; //Naam van het kaart
    public Sprite CardIMG; //sprite van het kaart
    public string SceneLink; //Scene waar de kaart heen moet linken
    public int Points; //Points die de kaart geeft als hij punten mag geven
}
