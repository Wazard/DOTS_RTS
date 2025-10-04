using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;

[UpdateInGroup(typeof(LateSimulationSystemGroup))]
[UpdateBefore(typeof(reset_events_system))]
partial struct selected_visual_system : ISystem
{
    [BurstCompile]
    private void OnCreate(ref SystemState state){
        state.RequireForUpdate<is_selected>();
    }
    
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        foreach(var is_selected in SystemAPI.Query<RefRO<is_selected>>().WithPresent<is_selected>().WithAll<is_entity_active>()){
            if(is_selected.ValueRO.on_selected_canceled){
                RefRW<LocalTransform> selected_entity_visual = SystemAPI.GetComponentRW<LocalTransform>(is_selected.ValueRO.selected_visual_entity);
                selected_entity_visual.ValueRW.Scale = 0;
            }
            if(is_selected.ValueRO.on_selected_performed){
                RefRW<LocalTransform> selected_entity_visual = SystemAPI.GetComponentRW<LocalTransform>(is_selected.ValueRO.selected_visual_entity);
                selected_entity_visual.ValueRW.Scale = is_selected.ValueRO.selected_visual_scale;
            }
        }
    }
    
}

