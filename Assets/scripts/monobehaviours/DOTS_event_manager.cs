using System;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

public class DOTS_event_manager : MonoBehaviour
{
    public static DOTS_event_manager instance {get;private set;}
    public Action<Entity> on_barrack_unit_queue_changed;
    private void Awake(){
        instance=this;
    }

    public void trigger_on_barrack_unit_queue_changed_event(NativeList<Entity> entities){
        foreach (Entity entity in entities){
            on_barrack_unit_queue_changed?.Invoke(entity);
        }
    }
}
