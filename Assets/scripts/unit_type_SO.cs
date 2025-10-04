using Unity.Entities;
using UnityEngine;

[CreateAssetMenu()]
public class unit_type_SO : ScriptableObject
{


    public unit_type unit_Type;
    public float spawn_time;
    public Sprite sprite;

    public Entity get_prefab_entity(entities_references entities_References){
        switch(unit_Type){
            default:
            case unit_type.None:
            case unit_type.adventure_knight_archer: return entities_References.adventure_knight_archer;
            case unit_type.adventure_viking_armoured_swordsman: return entities_References.adventure_viking_armoured_swordsman;
            case unit_type.adventure_viking_axeman: return entities_References.adventure_viking_axeman;
            case unit_type.adventure_viking_axethrower: return entities_References.adventure_viking_axethrower;
            case unit_type.adventure_viking_hammerer: return entities_References.adventure_viking_hammerer;
            case unit_type.adventure_viking_shieldmaiden: return entities_References.adventure_viking_shieldmaiden;
            case unit_type.adventure_warrior_swordsman: return entities_References.adventure_warrior_swordsman;
        }
    }
}
