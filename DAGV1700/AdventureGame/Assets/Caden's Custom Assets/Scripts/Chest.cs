using System.Collections;
using UnityEngine;

public class Chest : MonoBehaviour
{
    [SerializeField] private CollectionManager collectionManager;
    [SerializeField] private Sprite openSprite;
    [SerializeField] private SpriteRenderer bottleVisual;
    [SerializeField] private float riseDistance = 1f;
    [SerializeField] private float riseDuration = 0.5f;
    [SerializeField] private float pauseBeforeFade = 0.3f;
    [SerializeField] private float fadeDuration = 0.4f;

    private SpriteRenderer chestSpriteRenderer;
    private bool isOpen;

    private void Awake()
    {
        chestSpriteRenderer = GetComponent<SpriteRenderer>();

        if (bottleVisual != null)
            bottleVisual.gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isOpen || !other.CompareTag("Player"))
            return;

        if (!collectionManager.HasKey)
            return;

        isOpen = true;
        collectionManager.UseKey();
        chestSpriteRenderer.sprite = openSprite;

        StartCoroutine(ShowBottleThenCollect());
    }

    private IEnumerator ShowBottleThenCollect()
    {
        bottleVisual.gameObject.SetActive(true);

        Vector3 startPosition = bottleVisual.transform.localPosition;
        Vector3 endPosition = startPosition + Vector3.up * riseDistance;

        Color bottleColor = bottleVisual.color;
        bottleColor.a = 1f;
        bottleVisual.color = bottleColor;

        float elapsed = 0f;

        while (elapsed < riseDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / riseDuration);

            bottleVisual.transform.localPosition =
                Vector3.Lerp(startPosition, endPosition, progress);

            yield return null;
        }

        bottleVisual.transform.localPosition = endPosition;
        yield return new WaitForSeconds(pauseBeforeFade);

        elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / fadeDuration);

            bottleColor.a = 1f - progress;
            bottleVisual.color = bottleColor;

            yield return null;
        }

        bottleVisual.gameObject.SetActive(false);
        collectionManager.Collect(ItemType.Potion);
    }
}
