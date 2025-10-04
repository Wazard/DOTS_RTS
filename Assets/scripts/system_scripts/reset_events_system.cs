using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;

[UpdateInGroup(typeof(LateSimulationSystemGroup))]
partial struct reset_events_system : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
    }

    public void OnUpdate(ref SystemState state)
    {
        new reset_is_selected_events_job().ScheduleParallel();
        new reset_ranged_attack_event_job().ScheduleParallel();
        new reset_health_event_job().ScheduleParallel();

        NativeList<Entity> on_barrack_unit_queue_changed_entity_list = new NativeList<Entity>(Allocator.TempJob);

        new reset_building_barrack_event_job(){
            on_unit_queue_changed_entities = on_barrack_unit_queue_changed_entity_list.AsParallelWriter()
        }.ScheduleParallel(state.Dependency).Complete();

        DOTS_event_manager.instance.trigger_on_barrack_unit_queue_changed_event(on_barrack_unit_queue_changed_entity_list);

    }
}

[BurstCompile]
[WithAll(typeof(is_entity_active))]
public partial struct reset_ranged_attack_event_job : IJobEntity{
    public void Execute(RefRW<ranged_attack> ranged_attack){
        if(ranged_attack.ValueRW.on_shoot)
                ranged_attack.ValueRW.on_shoot = false;
    }
}

[BurstCompile]
[WithAll(typeof(is_entity_active))]
public partial struct reset_health_event_job : IJobEntity{
    public void Execute(RefRW<health> health){
        if(health.ValueRO.on_damage_taken)
            health.ValueRW.on_damage_taken = false;
    }
}

[BurstCompile,WithOptions(EntityQueryOptions.IgnoreComponentEnabledState)]
[WithAll(typeof(is_entity_active))]
public partial struct reset_is_selected_events_job : IJobEntity{
    public void Execute(ref is_selected selected){
        if(selected.on_selected_canceled)
            selected.on_selected_canceled = false;
        if(selected.on_selected_performed) 
            selected.on_selected_performed = false;
    }
}

[BurstCompile]
[WithAll(typeof(is_entity_active))]
public partial struct reset_building_barrack_event_job : IJobEntity{
    public NativeList<Entity>.ParallelWriter on_unit_queue_changed_entities;
    public void Execute(RefRW<building_barrack> building_Barrack, Entity entity){
        if(building_Barrack.ValueRO.on_unit_queue_changed){
            on_unit_queue_changed_entities.AddNoResize(entity);
            building_Barrack.ValueRW.on_unit_queue_changed = false;
        }
    }
}