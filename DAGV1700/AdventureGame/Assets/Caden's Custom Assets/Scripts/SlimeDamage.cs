using UnityEngine;

public class SlimeDamage : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Slime trigger touched: " + other.name);

        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
        {
            Debug.Log("Player found — applying damage.");
            playerHealth.TakeDamage(1);
        }
        else
        {
            Debug.LogWarning("Couldn't find PlayerHealth on the touched object or its parent.");
        }
    }
}
