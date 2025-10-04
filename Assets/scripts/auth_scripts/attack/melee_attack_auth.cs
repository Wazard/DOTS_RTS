using Unity.Entities;
using UnityEngine;

class melee_attack_auth : MonoBehaviour
{
    public float attack_range;
    public float attack_rate;
    public float attack_damage;
    public attack_type attack_type;
}

class melee_attack_authBaker : Baker<melee_attack_auth>
{
    public override void Bake(melee_attack_auth authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity, new melee_attack(
            authoring.attack_range,
            authoring.attack_rate,
            authoring.attack_type,
            authoring.attack_damage
        ));    
    }
}

public struct melee_attack : IComponentData{
    public float attack_rate;
    public float attack_range;
    public float damage;
    public bool can_attack;
    public float timer;
    public attack_type attack_type;

    public melee_attack(float attack_range, float attack_rate, attack_type attack_type, float damage){
        this.attack_range=attack_range;
        this.attack_rate = attack_rate;
        this.attack_type = attack_type;
        this.damage = damage;
        can_attack=true;
        timer=0;

    }

    public void reset_can_attack(){
        can_attack=false;
    }
}