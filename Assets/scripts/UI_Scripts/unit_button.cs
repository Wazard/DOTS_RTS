using UnityEngine;
using UnityEngine.UI;

public class unit_button : MonoBehaviour
{
    public unit_type_SO unit_Type_SO;
    public Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }
}
