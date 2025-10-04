using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

partial struct move_override_system : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state){
        state.RequireForUpdate<move_override>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        foreach(var (local_transform, move_override,move_override_enabled,unit_mover,unit) in SystemAPI.Query<RefRO<LocalTransform>,RefRO<move_override>,EnabledRefRW<move_override>,RefRW<unit_mover>,RefRW<unit>>().WithAll<is_entity_active>()){
            
            unit_mover.ValueRW.set_target_position(move_override.ValueRO.override_position);
            unit.ValueRW.set_state(unit_state.moving);

            if(math.distancesq(local_transform.ValueRO.Position,move_override.ValueRO.override_position) > unit_movement_system._REACHED_TARGET_OFFSET)
                continue;

            move_override_enabled.ValueRW=false;

        }
    }

}
