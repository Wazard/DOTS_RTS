using Unity.Entities;
using UnityEngine;

[RequireComponent(typeof(faction_auth),typeof(size_auth))]
class shootable_auth : MonoBehaviour
{
    public GameObject hit_target_point;
}

class shootable_authBaker : Baker<shootable_auth>
{
    public override void Bake(shootable_auth authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity,new shootable(GetEntity(authoring.hit_target_point,TransformUsageFlags.Dynamic)));    
    }
}

public struct shootable : IComponentData, IEnableableComponent{
    private Entity hit_target_point;

    public shootable(Entity hit_target_point){
        this.hit_target_point = hit_target_point; 
    }
    public Entity get_target_point(){
        return hit_target_point;
    }
}
