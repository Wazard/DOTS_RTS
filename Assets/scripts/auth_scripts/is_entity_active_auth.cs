using Unity.Entities;
using UnityEngine;

class is_entity_active_auth : MonoBehaviour{}

class is_entity_activie_authBaker : Baker<is_entity_active_auth>
{
    public override void Bake(is_entity_active_auth authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.None);
        AddComponent(entity, new is_entity_active());
        SetComponentEnabled<is_entity_active>(entity,true);
    }
}

public struct is_entity_active : IComponentData, IEnableableComponent{}
