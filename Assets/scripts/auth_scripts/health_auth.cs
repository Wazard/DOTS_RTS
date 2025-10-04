using Unity.Entities;
using UnityEngine;


public class health_auth : MonoBehaviour
{
    public float max_health;
    public float health_multiplier;
    public class health_auth_baker : Baker<health_auth>{
        public override void Bake(health_auth authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new health(authoring.max_health*authoring.health_multiplier));
        }
    }
}

public struct health : IComponentData{
    public float max_health;
    public float current_health;

    public bool on_damage_taken;
    public health(float value){
        max_health = value;
        current_health = max_health;
        on_damage_taken=false;
    }

    public bool is_alive(){
        return current_health > 0;
    }

    public void take_damage(float damage_amount){
        current_health-=damage_amount;
        on_damage_taken=true;
    }

    public void heal_damage(float heal_amount){
        take_damage(-heal_amount);
    }

    public bool is_alive_after_damage(float damage_amount){
        take_damage(damage_amount);
        return is_alive();
    }

    public float get_normalized_health(){
        return current_health/max_health;
    }

}