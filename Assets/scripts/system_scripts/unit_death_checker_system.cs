using JetBrains.Annotations;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

partial struct unit_death_checker_system : ISystem
{
    [BurstCompile]
    private void OnCreate(ref SystemState state){
        state.RequireForUpdate<health>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        //var ecb = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>().CreateCommandBuffer(state.WorldUnmanaged);

        new unit_death_check_job().ScheduleParallel();
    }
}

[WithAll(typeof(is_entity_active))]
public partial struct unit_death_check_job : IJobEntity{
    public void Execute(ref health health ,EnabledRefRW<shootable> shootable_enabled, EnabledRefRW<is_entity_active> is_entity_active){
        if (!health.is_alive()) // Destroy entity if it's not alive
        {
            is_entity_active.ValueRW = false;
            shootable_enabled.ValueRW = false;
        }
    }
}