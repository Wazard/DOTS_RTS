using System;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class building_placement_manager : MonoBehaviour
{
    public static building_placement_manager instance {get;private set;}
    public event EventHandler on_active_building_type_changed;

    private Transform ghots_transform;

    [SerializeField] private building_type_SO active_building_type_SO;
    [SerializeField] private UnityEngine.Material ghost_material;
    InputSystem_Actions inputAction;
    EntityManager entityManager;

    private void Awake(){
        instance = this;

        inputAction = new InputSystem_Actions();
        inputAction.Enable();
        inputAction.Mouse.leftClick.performed += on_left_mouse_performed;
        inputAction.Mouse.rightClick.performed += on_right_mouse_performed;

        entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
    }

    private void Update(){
        if(ghots_transform != null)
            ghots_transform.position = mouse_world_position_manager.instance.get_position();
    }

    private void on_right_mouse_performed(InputAction.CallbackContext context)
    {
        set_active_building_typeSO(game_asset_manager.instance.building_List_SO.get_none());
    }

    private void on_left_mouse_performed(InputAction.CallbackContext context)
    {
        if(EventSystem.current.IsPointerOverGameObject())
            return;

        if(active_building_type_SO.is_none())
            return;
        
        float3 mouse_world_position = mouse_world_position_manager.instance.get_position();

        if(!can_place_building(mouse_world_position))
            return;

        EntityQuery entityQuery = entityManager.CreateEntityQuery(typeof(entities_references));
        
        entities_references entities_References = entityQuery.GetSingleton<entities_references>();
        Entity instantiated_entity = entityManager.Instantiate(active_building_type_SO.get_prefab_entity(entities_References));

        entityManager.SetComponentData(instantiated_entity, LocalTransform.FromPosition(mouse_world_position));
    }

    private bool can_place_building(float3 mouse_world_position){

        EntityQuery entityQuery = entityManager.CreateEntityQuery(typeof(PhysicsWorldSingleton));
        PhysicsWorldSingleton physicsWorldSingleton = entityQuery.GetSingleton<PhysicsWorldSingleton>();
        CollisionWorld collisionWorld = physicsWorldSingleton.CollisionWorld;
        CollisionFilter collisionFilter = new CollisionFilter{
            BelongsTo = ~0u,
            CollidesWith = CollisionLayer.BUILDING_LAYER,
            GroupIndex = 0,
        };

        UnityEngine.BoxCollider collider = active_building_type_SO.prefab.GetComponent<shootable_auth>().hit_target_point.transform.GetComponent<UnityEngine.BoxCollider>();
        float bonus_extent = .7f;
        NativeList<DistanceHit> distanceHits = new NativeList<DistanceHit>(Allocator.Temp);
        if(collisionWorld.OverlapBox(mouse_world_position, quaternion.identity, collider.size*bonus_extent, ref distanceHits, collisionFilter))
            return false;
        return true;
    }

    public building_type_SO get_active_building_typeSO(){
        return active_building_type_SO;
    }

    public void set_active_building_typeSO(building_type_SO building_Type_SO){
        this.active_building_type_SO = building_Type_SO;

        if(ghots_transform!=null){
            Destroy(ghots_transform.gameObject);
        }

        if(!building_Type_SO.is_none()){
            ghots_transform = Instantiate(building_Type_SO.visual_ghost_prefab);
            foreach(MeshRenderer meshRenderer in ghots_transform.GetComponentsInChildren<MeshRenderer>())
                meshRenderer.material = ghost_material;
        }

        on_active_building_type_changed?.Invoke(this, EventArgs.Empty);
    }
}
