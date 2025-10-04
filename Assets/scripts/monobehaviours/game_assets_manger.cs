using UnityEngine;

public class game_asset_manager : MonoBehaviour
{
    public static game_asset_manager instance;
    private void Awake(){
        instance = this;
    }
    public static readonly int _DEFAULT_SPAWN_VALUE = 1000;
    public static readonly float health_bar_lag_delay = .4f;
    public static attack_state curr_attack_state = attack_state.selected;
    public unit_list_SO unit_List_SO;
    public building_list_SO building_List_SO;

}
