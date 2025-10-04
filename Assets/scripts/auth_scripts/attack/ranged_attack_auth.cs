using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

[RequireComponent(typeof(target_auth))]
class ranged_attack_auth : MonoBehaviour
{
    public Transform bullet_spawn_position_transform;
    public weapon_SO weapon_SO;
    class ranged_attack_authBaker : Baker<ranged_attack_auth>
    {
        public override void Bake(ranged_attack_auth authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new ranged_attack(
                projectile_spawn_position:authoring.bullet_spawn_position_transform.localPosition,
                weapon_SO:authoring.weapon_SO
            ));
        }
    }
}

public struct ranged_attack : IComponentData{
    public float damage_multiplier;
    public float fire_rate;
    public float ranged_attack_range;
    public float bulls_eye_range;
    public bool can_shoot;
    public float timer;
    public float max_range_spread;
    public float3 projectile_spawn_position;
    public bool on_shoot;
    public weapon_SO.weapon_type weapon_Type;

    public void reset_can_shoot(){
        can_shoot=false;
    }

    public void on_shoot_invoke(){
        on_shoot=true;
    }
    public ranged_attack(weapon_SO weapon_SO, float3 projectile_spawn_position){
        fire_rate = weapon_SO.attack_rate;
        ranged_attack_range = weapon_SO.attack_range;
        this.projectile_spawn_position = projectile_spawn_position;
        max_range_spread = weapon_SO.max_range_spread;
        bulls_eye_range = weapon_SO.bulls_eye_range;
        weapon_Type = weapon_SO.weapon_Type;
        damage_multiplier = weapon_SO.damage_multiplier;
        on_shoot=false;
        can_shoot = true;
        timer = 0;
    }
}