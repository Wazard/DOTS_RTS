using System;
using System.Threading.Tasks;
using UnityEngine;

public class unit_selection_region : MonoBehaviour
{
    [SerializeField] private RectTransform selection_area_transform;
    [SerializeField] private Canvas canvas;

    private void Start()
    {
        TrySubscribeEvents();
        selection_area_transform.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (selection_area_transform.gameObject.activeSelf)
            update_visual();
    }

    private async void TrySubscribeEvents()
    {
        float time_awaited = 0;
        while (unit_selection_manager.Instance == null)
        {
            await Task.Delay(10);
            time_awaited+=10;
            if(time_awaited>=500)
                return;
        }
        unit_selection_manager.Instance.OnSelectionAreaStart += selection_start;
        unit_selection_manager.Instance.OnSelectionAreaStop += selection_stop;
    }

    private void selection_start()
    {
        selection_area_transform.gameObject.SetActive(true);
        update_visual();
    }

    private void selection_stop()
    {
        selection_area_transform.gameObject.SetActive(false);
    }

    private void update_visual()
    {
        Rect selection_area_rect; 
        if(!unit_selection_manager.Instance.TryGetSelectionAreaRect(out selection_area_rect)){
            selection_area_rect = new Rect(0,0,0,0);
        }
        float canvas_scale = canvas.transform.localScale.x;
        selection_area_transform.anchoredPosition = new Vector2(selection_area_rect.x, selection_area_rect.y) / canvas_scale;
        selection_area_transform.sizeDelta = new Vector2(selection_area_rect.width, selection_area_rect.height) / canvas_scale;
    }
}
