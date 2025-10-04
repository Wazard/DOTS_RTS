using Unity.Entities;
using UnityEngine;

public class entities_reference_auth : MonoBehaviour
{
    [Header("Projectile Prefabs"),Space(5)]
    public GameObject arrow_prefab;
    public GameObject bullet_prefab;
    public GameObject throwing_axe_prefab;

    [Space(10), Header("Adventure Unit Prefabs"), Space(5)]
    [Header("infantry")]
    [Header("melee"),Space(5)]
    public GameObject adventure_warrior_swordsman; 
    public GameObject adventure_viking_axeman; 
    public GameObject adventure_viking_hammerer; 
    public GameObject adventure_viking_shieldmaiden; 
    public GameObject adventure_viking_armoured_swordsman; 
    [Space(5),Header("ranged"),Space(5)]
    public GameObject adventure_knight_archer;
    public GameObject adventure_viking_axethrower;

    [Space(10), Header("Adventure Building Prefabs"), Space(5)]
    public GameObject adventure_barrack;
    public GameObject adventure_tower;
    public GameObject adventure_house;

    [Space(15), Header("Samurai Building Prefabs"), Space(5)]
    public GameObject samurai_invulnerable_shrine;


    


    public class entities_reference_baker : Baker<entities_reference_auth>
    {
        public override void Bake(entities_reference_auth authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity,new entities_references{
                arrow_prefab = GetEntity(authoring.arrow_prefab,TransformUsageFlags.Dynamic),
                bullet_prefab = GetEntity(authoring.bullet_prefab,TransformUsageFlags.Dynamic),
                throwing_axe_prefab = GetEntity(authoring.throwing_axe_prefab,TransformUsageFlags.Dynamic),
                adventure_warrior_swordsman = GetEntity(authoring.adventure_warrior_swordsman,TransformUsageFlags.Dynamic),
                adventure_viking_axeman = GetEntity(authoring.adventure_viking_axeman,TransformUsageFlags.Dynamic),
                adventure_viking_hammerer = GetEntity(authoring.adventure_viking_hammerer,TransformUsageFlags.Dynamic),
                adventure_viking_shieldmaiden = GetEntity(authoring.adventure_viking_shieldmaiden,TransformUsageFlags.Dynamic),
                adventure_viking_armoured_swordsman = GetEntity(authoring.adventure_viking_armoured_swordsman,TransformUsageFlags.Dynamic),
                adventure_knight_archer = GetEntity(authoring.adventure_knight_archer,TransformUsageFlags.Dynamic),
                adventure_viking_axethrower = GetEntity(authoring.adventure_viking_axethrower,TransformUsageFlags.Dynamic),
                adventure_barrack = GetEntity(authoring.adventure_barrack,TransformUsageFlags.None),
                adventure_house = GetEntity(authoring.adventure_house,TransformUsageFlags.None),
                adventure_tower = GetEntity(authoring.adventure_tower, TransformUsageFlags.None),
                samurai_invulnerable_shrine = GetEntity(authoring.samurai_invulnerable_shrine,TransformUsageFlags.None),
            });
        }
    }
}


public struct entities_references : IComponentData{
    public Entity arrow_prefab;
    public Entity bullet_prefab;
    public Entity throwing_axe_prefab;
    public Entity adventure_warrior_swordsman; 
    public Entity adventure_viking_axeman; 
    public Entity adventure_viking_hammerer; 
    public Entity adventure_viking_shieldmaiden; 
    public Entity adventure_viking_armoured_swordsman;
    public Entity adventure_knight_archer;
    public Entity adventure_viking_axethrower;
    public Entity adventure_tower;
    public Entity adventure_house;
    public Entity adventure_barrack;
    public Entity samurai_invulnerable_shrine;

    public Entity get_projectile_prefab(weapon_SO.weapon_type type){
        switch(type){
            case weapon_SO.weapon_type.bow: return arrow_prefab;
            case weapon_SO.weapon_type.longbow: return arrow_prefab;
            case weapon_SO.weapon_type.throwing_axe: return throwing_axe_prefab;
            default: return bullet_prefab;
        }
    }

}