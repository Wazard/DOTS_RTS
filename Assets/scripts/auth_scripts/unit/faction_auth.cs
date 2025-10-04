using Unity.Entities;
using UnityEngine;

[RequireComponent(typeof(is_entity_active_auth))]
public class faction_auth : MonoBehaviour
{
    public faction_type unit_faction;
    public class faction_auth_baker : Baker<faction_auth>{
        public override void Bake(faction_auth auth){
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity,new faction(auth.unit_faction));
        }
    }
}
public struct faction : IComponentData{
    public faction_type unit_faction{get; private set;}
    public faction(faction_type unit_faction = default){
        this.unit_faction = unit_faction;
    }

    public void set_faction(faction_type unit_faction){
        this.unit_faction = unit_faction;
    }

}