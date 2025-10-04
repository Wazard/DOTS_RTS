using Unity.Entities;
using UnityEngine;

public class target_auth : MonoBehaviour
{
    //[SerializeField] private GameObject target_object;
    public class target_auth_baker : Baker<target_auth>
    {
        public override void Bake(target_auth auth)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            // if(auth.target_object != null)
            //     AddComponent(entity, new target(auth.search_timeout,GetEntity(auth.target_object, TransformUsageFlags.Dynamic)));
            // else
            AddComponent(entity, new target());
        }
    }
}

public struct target : IComponentData{
    public Entity target_entity;
    public bool forcefull_reset;

    public void assign_target(Entity entity){
        target_entity=entity;
    }
    public target(Entity target = default){
        target_entity = target;
        forcefull_reset=false;
    }

    public bool has_target(){
        return target_entity!=Entity.Null;
    }
}