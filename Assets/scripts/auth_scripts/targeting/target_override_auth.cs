using Unity.Entities;
using UnityEngine;

[RequireComponent(typeof(target_auth))]
class target_override_auth : MonoBehaviour {}

class target_override_authBaker : Baker<target_override_auth>
{
    public override void Bake(target_override_auth authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.None);
        AddComponent(entity,new target_override());
        SetComponentEnabled<target_override>(entity,false);
    }
}


public struct target_override : IComponentData, IEnableableComponent{
    public Entity target_entity;
    public bool has_target(){
        return target_entity != Entity.Null;
    }
}