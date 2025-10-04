using System;
using System.Collections.Generic;
using TMPro;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;
using UnityEngine.UI;

public class building_barrack_UI : MonoBehaviour
{
    [SerializeField] private List<unit_button> training_unit_buttons;
    private List<Entity> building_barrack_entities = new List<Entity>();
    [SerializeField] private TextMeshProUGUI counter;
    [SerializeField] private Sprite barrack_image;
    [SerializeField] private Image picture_holder;
    [SerializeField] private Image progress_bar_image;
    [SerializeField] private RectTransform unit_queue_container;
    [SerializeField] private RectTransform unit_queue_template;
    private EntityManager entityManager;

    private void Start(){
        entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        unit_selection_manager.Instance.OnSelectedEntitiesChanged += on_selected_entities_changed;
        DOTS_event_manager.instance.on_barrack_unit_queue_changed += on_unit_queue_changed;
        hide();
    }

    private void on_unit_queue_changed(Entity entity)
    {
        if(building_barrack_entities.Count > building_barrack_auth.entity_count || building_barrack_entities.Count == 0)
            return;
        if(entity == building_barrack_entities[0])
            update_unit_queue_visual(entity);
    }

    private void Update(){
        update_progress_bar();
    }

    private void on_selected_entities_changed()
    {
        building_barrack_entities.Clear();

        foreach(unit_button button in training_unit_buttons)
            button.button.onClick.RemoveAllListeners();

        EntityQuery entityQuery = new EntityQueryBuilder(Allocator.Temp).WithAll<is_selected,building_barrack>().Build(entityManager);

        NativeArray<Entity> entity_array = entityQuery.ToEntityArray(Allocator.Temp);

        if(entity_array.Length>0){

            foreach(unit_button button in training_unit_buttons)
                foreach(Entity entity in entity_array){
                    building_barrack_entities.Add(entity);
                    button.button.onClick.AddListener(() => {
                        entityManager.SetComponentData(entity, new building_barrack_unit_enqueue{
                            unit_type = button.unit_Type_SO.unit_Type
                        });
                        entityManager.SetComponentEnabled<building_barrack_unit_enqueue>(entity,true);
                    });
                }

            show();

        }else
            hide();

        if(entity_array.Length > 1){
            counter.text = $"x {entity_array.Length}";
        }
        else{
            counter.text = "";
            if(entity_array.Length == 1)
                update_unit_queue_visual(building_barrack_entities[0]);
        }
    }

    private void update_progress_bar(){
        if(building_barrack_entities.Count==0){
            progress_bar_image.fillAmount = 0f;
            return;
        }
        if(building_barrack_entities.Count >1*building_barrack_auth.entity_count){
            progress_bar_image.fillAmount = 0f;
            return;
        }
        building_barrack selected_barrack = entityManager.GetComponentData<building_barrack>(building_barrack_entities[0]);

        if(selected_barrack.active_unit_Type == unit_type.None){
            progress_bar_image.fillAmount = 0f;
        }else{
            progress_bar_image.fillAmount = selected_barrack.timer / selected_barrack.timer_max;
        }
    }

    private void update_unit_queue_visual(Entity entity){
        foreach(Transform child in unit_queue_container)
            if(child != unit_queue_template)
                Destroy(child.gameObject);

        if(building_barrack_entities.Count==0){
            return;
        }
        if(building_barrack_entities.Count >1*building_barrack_auth.entity_count){
            return;
        }

        DynamicBuffer<spawn_unit_type_buffer> spawn_Unit_Type_Buffer = 
            entityManager.GetBuffer<spawn_unit_type_buffer>(entity, true);

        foreach(spawn_unit_type_buffer queued_unit in spawn_Unit_Type_Buffer){
            RectTransform unit_queue_rect_transform = Instantiate(unit_queue_template, unit_queue_container);
            unit_queue_rect_transform.gameObject.SetActive(true);

            unit_type_SO unit_Type_SO = game_asset_manager.instance.unit_List_SO.GetUnit_Type_SO(queued_unit.unit_Type);
            unit_queue_rect_transform.GetComponent<Image>().sprite = unit_Type_SO.sprite;
        }
    }

    private void hide()
    {
        gameObject.SetActive(false);
        picture_holder.sprite = null;
        picture_holder.color = new Color(0,0,0,0);
        unit_queue_template.gameObject.SetActive(false);
    }
    private void show()
    {
        gameObject.SetActive(true);
        picture_holder.sprite = barrack_image;
        picture_holder.color = Color.white;
    }
}

