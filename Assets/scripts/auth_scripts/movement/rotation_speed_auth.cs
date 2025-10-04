using UnityEngine;
using Unity.Entities;

//AUTHORING-COMPONENT

public class rotation_speed_auth : MonoBehaviour
{
    public float speed_value;
}

//DOTS-SCRIPT

public struct rotation_speed : IComponentData
{
    public float rotation_speed_value;
}

//BAKER-CLASS

public class rotation_speed_baker : Baker<rotation_speed_auth>
{
    public override void Bake(rotation_speed_auth authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity,new rotation_speed{
            rotation_speed_value = authoring.speed_value,
        });
    }
}

