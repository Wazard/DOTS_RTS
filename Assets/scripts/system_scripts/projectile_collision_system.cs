using Unity.Burst;
using Unity.Entities;
using Unity.Physics;
using Unity.Collections;
using Unity.Transforms;

[BurstCompile]
public partial struct projectile_collision_system : ISystem
{
    PhysicsWorldSingleton physicsWorld;
    [BurstCompile]
    public void OnCreate(ref SystemState state){
        state.RequireForUpdate<projectile>();
    }

    public void OnStartRunning(ref SystemState state)
    {
        // Ensure PhysicsWorld is initialized when the system starts running
        physicsWorld = SystemAPI.GetSingleton<PhysicsWorldSingleton>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        physicsWorld = SystemAPI.GetSingleton<PhysicsWorldSingleton>();
        if (physicsWorld.NumBodies == 0){
            UnityEngine.Debug.Log("No physicsWorld detected");// If the physics world is not ready, skip this update
            return;
        }

        var collision_world = physicsWorld.CollisionWorld;

        // Iterate over all projectiles
        foreach (var (projectile, local_transform, faction, projectile_entity) in SystemAPI.Query<RefRW<projectile>, RefRW<LocalTransform>, RefRO<faction>>().WithEntityAccess())
        {
            var aabb = projectile.ValueRO.calculate_aabb(local_transform.ValueRO.Position);

            var overlap_aabb_input = new OverlapAabbInput
            {
                Aabb = aabb,
                Filter = projectile.ValueRO.get_collision_filter()
            };

            var hit_indices = new NativeList<int>(Allocator.Temp);
            if (!collision_world.OverlapAabb(overlap_aabb_input, ref hit_indices))
                continue;
            
            foreach (var hit_index in hit_indices)
            {
                var hit_entity = physicsWorld.Bodies[hit_index].Entity;
                RefRO<faction> hit_faction = SystemAPI.GetComponentRO<faction>(hit_entity);
                
                if(faction.ValueRO.unit_faction == hit_faction.ValueRO.unit_faction)
                    continue;

                if(projectile.ValueRO.penetration <= 0)
                    continue;

                projectile.ValueRW.penetration -=1;

                if (SystemAPI.IsComponentEnabled<shootable>(hit_entity))
                {
                    // Apply damage
                    apply_damage(hit_entity, projectile.ValueRO.damage, ref state);
                    HelperSystem.deactivate_entity(projectile_entity,ref state);
                    break;
                }
            }
            
        }
    }

    private void apply_damage(Entity target_entity, float damage, ref SystemState state)
    {
        if (SystemAPI.HasComponent<health>(target_entity))
        {
            var health = SystemAPI.GetComponentRW<health>(target_entity);
            health.ValueRW.take_damage(damage);
        }
    }
}
