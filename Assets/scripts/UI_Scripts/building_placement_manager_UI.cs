using UnityEngine;

public class building_placement_manager_UI : MonoBehaviour
{
    [SerializeField] RectTransform building_container;
    [SerializeField] RectTransform building_template;
    [SerializeField] building_list_SO building_List_SO;
    private void Awake(){
        building_template.gameObject.SetActive(false);

        foreach (building_type_SO building_Type_SO in building_List_SO.building_Type_SOs){
            if(!building_Type_SO.show_in_placement_UI)
                continue;
            
            RectTransform building_rect_transform = Instantiate(building_template, building_container);
            building_rect_transform.gameObject.SetActive(true);

            building_placement_manager_UI_button_single button_Single =
                building_rect_transform.GetComponent<building_placement_manager_UI_button_single>();

            button_Single.setup(building_Type_SO);
        }
    }
}
