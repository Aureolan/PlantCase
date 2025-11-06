using UnityEngine;

public class SeedManager : MonoBehaviour
{
    public static SeedManager Instance;
    private string currentSeedType;
    private GameObject dragIcon;

    public GameObject seedIconPrefab; // Sprite'ý gösterecek objenin prefab'ý

    private void Awake()
    {
        Instance = this;
    }

    public void StartDragging(string seedType, Sprite icon)
    {
        currentSeedType = seedType;
        dragIcon = Instantiate(seedIconPrefab);
        dragIcon.GetComponent<SpriteRenderer>().sprite = icon;
    }

    private void Update()
    {
        if (dragIcon != null)
        {
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = 10; // select distance = 10 units from the camera
            mousePos = Camera.main.ScreenToWorldPoint(mousePos);
            Debug.Log(mousePos);

            dragIcon.transform.position = new Vector3(mousePos.x, mousePos.y, 0);

            if (Input.GetMouseButtonDown(0))
            {
                TryPlant(mousePos);
               // Debug.Log(Input.mousePosition);
               // Debug.Log(Camera.main.ScreenToWorldPoint(Input.mousePosition));
            }
        }
    }

    void TryPlant(Vector3 mousePosition)
    {
        RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);
        if (hit.collider != null && hit.collider.CompareTag("Pot"))
        {
            Pot pot = hit.collider.GetComponent<Pot>();
            if (!pot.hasPlant)
            {
                pot.PlantSeed(currentSeedType);
                Destroy(dragIcon);
                dragIcon = null;
                currentSeedType = null;
            }
        }
    }
}
