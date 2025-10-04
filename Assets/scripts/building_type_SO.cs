using Unity.Entities;
using UnityEngine;

[CreateAssetMenu()]
public class building_type_SO : ScriptableObject
{
    public enum building_type{
        none,
        adventure_tower,
        adventure_house,
        adventure_barrack,
        samurai_indestructible_shrine
    }

    public building_type building_Type;
    public Transform prefab;
    public Sprite sprite;
    public Transform visual_ghost_prefab;
    public bool show_in_placement_UI = true;

    public bool is_none(){
        return building_Type==building_type.none;
    }

        public Entity get_prefab_entity(entities_references entities_References){
        switch(building_Type){
            default:
            case building_type.none:
            case building_type.adventure_barrack: return entities_References.adventure_barrack;
            case building_type.adventure_house: return entities_References.adventure_house;
            case building_type.adventure_tower: return entities_References.adventure_tower;
            case building_type.samurai_indestructible_shrine: return entities_References.samurai_invulnerable_shrine;
        }
    }
    
}
