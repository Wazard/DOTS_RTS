using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

class building_barrack_auth : MonoBehaviour
{
    public float timer_max = 2;
    public bool perpetue_spawning=true;
    public Transform spawn_point;
    public static readonly int entity_count = 5;
}

class building_barrack_authBaker : Baker<building_barrack_auth>
{
    public override void Bake(building_barrack_auth authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.None);

        AddComponent(entity, new building_barrack(authoring.timer_max,authoring.spawn_point.position,authoring.perpetue_spawning));
        AddComponent(entity, new building_barrack_unit_enqueue());
        SetComponentEnabled<building_barrack_unit_enqueue>(entity,false);

        AddBuffer<spawn_unit_type_buffer>(entity);
    }
}

public struct building_barrack : IComponentData{
    public float timer;
    public float timer_max;
    public bool is_actively_spawning;
    public float3 entity_spawn_position;
    public float3 entity_spawn_destination;
    public unit_type active_unit_Type;
    public bool on_unit_queue_changed;


    public building_barrack(float timer_max,float3 entity_spawn_position,bool is_actively_spawning){
        this.timer_max = timer_max;
        this.is_actively_spawning = is_actively_spawning;
        this.timer = 0;
        this.entity_spawn_position = entity_spawn_position;
        this.entity_spawn_destination = entity_spawn_position+new float3(1,0,1);
        active_unit_Type = default;
        on_unit_queue_changed = false;

    }

    public bool can_spawn(){
        return timer>=timer_max;
    }
}

public struct building_barrack_unit_enqueue : IComponentData, IEnableableComponent{
    public unit_type unit_type;
}

[InternalBufferCapacity(10)]
public struct spawn_unit_type_buffer : IBufferElementData{
    public unit_type unit_Type;
}