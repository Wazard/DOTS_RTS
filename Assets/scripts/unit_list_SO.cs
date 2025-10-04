using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu()]
public class unit_list_SO : ScriptableObject
{
    public List<unit_type_SO> unit_Type_SOs;

    public unit_type_SO GetUnit_Type_SO(unit_type unit_Type){
        foreach(unit_type_SO unit_Type_SO in unit_Type_SOs)
            if(unit_Type_SO.unit_Type == unit_Type)
                return unit_Type_SO;
        return null;
    }
}
