using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    [SerializeField] private CollectionManager collectionManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        collectionManager.CollectKey();
        Destroy(gameObject);
    }
}

