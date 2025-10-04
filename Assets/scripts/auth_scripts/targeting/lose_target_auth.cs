using Unity.Entities;
using UnityEngine;

class lose_target_auth : MonoBehaviour{
    public float lose_target_distance;
}

class lose_target_authBaker : Baker<lose_target_auth>
{
    public override void Bake(lose_target_auth authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.None);
        AddComponent(entity,new lose_target{
            lose_target_distance=authoring.lose_target_distance,
        });
    }
}

public struct lose_target : IComponentData{
    public float lose_target_distance;
}