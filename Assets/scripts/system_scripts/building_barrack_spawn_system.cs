using System.Globalization;
using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

partial struct building_barrack_spawn_system : ISystem
{
    entities_references entities_References;

    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<building_barrack>();

        SystemAPI.TryGetSingleton(out entities_References);
    }

    public void OnUpdate(ref SystemState state)
    {
        if (!SystemAPI.TryGetSingleton(out entities_References))
            return;
        
        var endSimulationEcbSystem = state.World.GetOrCreateSystemManaged<BeginSimulationEntityCommandBufferSystem>();
        EntityCommandBuffer ecb = endSimulationEcbSystem.CreateCommandBuffer();

        if(ecb.IsCreated)
            OnUpdateBrust(ref state, ecb.AsParallelWriter());

    }

    [BurstCompile]
    public void OnUpdateBrust(ref SystemState state, EntityCommandBuffer.ParallelWriter ecb){

        foreach(var (building_Barrack,unit_enqueue,queue_buffer,unit_enqueue_enabled) in SystemAPI.Query<RefRW<building_barrack>,RefRO<building_barrack_unit_enqueue>,DynamicBuffer<spawn_unit_type_buffer>,EnabledRefRW<building_barrack_unit_enqueue>>()){
            queue_buffer.Add(new spawn_unit_type_buffer{
                unit_Type = unit_enqueue.ValueRO.unit_type,
            });
            unit_enqueue_enabled.ValueRW = false;
            building_Barrack.ValueRW.on_unit_queue_changed = true;
        }

        foreach(var (building_barrack, queue_buffer) in SystemAPI.Query<RefRW<building_barrack>,DynamicBuffer<spawn_unit_type_buffer>>().WithAll<is_entity_active>()){
            int sort_key = 0;
            if(queue_buffer.IsEmpty)
                continue;

            unit_type spawning_unit_Type = queue_buffer[0].unit_Type;

            building_barrack.ValueRW.active_unit_Type = spawning_unit_Type;

            unit_type_SO active_unit_type_SO = 
                game_asset_manager.instance.unit_List_SO.GetUnit_Type_SO(spawning_unit_Type);
            building_barrack.ValueRW.timer_max = active_unit_type_SO.spawn_time;

            if(!building_barrack.ValueRO.can_spawn())
                continue;

            building_barrack.ValueRW.timer = 0;

            unit_type_SO unit_Type_SO = game_asset_manager.instance.unit_List_SO.GetUnit_Type_SO(spawning_unit_Type);
            queue_buffer.RemoveAt(0);

            building_barrack.ValueRW.on_unit_queue_changed = true;

            Entity spawned_entity_instance = ecb.Instantiate(sort_key++,unit_Type_SO.get_prefab_entity(entities_References));
            ecb.SetComponent(sort_key++ ,spawned_entity_instance, LocalTransform.FromPosition(building_barrack.ValueRO.entity_spawn_position));

            ecb.SetComponent(sort_key++,spawned_entity_instance, new move_override(building_barrack.ValueRO.entity_spawn_destination,true));
            ecb.SetComponentEnabled<move_override>(sort_key++,spawned_entity_instance,true);

            building_barrack.ValueRW.active_unit_Type = unit_type.None;
        }
    }

}