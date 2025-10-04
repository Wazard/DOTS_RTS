using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

partial struct look_at_system : ISystem
{
    private ComponentLookup<rotation_speed> rotation_speed_component_lookup;

    [BurstCompile]
    public void OnCreate(ref SystemState state){
        state.RequireForUpdate<look_at>();
        rotation_speed_component_lookup = state.GetComponentLookup<rotation_speed>();
    }


    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        rotation_speed_component_lookup.Update(ref state);

        new look_at_job(rotation_speed_component_lookup,SystemAPI.Time.DeltaTime).ScheduleParallel(); 
    }
}

[BurstCompile]
[WithAll(typeof(is_entity_active))]
public partial struct look_at_job : IJobEntity {
    [ReadOnly] public ComponentLookup<rotation_speed> rotation_speed_component_lookup;
    public float DeltaTime;
    public void Execute(ref LocalTransform localTransform, in look_at look_at, Entity entity){
            float3 targetDirection = math.normalize(look_at.look_at_target_position - localTransform.Position);

            if(rotation_speed_component_lookup.HasComponent(entity)){
                rotation_speed rotation_speed = rotation_speed_component_lookup[entity];

                localTransform.Rotation = math.slerp(
                localTransform.Rotation, 
                quaternion.LookRotation(targetDirection, math.up()),DeltaTime*rotation_speed.rotation_speed_value);
            }else
                localTransform.Rotation = quaternion.LookRotation(targetDirection,math.up());
    }
    public look_at_job(ComponentLookup<rotation_speed> rotation_speed_component_lookup, float DeltaTime){
        this.rotation_speed_component_lookup = rotation_speed_component_lookup;
        this.DeltaTime = DeltaTime;
        __TypeHandle = default;
    }
}