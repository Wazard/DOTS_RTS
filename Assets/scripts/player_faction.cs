using UnityEngine;

public class player_faction : MonoBehaviour
{
    [SerializeField] public faction_type playing_faction;
    public static player_faction instance{get;private set;}
    private void Awake(){
        instance= this;
    }
}
