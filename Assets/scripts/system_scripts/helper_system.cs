using System;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using Unity.VisualScripting;

partial struct HelperSystem : ISystem
{

    public static void deactivate_entity(Entity entity, ref SystemState state)
    {
        state.EntityManager.SetComponentEnabled<is_entity_active>(entity, false);
    }

    public static void activate_entity<T>(Entity entity, ref SystemState state) where T : struct, IComponentData, IEnableableComponent
    {
        state.EntityManager.SetComponentEnabled<is_entity_active>(entity, true);
    }

}
