using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

partial struct ranged_attack_system : ISystem
{
    entities_references entities_References;
    EntityArchetype entityArchetype;
    ComponentLookup<LocalTransform> local_transform_lookup;
    ComponentLookup<shootable> shootable_lookup;
    ComponentLookup<projectile> projectile_lookup;
    ComponentLookup<faction> faction_lookup;

    [BurstCompile]
    private void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<ranged_attack>();
        SystemAPI.TryGetSingleton(out entities_References);
        local_transform_lookup = state.GetComponentLookup<LocalTransform>(true);
        shootable_lookup = state.GetComponentLookup<shootable>(true);
        projectile_lookup = state.GetComponentLookup<projectile>(true);
        faction_lookup = state.GetComponentLookup<faction>(true);
    }

    public void OnUpdate(ref SystemState state)
    {
        if (!SystemAPI.TryGetSingleton(out entities_References))
            return;

        var endSimulationEcbSystem = state.World.GetOrCreateSystemManaged<BeginSimulationEntityCommandBufferSystem>();
        EntityCommandBuffer ecb = endSimulationEcbSystem.CreateCommandBuffer();

        local_transform_lookup.Update(ref state);
        shootable_lookup.Update(ref state);
        faction_lookup.Update(ref state);
        projectile_lookup.Update(ref state);

        // Call the burstable job method
        OnUpdateBurst(ref state, ecb);
    }

    [BurstCompile]
    private void OnUpdateBurst(ref SystemState state, EntityCommandBuffer ecb)
    {
        var jobHandle = new ranged_attack_job
        {
            ecb = ecb.AsParallelWriter(),
            entities_References = entities_References,
            local_transform_lookup = local_transform_lookup,
            shootable_lookup = shootable_lookup,
            faction_lookup = faction_lookup,
            projectile_lookup = projectile_lookup,
        }.ScheduleParallel(state.Dependency);

        state.Dependency = jobHandle;

        jobHandle = new ranged_attack_move_job
        {
            local_transform_lookup = local_transform_lookup,
        }.ScheduleParallel(state.Dependency);

        state.Dependency = jobHandle;

        // The EntityCommandBufferSystem should not be used here as it's managed
    }
}


[BurstCompile]
[WithAll(typeof(is_entity_active))]
public partial struct ranged_attack_job : IJobEntity{
    [ReadOnly] public ComponentLookup<LocalTransform> local_transform_lookup;
    [ReadOnly] public ComponentLookup<shootable> shootable_lookup;
    [ReadOnly] public ComponentLookup<faction> faction_lookup;
    [ReadOnly] public ComponentLookup<projectile> projectile_lookup;
    [NativeDisableParallelForRestriction] public EntityCommandBuffer.ParallelWriter ecb;
    public entities_references entities_References;
    public void Execute(ref ranged_attack ranged_attack, in target target, Entity entity){
        
        if (target.target_entity == Entity.Null)
            return;
        int sort_key = 0;

        RefRO<LocalTransform> localTransform = local_transform_lookup.GetRefRO(entity);
        RefRO<LocalTransform> targetLocalTransform = local_transform_lookup.GetRefRO(target.target_entity);
        float distanceFromTarget = math.distance(targetLocalTransform.ValueRO.Position, localTransform.ValueRO.Position);
        
        if (distanceFromTarget > ranged_attack.ranged_attack_range)
            return;

        if (!ranged_attack.can_shoot)
            return;
        
        // Projectile spawning

        Entity projectile_entity_instance = ecb.Instantiate(sort_key++,entities_References.get_projectile_prefab(ranged_attack.weapon_Type));
        float3 projectile_spawn_position = localTransform.ValueRO.TransformPoint(ranged_attack.projectile_spawn_position);
        ecb.SetComponent(sort_key++ ,projectile_entity_instance, LocalTransform.FromPosition(projectile_spawn_position));

        RefRO<faction> entity_faction = faction_lookup.GetRefRO(entity);
        faction projectile_faction = new faction(entity_faction.ValueRO.unit_faction);
        ecb.SetComponent(sort_key++,projectile_entity_instance,projectile_faction);

        // Projectile target setup
        RefRO<shootable> target_shootable = shootable_lookup.GetRefRO(target.target_entity);
        RefRO<LocalTransform> target_shootable_local_transform = local_transform_lookup.GetRefRO(target_shootable.ValueRO.get_target_point());

        // Apply spread to target point
        float3 targetPosition = target_shootable_local_transform.ValueRO.Position;

        // Set the projectile target point
        projectile_target projectile_projectile_target = new projectile_target(targetLocalTransform.ValueRO.TransformPoint(targetPosition));
        ecb.SetComponent(sort_key++,projectile_entity_instance,projectile_projectile_target);

        ranged_attack.on_shoot_invoke();
        ranged_attack.reset_can_shoot();
    }
}

[BurstCompile]
public partial struct ranged_attack_move_job : IJobEntity{
    [ReadOnly] public ComponentLookup<LocalTransform> local_transform_lookup;
    public void Execute(in target target,in ranged_attack ranged_attack, ref unit unit, ref unit_mover unit_Mover, ref look_at look_At, Entity entity){
        
        if (target.target_entity == Entity.Null){
                if(unit.unit_state == unit_state.in_combat)
                    unit.set_state(unit_state.idling);
                return;
            }

        RefRO<LocalTransform> targetLocalTransform = local_transform_lookup.GetRefRO(target.target_entity);
        RefRO<LocalTransform> local_transform = local_transform_lookup.GetRefRO(entity);

        float distanceFromTarget = math.distance(targetLocalTransform.ValueRO.Position, local_transform.ValueRO.Position);

        if (distanceFromTarget > ranged_attack.ranged_attack_range)
        {
            if(math.all(targetLocalTransform.ValueRO.Position != new float3(game_asset_manager._DEFAULT_SPAWN_VALUE,game_asset_manager._DEFAULT_SPAWN_VALUE,game_asset_manager._DEFAULT_SPAWN_VALUE)))
                unit_Mover.set_target_position(targetLocalTransform.ValueRO.Position);
            return;
        }

        look_At.set_look_at_target(targetLocalTransform.ValueRO.Position);
        unit.set_state(unit_state.in_combat);
    }
}