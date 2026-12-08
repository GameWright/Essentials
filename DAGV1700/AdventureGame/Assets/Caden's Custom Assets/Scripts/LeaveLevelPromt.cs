using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LeaveLevelPrompt : MonoBehaviour
{
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private string mainMenuSceneName = "MainMenuScreen";

    private readonly HashSet<Collider2D> playerColliders = new HashSet<Collider2D>();
    private bool hasPromptedThisVisit;

    private void Start()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsPlayer(other) || !playerColliders.Add(other))
            return;

        if (!hasPromptedThisVisit)
        {
            hasPromptedThisVisit = true;

            if (dialoguePanel != null)
                dialoguePanel.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!IsPlayer(other))
            return;

        playerColliders.Remove(other);

        if (playerColliders.Count == 0)
        {
            hasPromptedThisVisit = false;

            if (dialoguePanel != null)
                dialoguePanel.SetActive(false);
        }
    }

    public void ChooseYes()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void ChooseNo()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    private bool IsPlayer(Collider2D other)
    {
        return other.transform.root.CompareTag(playerTag);
    }
}
