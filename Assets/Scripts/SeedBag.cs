using UnityEngine;

public class SeedBag : MonoBehaviour
{
    public string seedType; // "Blue", "Strawberry", "Rose"
    public Sprite seedSprite;

    private void OnMouseDown()
    {
        SeedManager.Instance.StartDragging(seedType, seedSprite);
    }
}
