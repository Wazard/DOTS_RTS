using UnityEngine;
using UnityEngine.InputSystem;

public class mouse_world_position_manager : MonoBehaviour
{
    private Camera main_camera;
    private Vector3 mouse_position;
    public LayerMask layer_mask;
    public static mouse_world_position_manager instance{get;private set;}

    private void Awake(){
        instance = this;
        main_camera = Camera.main;
    }

    public Vector3 get_position(){
        Ray mouse_camera_ray = main_camera.ScreenPointToRay(Mouse.current.position.ReadValue());
        if(Physics.Raycast(mouse_camera_ray,out RaycastHit hit))
            mouse_position = hit.point;
        return mouse_position;
    }

}
