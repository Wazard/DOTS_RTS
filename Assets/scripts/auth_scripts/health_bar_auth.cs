using Unity.Entities;
using UnityEngine;

class health_bar_auth : MonoBehaviour
{
    [Header("Base Unit Reference"), Space(5)]
    public GameObject UnitGame_object;

    [Space(15),Header("Health Bar Settings"),Space(5)]
    public GameObject HealthBarGame_object;
}

class health_bar_authBaker : Baker<health_bar_auth>
{
    public override void Bake(health_bar_auth authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity, new health_bar(
            health_bar_entity: GetEntity(authoring.HealthBarGame_object, TransformUsageFlags.NonUniformScale),
            base_unit_entity: GetEntity(authoring.UnitGame_object, TransformUsageFlags.Dynamic)
        ));
    }
}

public struct health_bar : IComponentData
{
    private Entity base_unit_entity;
    private Entity health_bar_entity;
    public health_bar(Entity base_unit_entity, Entity health_bar_entity)
    {
        this.base_unit_entity = base_unit_entity;
        this.health_bar_entity = health_bar_entity;
    }

    public Entity get_base_unit_entity() { return base_unit_entity; }
    public Entity get_health_bar_entity() { return health_bar_entity; }

}
