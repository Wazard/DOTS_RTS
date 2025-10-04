using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;

[BurstCompile]
partial struct reset_target_system : ISystem
{
    private ComponentLookup<shootable> shootable_lookup;
    public EntityStorageInfoLookup entity_storage_info_lookup;

    [BurstCompile]
    private void OnCreate(ref SystemState state){
        state.RequireForUpdate<target>();
        shootable_lookup = state.GetComponentLookup<shootable>();
        entity_storage_info_lookup = state.GetEntityStorageInfoLookup();
    }
    
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        shootable_lookup.Update(ref state);
        entity_storage_info_lookup.Update(ref state);

        new reset_target_job{
            shootable_lookup = shootable_lookup,
            entity_storage_info_lookup = entity_storage_info_lookup,
        }.ScheduleParallel();

        new reset_target_override_job{
            shootable_lookup = shootable_lookup,
            entity_storage_info_lookup = entity_storage_info_lookup,
        }.ScheduleParallel();

        new forcefull_reset_target_job().ScheduleParallel();
    }
}

[BurstCompile]
[WithAll(typeof(is_entity_active))]
partial struct reset_target_job : IJobEntity
{
    [ReadOnly] public ComponentLookup<shootable> shootable_lookup;
    [ReadOnly] public EntityStorageInfoLookup entity_storage_info_lookup;
    public void Execute(ref target target)
    {
        if (target.target_entity == Entity.Null)
            return;

        if (!entity_storage_info_lookup.Exists(target.target_entity) || 
            !shootable_lookup.IsComponentEnabled(target.target_entity))
        {
            target.target_entity = default;
        }
    }
}

[BurstCompile]
[WithAll(typeof(is_entity_active))]
partial struct reset_target_override_job : IJobEntity
{
    [ReadOnly] public ComponentLookup<shootable> shootable_lookup;
    [ReadOnly] public EntityStorageInfoLookup entity_storage_info_lookup;
    public void Execute(ref target_override target_override)
    {
        if (target_override.target_entity == Entity.Null)
            return;

        if (!entity_storage_info_lookup.Exists(target_override.target_entity) || 
            !shootable_lookup.IsComponentEnabled(target_override.target_entity))
        {
            target_override.target_entity = default;
        }
    }
}

[BurstCompile,WithAll(typeof(is_selected), typeof(target_override))]
public partial struct forcefull_reset_target_job : IJobEntity{
    public void Execute(ref target target, ref target_override target_Override)
    {
        if(!target.forcefull_reset)
            return;

        target_Override.target_entity = default;
        target.target_entity = default;
        target.forcefull_reset = false;
    }
}