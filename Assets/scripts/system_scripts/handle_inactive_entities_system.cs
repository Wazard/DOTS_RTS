using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

partial struct handle_active_entities_system : ISystem
{

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        new handle_active_entities_job().ScheduleParallel();
    }
}

[WithDisabled(typeof(is_entity_active))]
public partial struct handle_active_entities_job : IJobEntity{
    public void Execute(ref LocalTransform localTransform){
        float3 default_spawn_position = new float3(1f,1f,1f) * game_asset_manager._DEFAULT_SPAWN_VALUE;
        if(math.all(localTransform.Position != default_spawn_position))
            localTransform.Position = default_spawn_position;
    }
}