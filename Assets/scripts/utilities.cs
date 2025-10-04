using System.Threading.Tasks;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using UnityEngine;

public enum unit_role{
    worker,
    infantry,
    cavalry,
    light_tank,
    medium_tank,
    heavy_tank,
    support,
}

public enum faction_type{
    adventure,
    samurai,
    fantasy,
    dungeon,
    pirate
}

public enum attack_state{
    nearest,
    selected,
}

public enum attack_type{
    normal,
    armor_piercing,
    fiery,
    poisonus
}

public enum selection_state{
    lose,
    keep
}

public enum unit_state{
    idling,
    patroll,
    moving,
    in_combat,
}

public enum unit_type{
    None,
    adventure_knight_archer,
    adventure_viking_armoured_swordsman,
    adventure_viking_axeman,
    adventure_viking_axethrower,
    adventure_viking_hammerer,
    adventure_viking_shieldmaiden,
    adventure_warrior_swordsman
}

public enum entity_type{
    None,
    Unit,
    Structure
}

public class CollisionLayer{
    public const uint UNIT_LAYER = 1u<<6;
    public const uint BUILDING_LAYER = 1u<<7;
    public const uint PROJECTILE_LAYER = 1u<<8;
}

public class utility_functions{
    public static bool cast_raycast_hit_layer(uint layer,EntityManager entityManager,Camera camera, Vector3 position, out Unity.Physics.RaycastHit raycastHit){

        EntityQuery entityQuery = entityManager.CreateEntityQuery(typeof(PhysicsWorldSingleton));
        PhysicsWorldSingleton physicsWorldSingleton = entityQuery.GetSingleton<PhysicsWorldSingleton>();
        CollisionWorld collisionWorld = physicsWorldSingleton.CollisionWorld;

        UnityEngine.Ray camera_ray = camera.ScreenPointToRay(position); 

        RaycastInput raycastInput = new RaycastInput{
            Start = camera_ray.GetPoint(0f),
            End = camera_ray.GetPoint(1000f),
            Filter = new CollisionFilter{
                BelongsTo = ~0u,
                CollidesWith = layer,
                GroupIndex = 0,
            }
        };
        bool condition = collisionWorld.CastRay(raycastInput, out raycastHit);
        return condition;
    }
}
