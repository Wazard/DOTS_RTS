using Unity.Entities;
using UnityEngine;

[RequireComponent(typeof(target_auth),typeof(faction_auth))]
class find_target_auth : MonoBehaviour
{
    public bool start_as_active = false;
    public float aggro_range;
}

class find_target_authBaker : Baker<find_target_auth>
{
    public override void Bake(find_target_auth authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity, new find_target(authoring.aggro_range));
        SetComponentEnabled<find_target>(entity,authoring.start_as_active);
    }
}

public struct find_target : IComponentData,IEnableableComponent{
    public float aggro_range;
    public float checks_per_second;
    public float timer;
    public void reset_find_target_timer(){
        timer = 1/checks_per_second;
    }

    public find_target(float aggro_range){
        this.aggro_range = aggro_range;
        this.checks_per_second = 5;
        this.timer = 0;
    }

}