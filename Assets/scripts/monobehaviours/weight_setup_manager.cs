using UnityEngine;

public class weight_setup_manager : MonoBehaviour
{
    private void Awake(){
        GetComponent<Rigidbody>().mass *= GetComponent<unit_mover_auth>().unit_weight_multiplier;
    }
}
