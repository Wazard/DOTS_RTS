using Unity.Entities;
using UnityEngine;

[RequireComponent(typeof(is_entity_active_auth))]
class unit_auth : MonoBehaviour{
    public unit_role unit_role;
}

class unit_authBaker : Baker<unit_auth>
{
    public override void Bake(unit_auth auth)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity, new unit{
            unit_role = auth.unit_role,
        });
    }
}

public struct unit : IComponentData {
    public unit_role unit_role;
    public unit_state unit_state;

    public void set_state(unit_state unit_state){
        this.unit_state = unit_state;
    }
}