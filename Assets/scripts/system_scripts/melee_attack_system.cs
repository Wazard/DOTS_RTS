using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;
using RaycastHit = Unity.Physics.RaycastHit; 

partial struct melee_attack_system : ISystem
{
    public const float _REACHED_TARGET_OFFSET = .6f;
    CollisionFilter filter;
    NativeList<RaycastHit> RaycastHits;
    PhysicsWorldSingleton physicsWorld;
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<melee_attack>();

        filter = new CollisionFilter
        {
            BelongsTo = ~0u,
            CollidesWith = CollisionLayer.BUILDING_LAYER | CollisionLayer.UNIT_LAYER,
            GroupIndex = 0,
        };

        RaycastHits = new NativeList<RaycastHit>(Allocator.Persistent);
    }

    [BurstCompile]
    public void OnStartRunning(ref SystemState state)
    {
        // Ensure PhysicsWorld is initialized when the system starts running
        physicsWorld = SystemAPI.GetSingleton<PhysicsWorldSingleton>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {

        foreach(var (local_transform,target,melee_attack,unit_mover,look_at) in SystemAPI.Query<RefRO<LocalTransform>,RefRW<target>,RefRW<melee_attack>,RefRW<unit_mover>,RefRW<look_at>>().WithDisabled<move_override>().WithAll<is_entity_active>()){
            if(target.ValueRO.target_entity == Entity.Null)
                continue;

            float target_size = SystemAPI.GetComponentRO<size>(target.ValueRO.target_entity).ValueRO.entity_size;

            RefRO<LocalTransform> target_local_transform = SystemAPI.GetComponentRO<LocalTransform>(target.ValueRO.target_entity);

            float distance_from_target = math.distance(local_transform.ValueRO.Position, target_local_transform.ValueRO.Position);

            bool is_close_enough = distance_from_target<melee_attack.ValueRO.attack_range+target_size;

            if(!is_close_enough){
                unit_mover.ValueRW.set_target_position(target_local_transform.ValueRO.Position);
                continue;
            }
            unit_mover.ValueRW.reset_target_position();

            look_at.ValueRW.set_look_at_target(target_local_transform.ValueRO.Position);

            if (!melee_attack.ValueRO.can_attack)
                continue;
            
            RefRW<health> target_health = SystemAPI.GetComponentRW<health>(target.ValueRO.target_entity);
            target_health.ValueRW.take_damage(melee_attack.ValueRO.damage);

            melee_attack.ValueRW.reset_can_attack();
        }
    }

    public void DrawRaycast(float3 start, float3 end, Color color, float duration) 
    { 
        Debug.DrawLine(start, end, color, duration); }
}
