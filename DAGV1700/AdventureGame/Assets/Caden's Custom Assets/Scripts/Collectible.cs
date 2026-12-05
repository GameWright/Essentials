using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] private ItemType itemType;
    [SerializeField] private CollectionManager collectionManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        collectionManager.Collect(itemType);
        Destroy(gameObject);
    }
}
