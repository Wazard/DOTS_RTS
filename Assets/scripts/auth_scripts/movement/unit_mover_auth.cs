using UnityEngine;
using Unity.Entities;
using Unity.Mathematics;

//AUTHORING-COMPONENT

public class unit_mover_auth : MonoBehaviour
{
    public float movement_speed_value;
    public float unit_weight_multiplier;
}

//DOTS-SCRIPT

public struct unit_mover : IComponentData
{
    public float movement_speed_value;
    [SerializeField] private float3 target_position;
    [SerializeField] private float3 default_spawn_position;
    public float3 get_target_position(){
        return target_position;
    }    

    public unit_mover(float movement_speed_value){
        this.movement_speed_value=movement_speed_value;

        default_spawn_position = new float3(game_asset_manager._DEFAULT_SPAWN_VALUE,game_asset_manager._DEFAULT_SPAWN_VALUE,game_asset_manager._DEFAULT_SPAWN_VALUE);
        target_position = default_spawn_position;
        
    }

    public void set_target_position(float3 target_position){

        if(target_position.y == 1000){
            reset_target_position();
            return;
        }
        this.target_position = new float3(target_position.x,0,target_position.z);
    }

    public void reset_target_position(){
        this.target_position = default_spawn_position;
    }

    public bool is_target_position_default(){
        return math.all(target_position == default_spawn_position);
    }

}

//BAKER-CLASS

public class unit_mover_baker : Baker<unit_mover_auth>
{
    public override void Bake(unit_mover_auth authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity,new unit_mover(authoring.movement_speed_value));
    }
}

