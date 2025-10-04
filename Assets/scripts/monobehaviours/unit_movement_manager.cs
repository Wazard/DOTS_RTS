using UnityEngine;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Collections;
using UnityEngine.InputSystem;
using Unity.Transforms;

public class unit_movement_manager : MonoBehaviour
{
    private EntityManager entityManager;
    private Camera mainCamera;
    private InputSystem_Actions inputAction;
    private uint hit_layer =CollisionLayer.BUILDING_LAYER | CollisionLayer.UNIT_LAYER;

    private void Awake()
    {
        entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        mainCamera = Camera.main;
        inputAction = new InputSystem_Actions();
        inputAction.Enable();
        inputAction.Mouse.rightClick.performed += OnRightClickPerformed;
        inputAction.Mouse.leftClick.performed += OnLeftClickPerformed;
    }

    private void OnRightClickPerformed(InputAction.CallbackContext context)
    {
        if(!building_placement_manager.instance.get_active_building_typeSO().is_none())
            return;

        Vector3 mouseStartPosition = mouse_world_position_manager.instance.get_position();
        var movingEntityQuery = new EntityQueryBuilder(Allocator.Temp)
        .WithAll<is_selected, target>()
        .WithPresent<move_override>()
        .Build(entityManager);

        var unit_move_override_Array = movingEntityQuery.ToComponentDataArray<move_override>(Allocator.Temp);
        NativeArray<float3> movePositionArray = GenerateMovePositionArray(mouseStartPosition, unit_move_override_Array.Length);

        if (utility_functions.cast_raycast_hit_layer(hit_layer, entityManager, mainCamera, mouse_world_position_manager.instance.get_position(), out Unity.Physics.RaycastHit raycastHit))
        {
            if(!entityManager.HasComponent<faction>(raycastHit.Entity))
                return;

            faction raycast_hit_entity_faction = entityManager.GetComponentData<faction>(raycastHit.Entity);
            if(raycast_hit_entity_faction.unit_faction != player_faction.instance.playing_faction)
                return;
        }

        UpdateUnitmove_overrides(ref movingEntityQuery, ref unit_move_override_Array, movePositionArray);
        ResetTarget(ref movingEntityQuery);

        var barracks_entity_query = new EntityQueryBuilder(Allocator.Temp)
        .WithAll<is_selected, building_barrack, LocalTransform>()
        .Build(entityManager);

        update_barracks_spawn_positions(ref barracks_entity_query, mouse_world_position_manager.instance.get_position());
    }

    private void OnLeftClickPerformed(InputAction.CallbackContext ctx)
    {
        if(!building_placement_manager.instance.get_active_building_typeSO().is_none())
            return;

        if(game_asset_manager.curr_attack_state==attack_state.selected)
            return;

        Vector3 mouseEndPosition = mouse_world_position_manager.instance.get_position();
        var movingEntityQuery = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<is_selected,unit_mover>()
            .Build(entityManager);

        var unit_move_override_array = movingEntityQuery.ToComponentDataArray<unit_mover>(Allocator.Temp);
        NativeArray<float3> move_position_array = GenerateMovePositionArray(mouseEndPosition, unit_move_override_array.Length);

        if(utility_functions.cast_raycast_hit_layer(hit_layer,entityManager,mainCamera, Mouse.current.position.ReadValue(),out Unity.Physics.RaycastHit raycastHit))
            return;

        update_unit_movers(ref movingEntityQuery,ref unit_move_override_array, move_position_array);

    }

    private void UpdateUnitmove_overrides(ref EntityQuery movingEntityQuery, ref NativeArray<move_override> unitmove_overrideArray, NativeArray<float3> positionArray)
    {
        var unitEntityArray = movingEntityQuery.ToEntityArray(Allocator.Temp);
        for (int i = 0; i < unitmove_overrideArray.Length; i++)
        {
            move_override unitmove_override = unitmove_overrideArray[i];
            unitmove_override.override_position = positionArray[i];
            unitmove_overrideArray[i] = unitmove_override;
            entityManager.SetComponentEnabled<move_override>(unitEntityArray[i], true);
        }
        movingEntityQuery.CopyFromComponentDataArray(unitmove_overrideArray);
    }

    private void update_unit_movers(ref EntityQuery movingEntityQuery,ref NativeArray<unit_mover> unit_mover_array, NativeArray<float3> position_array) { 

        var unit_entity_array = movingEntityQuery.ToEntityArray(Allocator.Temp);

        for (int i = 0; i < unit_mover_array.Length; i++) { 
            unit_mover unit_mover = unit_mover_array[i]; 
            unit_mover.set_target_position(position_array[i]);
            unit_mover_array[i] = unit_mover;

            entityManager.SetComponentEnabled<move_override>(unit_entity_array[i],false);
        }

        movingEntityQuery.CopyFromComponentDataArray(unit_mover_array);
    }

    private void ResetTarget(ref EntityQuery movingEntityQuery)
    {
        var targets = movingEntityQuery.ToComponentDataArray<target>(Allocator.Temp);
        for (int i = 0; i < targets.Length; i++)
        {
            target unit_target = targets[i];
            unit_target.forcefull_reset = true;
            targets[i] = unit_target;
        }
        movingEntityQuery.CopyFromComponentDataArray(targets);
    }

    private NativeArray<float3> GenerateMovePositionArray(float3 targetPosition, int positionCount)
    {
        NativeArray<float3> positions = new NativeArray<float3>(positionCount, Allocator.Temp);
        if (positionCount == 0)
            return positions;

        positions[0] = targetPosition;
        if (positionCount == 1)
            return positions;

        float ringSize = 2.5f;
        int currentRingIndex = 0;
        int positionIndex = 1;
        float gapBetweenPositions = 3.3f;
        while (positionIndex < positionCount)
        {
            float radius = ringSize + (currentRingIndex * ringSize);
            float ringCircumference = math.PI * radius * 2;
            float chunkNumber = ringCircumference / gapBetweenPositions;
            int ringPositionCount = (int)math.floor(chunkNumber);
            ringPositionCount = math.min(ringPositionCount, positionCount - positionIndex);
            float3 ringStartPosition = new float3(radius, 0, 0);
            for (int i = 0; i < ringPositionCount; i++)
            {
                float angle = i * (math.PI2 / ringPositionCount);
                float3 ringRotationOffset = math.rotate(quaternion.RotateY(angle), ringStartPosition);
                float3 ringPosition = targetPosition + ringRotationOffset;
                positions[positionIndex] = ringPosition;
                positionIndex++;
                if (positionIndex >= positionCount)
                    break;
            }
            currentRingIndex++;
        }
        return positions;
    }

    private void update_barracks_spawn_positions(ref EntityQuery barracks_entity_query, float3 new_position){

        NativeArray<building_barrack> building_Barracks = barracks_entity_query.ToComponentDataArray<building_barrack>(Allocator.Temp);
        //NativeArray<LocalTransform> building_barrack_LocalTransforms = barracks_entity_query.ToComponentDataArray<LocalTransform>(Allocator.Temp);
        for (int i = 0; i < building_Barracks.Length; i++)
        {
            building_barrack building_Barrack = building_Barracks[i];
            building_Barrack.entity_spawn_destination = new_position;
            building_Barracks[i] = building_Barrack;
        }
        barracks_entity_query.CopyFromComponentDataArray(building_Barracks);
    }
}
