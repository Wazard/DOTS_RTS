using Unity.Entities;
using UnityEngine;

class worker_auth : MonoBehaviour{}

class worker_authBaker : Baker<worker_auth>
{
    public override void Bake(worker_auth authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity,new worker());
    }
}

public struct worker : IComponentData{}