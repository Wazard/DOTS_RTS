using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

class look_at_auth : MonoBehaviour{}

class look_at_authBaker : Baker<look_at_auth>
{
    public override void Bake(look_at_auth authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity,new look_at());
    }
}

public struct look_at : IComponentData{
    public float3 look_at_target_position{get;private set;}

    public void set_look_at_target(float3 value){
        look_at_target_position = value;
    }
}
