using UnityEngine;

public class PlayerChakra : MonoBehaviour
{
    [Header("Chakra")]
    public int maxChakra = 100;
    public int jutsuCost = 10;

    public int CurrentChakra { get; private set; }

    void Awake()
    {
        CurrentChakra = Mathf.Clamp(maxChakra, 0, maxChakra);
    }

    public bool UseChakra()
    {
        if (CurrentChakra < jutsuCost)
        {
            return false;
        }

        CurrentChakra -= jutsuCost;

        return true;
    }

    public void RecoverChakra(int amount)
    {
        if (amount <= 0)
            return;

        CurrentChakra = Mathf.Min(
            CurrentChakra + amount,
            maxChakra
        );
    }

    public void RestoreFullChakra()
    {
        CurrentChakra = maxChakra;
    }

    public float GetChakraPercentage()
    {
        if (maxChakra <= 0)
            return 0f;

        return (float)CurrentChakra / maxChakra;
    }
}