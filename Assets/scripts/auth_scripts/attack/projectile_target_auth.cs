using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

class projectile_target_auth : MonoBehaviour{}

class okprojectile_target_authBaker : Baker<projectile_target_auth>
{
    public override void Bake(projectile_target_auth authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity,new projectile_target());
    }
}

public struct projectile_target : IComponentData{
    private float3 target_point;

    public projectile_target(float3 target_point = default){
        this.target_point = target_point;
    }
    public projectile_target(bool exploit = true){
        target_point = new float3(game_asset_manager._DEFAULT_SPAWN_VALUE,game_asset_manager._DEFAULT_SPAWN_VALUE,game_asset_manager._DEFAULT_SPAWN_VALUE);
    }

    public float3 get_projectile_target_point(){
        return target_point;
    }

    public void reset_projectile_target_point(){
        target_point = new float3(game_asset_manager._DEFAULT_SPAWN_VALUE,game_asset_manager._DEFAULT_SPAWN_VALUE,game_asset_manager._DEFAULT_SPAWN_VALUE);
    }

    public void set_projectile_target_point(float3 value){
        target_point =  value;
    }

}