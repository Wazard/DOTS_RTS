using UnityEngine;
using Unity.Entities;
using Unity.Mathematics;

//AUTHORING-COMPONENT

public class is_selected_auth : MonoBehaviour
{
    public GameObject selected_visual;
    public float selected_visual_scale;
    public class is_selected_baker : Baker<is_selected_auth>
    {
        public override void Bake(is_selected_auth authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity,new is_selected{
                selected_visual_entity = GetEntity(authoring.selected_visual, TransformUsageFlags.Dynamic),
                selected_visual_scale = authoring.selected_visual_scale,
            });
            SetComponentEnabled<is_selected>(entity, false);
        }
    }
}

//DOTS-SCRIPT

public struct is_selected : IComponentData, IEnableableComponent
{
    public Entity selected_visual_entity;
    public float selected_visual_scale;

    public bool on_selected_performed;
    public bool on_selected_canceled;
}