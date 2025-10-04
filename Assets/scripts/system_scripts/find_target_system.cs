using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;

partial struct find_target_system : ISystem
{
    public ComponentLookup<shootable> shootable_lookup;
    public ComponentLookup<faction> faction_lookup;
    public ComponentLookup<LocalTransform> local_transform_component_lookup;
    public const float _TARGET_DISTANCE_OFFSET = 2f;
    public const float _SPHERE_POSITION_OFFSET = 0f;
    CollisionFilter filter;
    NativeList<DistanceHit> distanceHits;
    PhysicsWorldSingleton physicsWorld;

    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<find_target>();

        shootable_lookup = state.GetComponentLookup<shootable>();
        faction_lookup = state.GetComponentLookup<faction>();
        local_transform_component_lookup = state.GetComponentLookup<LocalTransform>();
        
        filter = new CollisionFilter
        {
            BelongsTo = ~0u,
            CollidesWith = CollisionLayer.BUILDING_LAYER | CollisionLayer.UNIT_LAYER,
            GroupIndex = 0,
        };

        distanceHits = new NativeList<DistanceHit>(Allocator.Persistent);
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
        local_transform_component_lookup.Update(ref state);
        shootable_lookup.Update(ref state);
        faction_lookup.Update(ref state);

        physicsWorld = SystemAPI.GetSingleton<PhysicsWorldSingleton>();
        if (physicsWorld.NumBodies == 0){
            Debug.Log("No physicsWorld detected");// If the physics world is not ready, skip this update
            return;
        }

        new find_target_job(
            local_transform_component_lookup:local_transform_component_lookup,
            faction_lookup:faction_lookup,
            shootable_lookup:shootable_lookup,
            distanceHits:distanceHits,
            physicsWorld:physicsWorld,
            filter:filter
        ).Schedule();
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        distanceHits.Dispose();
    }
}

[BurstCompile,WithDisabled(typeof(target_override))]
[WithAll(typeof(is_entity_active))]
public partial struct find_target_job : IJobEntity{
    public NativeList<DistanceHit> distanceHits;
    [ReadOnly] public ComponentLookup<shootable> shootable_lookup;
    [ReadOnly] public ComponentLookup<faction> faction_lookup;
    [ReadOnly] public ComponentLookup<LocalTransform> local_transform_component_lookup;
    [ReadOnly] public PhysicsWorldSingleton physicsWorld;
    [ReadOnly] public CollisionFilter filter;

    public find_target_job(ComponentLookup<shootable> shootable_lookup,
        ComponentLookup<faction> faction_lookup,
        ComponentLookup<LocalTransform> local_transform_component_lookup,
        NativeList<DistanceHit> distanceHits,
        PhysicsWorldSingleton physicsWorld,
        CollisionFilter filter
    ){
        this.shootable_lookup = shootable_lookup;
        this.faction_lookup = faction_lookup;
        this.local_transform_component_lookup = local_transform_component_lookup;
        this.distanceHits = distanceHits;
        this.physicsWorld = physicsWorld;
        this.filter = filter;
        __TypeHandle = default;
    }

    public void Execute(ref find_target find_target, ref target target, Entity entity){
        LocalTransform localTransform = local_transform_component_lookup[entity];

        if (find_target.timer > 0)
            return;

        float3 sphere_position = localTransform.Position;
        float3 forward = math.mul(localTransform.Rotation, new float3(0, 0, 1));
        sphere_position += forward * find_target_system._SPHERE_POSITION_OFFSET;

        Entity closest_target_entity = Entity.Null;
        float closest_target_entity_distance = float.MaxValue;
        float current_target_distance_offset = 0f;

        if(target.has_target()){
            closest_target_entity = target.target_entity;
            LocalTransform target_entity_local_transform = local_transform_component_lookup[closest_target_entity];
            closest_target_entity_distance = math.distance(localTransform.Position,target_entity_local_transform.Position);
            current_target_distance_offset = find_target_system._TARGET_DISTANCE_OFFSET;
        }
        distanceHits.Clear();

        if (!physicsWorld.OverlapSphere(sphere_position, find_target.aggro_range, ref distanceHits, filter))
            return;

        foreach (DistanceHit distanceHit in distanceHits)
        {
            if (!shootable_lookup.IsComponentEnabled(distanceHit.Entity))
                continue;

            faction target_faction = faction_lookup[distanceHit.Entity];
            
            if (target_faction.unit_faction == faction_lookup[entity].unit_faction)
                continue;

            if(distanceHit.Distance + current_target_distance_offset >= closest_target_entity_distance)
                continue;

            closest_target_entity = distanceHit.Entity;
            closest_target_entity_distance = distanceHit.Distance;
        }

        DrawSphere(sphere_position, find_target.aggro_range);
        
        target.assign_target(closest_target_entity);
        find_target.reset_find_target_timer();
    }
    public void DrawSphere(float3 position, float radius)
    {
        Debug.DrawLine(position, position + new float3(0, 0, radius), Color.red);
        Debug.DrawLine(position, position - new float3(0, 0, radius), Color.red);
        Debug.DrawLine(position, position + new float3(radius, 0, 0), Color.red);
        Debug.DrawLine(position, position - new float3(radius, 0, 0), Color.red);
    }
}