using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu()]
public class building_list_SO : ScriptableObject
{
    public List<building_type_SO> building_Type_SOs;
    public building_type_SO get_none(){
        return building_Type_SOs[0];
    }


    public building_type_SO Getbuilding_Type_SO(building_type_SO.building_type building_Type){
        foreach(building_type_SO building_Type_SO in building_Type_SOs)
            if(building_Type_SO.building_Type == building_Type)
                return building_Type_SO;
        return null;
    }

}
