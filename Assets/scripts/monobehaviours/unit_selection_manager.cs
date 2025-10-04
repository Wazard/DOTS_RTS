using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Entities;
using Unity.Collections;
using System;
using Unity.Transforms;
using UnityEngine.EventSystems;

public class unit_selection_manager : MonoBehaviour
{
    public static unit_selection_manager Instance { get; private set; }
    public event Action OnSelectionAreaStart;
    public event Action OnSelectionAreaStop;
    public event Action OnSelectedEntitiesChanged;

    [SerializeField] private float multipleSelectionSizeMinimum = 45f;

    private InputSystem_Actions inputAction;
    private Vector2 selectionStartMousePosition;
    private Camera mainCamera;
    private EntityManager entityManager;
    private selection_state curr_selection_State = selection_state.lose;
    private bool is_mouse_over_UI = false;

    private void Awake()
    {
        if(Instance==null) 
            Instance=this;
        else 
            Destroy(gameObject);
        mainCamera = Camera.main;
        entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        inputAction = new InputSystem_Actions();
        inputAction.Enable();

        inputAction.Mouse.leftClick.performed += OnLeftClickPerformed;
        inputAction.Mouse.leftClick.canceled += OnLeftClickCanceled;
        inputAction.Selection.Keep.performed += OnSelectionKeepPerformed;
        inputAction.Selection.Keep.canceled += OnSelectionKeepCanceled;
    }
    private void OnSelectionKeepPerformed(InputAction.CallbackContext context)
    {
        curr_selection_State = selection_state.keep;
    }

    private void OnSelectionKeepCanceled(InputAction.CallbackContext context)
    {
        curr_selection_State = selection_state.lose;
    }


    private void OnLeftClickPerformed(InputAction.CallbackContext ctx)
    {
        if(!building_placement_manager.instance.get_active_building_typeSO().is_none())
            return;
        if(EventSystem.current.IsPointerOverGameObject()){
            is_mouse_over_UI = true;
            return;
        }
        is_mouse_over_UI = false;

        selectionStartMousePosition = Mouse.current.position.ReadValue();
        OnSelectionAreaStart?.Invoke();
    }

    private void OnLeftClickCanceled(InputAction.CallbackContext context)
    {
        if(!building_placement_manager.instance.get_active_building_typeSO().is_none())
            return;

        if(is_mouse_over_UI)
            return;

        Rect selectionAreaRect; 
        TryGetSelectionAreaRect(out selectionAreaRect);

        if(curr_selection_State == selection_state.lose)
            ClearSelection();

        if (IsSingleSelection())
            SingleSelection();
        else
            MultipleSelection(selectionAreaRect);

        OnSelectionAreaStop?.Invoke();
    }

    private void ClearSelection()
    {
        var entityQuery = new EntityQueryBuilder(Allocator.Temp).WithAll<is_selected>().Build(entityManager);
        NativeArray<Entity> entities = entityQuery.ToEntityArray(Allocator.Temp);
        NativeArray<is_selected> is_selectedArray = entityQuery.ToComponentDataArray<is_selected>(Allocator.Temp);
        for (int i = 0; i < entities.Length; i++)
        {
            entityManager.SetComponentEnabled<is_selected>(entities[i], false);
            is_selected selected = is_selectedArray[i];
            selected.on_selected_canceled = true;
            entityManager.SetComponentData(entities[i], selected);
        }
    }

    private void MultipleSelection(Rect selectionAreaRect)
    {
        var entityQuery = new EntityQueryBuilder(Allocator.Temp).WithAll<LocalTransform, faction>().WithPresent<is_selected>().Build(entityManager);
        NativeArray<Entity> entities = entityQuery.ToEntityArray(Allocator.Temp);

        NativeArray<is_selected> is_selectedArray = entityQuery.ToComponentDataArray<is_selected>(Allocator.Temp);
        NativeArray<LocalTransform> LocalTransforms = entityQuery.ToComponentDataArray<LocalTransform>(Allocator.Temp);

        for (int i = 0; i < LocalTransforms.Length; i++)
        {
            LocalTransform unitLocalTransform = LocalTransforms[i];
            Vector2 unitCameraPosition = mainCamera.WorldToScreenPoint(unitLocalTransform.Position);
            if (!selectionAreaRect.Contains(unitCameraPosition))
                continue;

            if(!entityManager.HasComponent<unit>(entities[i]))
                continue;

            faction entity_faction = entityManager.GetComponentData<faction>(entities[i]);
            if (entity_faction.unit_faction != player_faction.instance.playing_faction)
                continue;

            entityManager.SetComponentEnabled<is_selected>(entities[i], true);
            is_selected selected = is_selectedArray[i];
            selected.on_selected_performed = true;
            entityManager.SetComponentData(entities[i], selected);
        }

        OnSelectedEntitiesChanged?.Invoke();
    }

    private void SingleSelection()
    {
        uint collisionLayer = CollisionLayer.BUILDING_LAYER | CollisionLayer.UNIT_LAYER;
        if (utility_functions.cast_raycast_hit_layer(collisionLayer, entityManager, mainCamera, Mouse.current.position.ReadValue(), out Unity.Physics.RaycastHit raycastHit))
        {
            if (!entityManager.HasComponent<is_selected>(raycastHit.Entity))
                return;

            faction faction = entityManager.GetComponentData<faction>(raycastHit.Entity);
            if (faction.unit_faction != player_faction.instance.playing_faction)
                return;

            entityManager.SetComponentEnabled<is_selected>(raycastHit.Entity, true);
            is_selected selected = entityManager.GetComponentData<is_selected>(raycastHit.Entity);
            selected.on_selected_performed = true;
            entityManager.SetComponentData(raycastHit.Entity, selected);
        }
        OnSelectedEntitiesChanged?.Invoke();
    }

    private bool IsSingleSelection()
    {
        Rect selectionAreaRect;
            TryGetSelectionAreaRect(out selectionAreaRect);
        float selectionAreaSize = selectionAreaRect.width + selectionAreaRect.height;
        return selectionAreaSize < multipleSelectionSizeMinimum;
    }

    public bool TryGetSelectionAreaRect(out Rect rect)
    {
        float mouse_offset = 2f;
        Vector2 selectionEndMousePosition = Mouse.current.position.ReadValue();

        Vector2 bottomLeftCorner = new Vector2(Mathf.Min(selectionStartMousePosition.x, selectionEndMousePosition.x), Mathf.Min(selectionStartMousePosition.y, selectionEndMousePosition.y));
        Vector2 upperRightCorner = new Vector2(Mathf.Max(selectionStartMousePosition.x, selectionEndMousePosition.x), Mathf.Max(selectionStartMousePosition.y, selectionEndMousePosition.y));
        rect = new Rect(bottomLeftCorner.x + mouse_offset, bottomLeftCorner.y + mouse_offset, upperRightCorner.x - bottomLeftCorner.x - mouse_offset, upperRightCorner.y - bottomLeftCorner.y - mouse_offset);

        return rect.width + rect.height > multipleSelectionSizeMinimum;
    }
}
