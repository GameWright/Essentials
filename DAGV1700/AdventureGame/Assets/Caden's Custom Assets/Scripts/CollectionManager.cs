using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CollectionManager : MonoBehaviour
{
    [SerializeField] private Image redStrawberryIcon;
    [SerializeField] private Image blueStrawberryIcon;
    [SerializeField] private Image purpleStrawberryIcon;

    // One grid slot that switches from key to potion.
    [SerializeField] private Image keyPotionIcon;
    [SerializeField] private Sprite keySprite;
    [SerializeField] private Sprite potionSprite;

    [SerializeField] private string winSceneName = "WitchGameWinScene";

    public bool HasKey { get; private set; }

    private bool redCollected;
    private bool blueCollected;
    private bool purpleCollected;
    private bool potionCollected;

    private void Awake()
    {
        keyPotionIcon.gameObject.SetActive(false);
    }

    public void CollectKey()
    {
        HasKey = true;
        keyPotionIcon.sprite = keySprite;
        keyPotionIcon.gameObject.SetActive(true);
    }

    public void UseKey()
    {
        HasKey = false;
        keyPotionIcon.gameObject.SetActive(false);
    }

    public void Collect(ItemType item)
    {
        switch (item)
        {
            case ItemType.RedStrawberry:
                redCollected = true;
                redStrawberryIcon.gameObject.SetActive(true);
                break;

            case ItemType.BlueStrawberry:
                blueCollected = true;
                blueStrawberryIcon.gameObject.SetActive(true);
                break;

            case ItemType.PurpleStrawberry:
                purpleCollected = true;
                purpleStrawberryIcon.gameObject.SetActive(true);
                break;

            case ItemType.Potion:
                potionCollected = true;
                keyPotionIcon.sprite = potionSprite;
                keyPotionIcon.gameObject.SetActive(true);
                break;
        }

        if (redCollected && blueCollected && purpleCollected && potionCollected)
        {
            SceneManager.LoadScene(winSceneName);
        }
    }
}

public enum ItemType
{
    RedStrawberry,
    BlueStrawberry,
    PurpleStrawberry,
    Potion
}
