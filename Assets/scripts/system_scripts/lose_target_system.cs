using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

partial struct lose_target_system : ISystem
{
    [BurstCompile]
    private void OnCreate(ref SystemState state){
        state.RequireForUpdate<lose_target>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        foreach(var (local_transform,target, lose_target, target_override) in SystemAPI.Query<RefRO<LocalTransform>,RefRW<target>,RefRO<lose_target>,RefRO<target_override>>().WithAll<is_entity_active>())
        {
            if(!target.ValueRO.has_target())
                continue;

            if(target_override.ValueRO.has_target())
                continue;

            RefRO<LocalTransform> target_local_transform = SystemAPI.GetComponentRO<LocalTransform>(target.ValueRO.target_entity);
            float distance_from_target = math.distance(local_transform.ValueRO.Position, target_local_transform.ValueRO.Position);
            
            if(distance_from_target < lose_target.ValueRO.lose_target_distance)
                continue;
            
            target.ValueRW.target_entity = default;
            target.ValueRW.forcefull_reset=false;
        }
    }
}
