using System.Numerics;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

[UpdateInGroup(typeof(LateSimulationSystemGroup))]
[UpdateBefore(typeof(reset_events_system))]
public partial struct health_bar_system : ISystem
{
    RefRO<health> base_unit_health;
    float normalized_health;

    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<health>();
    }

    //[BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        // Move the managed functionality outside of Burst-compiled method
        UnityEngine.Vector3 camera_forward = GetCameraForward();

        foreach (var (health_bar, local_transform) in SystemAPI.Query<RefRW<health_bar>, RefRW<LocalTransform>>())
        {
            RefRO<LocalTransform> base_unit_local_transform = SystemAPI.GetComponentRO<LocalTransform>(health_bar.ValueRO.get_base_unit_entity());
            local_transform.ValueRW.Rotation = base_unit_local_transform.ValueRO.InverseTransformRotation(quaternion.LookRotation(camera_forward, math.up()));

            base_unit_health = SystemAPI.GetComponentRO<health>(health_bar.ValueRO.get_base_unit_entity());

            if (!base_unit_health.ValueRO.on_damage_taken)
                continue;

            normalized_health = base_unit_health.ValueRO.get_normalized_health();

            RefRW<PostTransformMatrix> health_bar_entity_post_transform_matrix =
                SystemAPI.GetComponentRW<PostTransformMatrix>(health_bar.ValueRO.get_health_bar_entity());

            health_bar_entity_post_transform_matrix.ValueRW.Value = float4x4.Scale(normalized_health, 1, 1);
        }
    }

    // Managed function to get camera forward
    public static UnityEngine.Vector3 GetCameraForward()
    {
        return Camera.main.transform.forward;
    }
}
