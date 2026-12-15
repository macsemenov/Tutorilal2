using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class GardenManager : MonoBehaviour
{
    public Camera gardenCamera;
    public LayerMask plotLayer;
    public ResourceManager resources;
    public Plant selectedPlant;
    private GardenPlot hovered;

    // Вызывается кнопками на Canvas.
    public void SelectPlant(Plant plant)
    {
        selectedPlant = plant;
        resources.ui.ShowMessage(plant.hint);
    }

    void Update()
    {
        if (Mouse.current == null || resources.trees == 5) return;
        GardenPlot plot = FindPlot();

        if (hovered != plot)
        {
            if (hovered != null) hovered.highlight.SetActive(false);
            hovered = plot;
            if (hovered != null) hovered.highlight.SetActive(true);
        }

        if (plot == null || !Mouse.current.leftButton.wasPressedThisFrame) return;

        if (plot.crop == null)
            plot.Sow(selectedPlant);
        else
            plot.Harvest();
    }

    GardenPlot FindPlot()
    {
        if (EventSystem.current.IsPointerOverGameObject()) return null;

        Vector2 mouse = Mouse.current.position.ReadValue();
        Ray ray = gardenCamera.ScreenPointToRay(mouse);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 100, plotLayer, QueryTriggerInteraction.Collide))
            return hit.collider.GetComponent<GardenPlot>();

        return null;
    }

    public void Restart()
    {
        SceneManager.LoadScene("GardenManager");
    }
}
