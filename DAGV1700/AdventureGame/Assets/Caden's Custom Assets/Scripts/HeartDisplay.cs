using UnityEngine;
using UnityEngine.UI;

public class HeartDisplay : MonoBehaviour
{
    public Sprite fullHeart;
    public Sprite halfHeart;
    public Sprite emptyHeart;

    private Image heartImage;

    private void Awake()
    {
        heartImage = GetComponent<Image>();

        if (heartImage == null)
            Debug.LogError("HeartDisplay needs an Image component on the same GameObject.", this);
    }

    public void SetHeartImage(HeartStatus status)
    {
        if (heartImage == null)
            return;

        switch (status)
        {
            case HeartStatus.Empty:
                heartImage.sprite = emptyHeart;
                break;
            case HeartStatus.Half:
                heartImage.sprite = halfHeart;
                break;
            case HeartStatus.Full:
                heartImage.sprite = fullHeart;
                break;
        }
    }
}

public enum HeartStatus
{
    Empty = 0,
    Half = 1,
    Full = 2
}
