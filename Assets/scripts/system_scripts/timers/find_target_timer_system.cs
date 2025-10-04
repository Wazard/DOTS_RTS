using Unity.Burst;
using Unity.Entities;

partial struct find_target_timer_system : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state){
        state.RequireForUpdate<find_target>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        foreach(var find_target in SystemAPI.Query<RefRW<find_target>>().WithAll<is_entity_active>()){
            
            if(find_target.ValueRO.timer<=0)
                continue;
                
            find_target.ValueRW.timer -= SystemAPI.Time.DeltaTime;
        }
    }
}