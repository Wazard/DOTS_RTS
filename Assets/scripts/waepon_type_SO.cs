using UnityEngine;

[CreateAssetMenu()]
public class weapon_SO : ScriptableObject
{
    public enum weapon_type{
        bow,
        longbow,
        crossbow,
        musket_pistol,
        musket_rifle,
        revolver,
        staff,
        shaman_staff,
        throwing_axe,
        sword,
        crystal_sword,
        double_crystal_sword,
        sabre,
        spear,
        naginata
    }

    public weapon_type weapon_Type;
    public float damage_multiplier = 1;
    public float attack_rate;
    public float attack_range;
    public float bulls_eye_range;
    public float max_range_spread;
}
