using Unity.Burst;
using Unity.Entities;

partial struct ranged_attack_timer_system : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state){
        state.RequireForUpdate<ranged_attack>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        foreach(var ranged_attack in SystemAPI.Query<RefRW<ranged_attack>>().WithAll<is_entity_active>()){
            
            if(ranged_attack.ValueRO.on_shoot)
                ranged_attack.ValueRW.can_shoot = false;

            if(ranged_attack.ValueRO.can_shoot)
                continue;

            ranged_attack.ValueRW.timer -= SystemAPI.Time.DeltaTime;
            if(ranged_attack.ValueRO.timer <= 0){
                ranged_attack.ValueRW.can_shoot = true;
                ranged_attack.ValueRW.timer = 1/ranged_attack.ValueRO.fire_rate;
            }else
                ranged_attack.ValueRW.can_shoot = false;
        }
    }

}