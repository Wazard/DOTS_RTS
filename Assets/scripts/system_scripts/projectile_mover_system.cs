using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine.Animations;

partial struct projectile_mover_system : ISystem
{
    private ComponentLookup<LocalTransform> localTransformLookup;
    float3 default_spawn_position;

    [BurstCompile]
    public void OnCreate(ref SystemState state){
        default_spawn_position = new float3(game_asset_manager._DEFAULT_SPAWN_VALUE,game_asset_manager._DEFAULT_SPAWN_VALUE,game_asset_manager._DEFAULT_SPAWN_VALUE);
        localTransformLookup = state.GetComponentLookup<LocalTransform>(true);
        state.RequireForUpdate<projectile>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        // Cache component lookups for performance
        localTransformLookup.Update(ref state);

        foreach (var (projectile, localTransform, projectile_target, look_at, projectile_entity) in SystemAPI.Query<RefRO<projectile>, RefRW<LocalTransform>, RefRO<projectile_target>, RefRW<look_at>>().WithEntityAccess().WithAll<is_entity_active>())
        {

            float3 target_point = projectile_target.ValueRO.get_projectile_target_point();

            if(math.all(localTransform.ValueRO.Position == default_spawn_position))
            {
                HelperSystem.deactivate_entity(projectile_entity, ref state);
                continue;
            }

            if (math.all(target_point == default_spawn_position))
            {
                HelperSystem.deactivate_entity(projectile_entity, ref state);
                continue;
            }

            // Get target position using the cached lookup
            float3 targetDirection = math.normalize(target_point - localTransform.ValueRO.Position);
            look_at.ValueRW.set_look_at_target(target_point);

            localTransform.ValueRW.Position += targetDirection * projectile.ValueRO.speed * SystemAPI.Time.DeltaTime;

            if (!(math.distance(localTransform.ValueRO.Position, target_point) < projectile.ValueRO.destroy_distance))
                continue;

            HelperSystem.deactivate_entity(projectile_entity,ref state);
        }
    }
}