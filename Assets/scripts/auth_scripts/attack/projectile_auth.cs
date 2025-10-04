using Unity.Entities;
using Unity.Physics;
using Unity.Mathematics;
using UnityEngine;

class projectile_auth : MonoBehaviour
{
    public float projectile_speed;
    public float projectile_damage;
    public int penetration;
    public float3 box_size;

    // Draw the gizmo in the editor
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, new Vector3(box_size.x, box_size.y, box_size.z));
    }
}

class projectile_auth_baker : Baker<projectile_auth>
{
    public override void Bake(projectile_auth authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity, new projectile(authoring.projectile_speed,authoring.projectile_damage,authoring.penetration, authoring.box_size));
    }
}

public struct projectile : IComponentData
{
    public float speed;
    public float damage;
    public float destroy_distance;
    public int penetration;
    public float3 box_size;

    public projectile(float speed, float damage, int penetration, float3 box_size)
    {
        destroy_distance = .2f;
        this.damage = damage;
        this.speed = speed;
        this.penetration = penetration;
        this.box_size = box_size;
    }

    // Calculate the AABB for the projectile
    public Aabb calculate_aabb(float3 position)
    {
        float3 half_extents = box_size / 2; // Using box_size for AABB
        return new Aabb
        {
            Min = position - half_extents,
            Max = position + half_extents
        };
    }

    // Get the collision filter for the projectile
    public CollisionFilter get_collision_filter()
    {
        return new CollisionFilter
        {
            BelongsTo = CollisionLayer.PROJECTILE_LAYER,
            CollidesWith = CollisionLayer.UNIT_LAYER | CollisionLayer.BUILDING_LAYER,
            GroupIndex = 0
        };
    }
}
