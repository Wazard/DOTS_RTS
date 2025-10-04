using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

class move_override_auth : MonoBehaviour
{
    
}

class move_override_authBaker : Baker<move_override_auth>
{
    public override void Bake(move_override_auth authoring){
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity,new move_override());
        SetComponentEnabled<move_override>(entity,false);
    }
}

public struct move_override : IComponentData, IEnableableComponent{
    public float3 override_position;
    private float3 default_position;

    public move_override(float3 spawn_position, bool activate_constructor = false){
        default_position = new float3(game_asset_manager._DEFAULT_SPAWN_VALUE,game_asset_manager._DEFAULT_SPAWN_VALUE,game_asset_manager._DEFAULT_SPAWN_VALUE);
        override_position = activate_constructor?spawn_position:default_position;
    }

    public bool is_move_override_position_default(){
        return math.all(override_position==default_position);
    }
}