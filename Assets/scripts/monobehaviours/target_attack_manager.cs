using System;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;
using UnityEngine.InputSystem;

public class target_attack_manager : MonoBehaviour
{
    private EntityManager entityManager;
    private EntityQuery entity_query;
    private NativeArray<Entity> entity_array;
    private Camera main_camera;
    private uint hit_layer =CollisionLayer.BUILDING_LAYER | CollisionLayer.UNIT_LAYER;

    InputSystem_Actions inputAction;
    void Start()
    {
        entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        main_camera = Camera.main;

        inputAction = new InputSystem_Actions();
        inputAction.Enable();
        inputAction.Mouse.rightClick.performed += right_click_performed;
        inputAction.Player.Attack.performed += ctx => set_curr_attack_state(attack_state.nearest);
        inputAction.Mouse.leftClick.performed += left_click_performed;

        inputAction.Mouse.leftClick.canceled += on_left_click_canceled;

        inputAction.Mouse.leftClick.canceled += dispose_memory;
        inputAction.Mouse.rightClick.canceled += dispose_memory;
    }

    private void left_click_performed(InputAction.CallbackContext ctx)
    {
        if(curr_attack_state() == attack_state.selected)
            return;

        populate_entity_array();
        set_components_enabled<find_target>(entity_array,true);
        set_components_enabled<target_override>(entity_array,false);
    }

    private void on_left_click_canceled(InputAction.CallbackContext ctx){
        set_curr_attack_state(attack_state.selected);
    }

    private void right_click_performed(InputAction.CallbackContext ctx)
    {
        populate_entity_array();

        set_components_enabled<find_target>(entity_array,false);
        set_components_enabled<target_override>(entity_array,true);

        set_curr_attack_state(attack_state.selected);

        Unity.Physics.RaycastHit raycast_hit;

        if(!utility_functions.cast_raycast_hit_layer(hit_layer,entityManager, main_camera, Mouse.current.position.ReadValue(), out raycast_hit))
            return;

        if(!entityManager.HasComponent<shootable>(raycast_hit.Entity))
            return;
        if(!entityManager.IsComponentEnabled<shootable>(raycast_hit.Entity))
            return;

        faction faction = entityManager.GetComponentData<faction>(raycast_hit.Entity);
        if(faction.unit_faction == player_faction.instance.playing_faction)
            return;

        set_components_enabled<move_override>(entity_array,false);

        var target_array = entity_query.ToComponentDataArray<target_override>(Allocator.Temp);
        for(int i=0;i<target_array.Length;i++)
        {
            target_override target_override = target_array[i];
            target_override.target_entity = raycast_hit.Entity;
            entityManager.SetComponentData(entity_array[i],target_override);
        }
    }

    private void populate_entity_array(){
        entity_query = new EntityQueryBuilder(Allocator.Persistent).WithAll<is_selected, target>().WithPresent<target_override>().Build(entityManager);
        entity_array = entity_query.ToEntityArray(Allocator.Persistent);
    }

    private void dispose_memory(InputAction.CallbackContext _ctx){
        if(entity_array.IsCreated)
            entity_query.Dispose();
        if(entity_array.IsCreated)
            entity_array.Dispose();
    }

    private void set_components_enabled<T>(NativeArray<Entity> entities, bool value) where T : IComponentData, IEnableableComponent
    {
        foreach (Entity entity in entities)
        {
            if (!entityManager.HasComponent<T>(entity))
                continue;

            entityManager.SetComponentEnabled<T>(entity, value);
        }
    }

    private void set_curr_attack_state(attack_state attack_State){
        game_asset_manager.curr_attack_state = attack_State;
    }

    private attack_state curr_attack_state(){
        return game_asset_manager.curr_attack_state;
    }
}
