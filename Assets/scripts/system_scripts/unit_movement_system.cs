using System.Diagnostics;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;

partial struct unit_movement_system : ISystem
{
    public const float _REACHED_TARGET_OFFSET = .4f;

    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<unit_mover>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        Unit_movement_job unit_Movement_Job = new Unit_movement_job
        {
            delta_time = SystemAPI.Time.DeltaTime,
        };

        unit_Movement_Job.ScheduleParallel();
    }
}

[BurstCompile]
[WithAll(typeof(is_entity_active))]
public partial struct Unit_movement_job : IJobEntity
{
    public float delta_time;

    public void Execute(ref LocalTransform local_t, ref unit_mover unit_mover, ref look_at look_At, ref PhysicsVelocity physics_velocity, ref unit unit)
    {
        if(unit.unit_state == unit_state.in_combat)
            return;

        if (unit_mover.is_target_position_default())
        {
            if(unit.unit_state == unit_state.moving)
                unit.set_state(unit_state.idling); 
            physics_velocity.Linear = default;
            physics_velocity.Angular = default;
            return;
        }


        unit.set_state(unit_state.moving);

        // LOOK_AT
        look_At.set_look_at_target(unit_mover.get_target_position());

        float3 move_direction = unit_mover.get_target_position() - local_t.Position;

        if (math.lengthsq(move_direction) < unit_movement_system._REACHED_TARGET_OFFSET)
        {
            unit_mover.reset_target_position();
            return;
        }

        move_direction = math.normalize(move_direction);

        physics_velocity.Linear = move_direction * unit_mover.movement_speed_value;
        physics_velocity.Angular = float3.zero;
        local_t.Position = new float3(local_t.Position.x,0,local_t.Position.z);
    }
}
