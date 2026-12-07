using UnityEngine;

// Shows one of its child models at random, so scrap pieces don't all look the same.
public class RandomVariant : MonoBehaviour
{
    [SerializeField] GameObject[] variants;

    void Awake()
    {
        int pick = Random.Range(0, variants.Length);
        for (int i = 0; i < variants.Length; i++) variants[i].SetActive(i == pick);
    }
}
