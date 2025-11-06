using UnityEngine;

public class Pot : MonoBehaviour
{
    public bool hasPlant = false;
    public string plantedType;
    public int growthStage = 0;
    public SpriteRenderer plantRenderer;

    public Sprite[] blueGrowthSprites;
    public Sprite[] strawberryGrowthSprites;
    public Sprite[] roseGrowthSprites;

    public void PlantSeed(string type)
    {
        hasPlant = true;
        plantedType = type;
        growthStage = 0;
        UpdatePlantSprite();
    }

    public void Grow()
    {
        if (!hasPlant) return;

        growthStage++;
        UpdatePlantSprite();
    }

    void UpdatePlantSprite()
    {
        Sprite[] sprites = GetGrowthSprites(plantedType);
        if (growthStage < sprites.Length)
            plantRenderer.sprite = sprites[growthStage];
    }

    Sprite[] GetGrowthSprites(string type)
    {
        switch (type)
        {
            case "Blue": return blueGrowthSprites;
            case "Strawberry": return strawberryGrowthSprites;
            case "Rose": return roseGrowthSprites;
            default: return null;
        }
    }
}
