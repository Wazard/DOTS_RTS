using Unity.Burst;
using Unity.Entities;

partial struct building_barrack_timer_system : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<building_barrack>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        foreach(var (building_barrack, queue_buffer) in SystemAPI.Query<RefRW<building_barrack>,DynamicBuffer<spawn_unit_type_buffer>>().WithAll<is_entity_active>()){

            if(queue_buffer.IsEmpty){
                continue;
            }

            building_barrack.ValueRW.timer += SystemAPI.Time.DeltaTime;
        }
    }

}
