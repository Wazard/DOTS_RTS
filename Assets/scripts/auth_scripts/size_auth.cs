using Unity.Entities;
using UnityEngine;

public class size_auth : MonoBehaviour
{
    public float entity_size;
    public bool show_boundaries = false;

    private void OnDrawGizmos()
    {
        if(!show_boundaries)
            return;
        Gizmos.color = Color.green; // Optional: Set the color of the cube
        Vector3 size = new Vector3(entity_size, entity_size, entity_size);
        Gizmos.DrawCube(new Vector3(transform.position.x,transform.position.y+entity_size/2,transform.position.z), size);
    }
}


class size_authBaker : Baker<size_auth>
{
    public override void Bake(size_auth authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.None);
        AddComponent(entity, new size(authoring.entity_size));
    }
}

public struct size: IComponentData{
    public float entity_size;
    public size(float entity_size){
        this.entity_size = entity_size;
    }
}