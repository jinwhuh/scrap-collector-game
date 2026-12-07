using UnityEngine;

// Shows one of its child models: a random one by default, or a given one via Show().
// Scrap, the carried stack and dropped scrap share the same order (gear, pipe, battery).
public class RandomVariant : MonoBehaviour
{
    [SerializeField] GameObject[] variants;

    public int Index { get; private set; }

    void Awake() => Show(Random.Range(0, variants.Length));

    public void Show(int index)
    {
        Index = index;
        for (int i = 0; i < variants.Length; i++) variants[i].SetActive(i == index);
    }
}
