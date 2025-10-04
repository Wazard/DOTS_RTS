using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

partial struct target_override_system : ISystem
{
    private ComponentLookup<target_override> target_override_component_lookup;
    [BurstCompile]
    public void OnCreate(ref SystemState state){
        state.RequireForUpdate<target_override>();
        target_override_component_lookup = state.GetComponentLookup<target_override>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        target_override_component_lookup.Update(ref state);

        new target_override_job{
            target_override_component_lookup = target_override_component_lookup
        }.Schedule();
    }
}

[BurstCompile]
[WithAll(typeof(target_override))]
[WithAll(typeof(is_entity_active))]
public partial struct target_override_job : IJobEntity{
    public ComponentLookup<target_override> target_override_component_lookup;
    public void Execute(ref target target, Entity entity){
        target.target_entity = target_override_component_lookup[entity].target_entity;
        target_override_component_lookup.SetComponentEnabled(entity,false);
    }
}
