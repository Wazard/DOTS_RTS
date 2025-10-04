using UnityEngine;
using UnityEngine.UI;

public class building_placement_manager_UI_button_single : MonoBehaviour
{
    [SerializeField] private Image icon_image;
    private building_type_SO building_Type_SO;
    public void setup(building_type_SO building_Type_SO){
        this.building_Type_SO = building_Type_SO;

        GetComponent<Button>().onClick.AddListener(()=>{
            building_placement_manager.instance.set_active_building_typeSO(building_Type_SO);
        });

        icon_image.sprite = building_Type_SO.sprite;
    }
}
