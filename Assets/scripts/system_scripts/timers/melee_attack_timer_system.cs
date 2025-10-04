using Unity.Burst;
using Unity.Entities;

partial struct melee_attack_timer_system : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state){
        state.RequireForUpdate<melee_attack>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        foreach(var melee_attack in SystemAPI.Query<RefRW<melee_attack>>().WithAll<is_entity_active>()){

            if(melee_attack.ValueRO.can_attack)
                continue;

            melee_attack.ValueRW.timer -= SystemAPI.Time.DeltaTime;
            if(melee_attack.ValueRO.timer <= 0){
                melee_attack.ValueRW.can_attack = true;
                melee_attack.ValueRW.timer = 1/melee_attack.ValueRO.attack_rate;
            }else
                melee_attack.ValueRW.can_attack = false;
        }
    }

}