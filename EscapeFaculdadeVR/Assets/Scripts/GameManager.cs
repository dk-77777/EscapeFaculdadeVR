using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Cartoes")]
    [SerializeField] private int totalCardsRequired = 3;
    [SerializeField] private int collectedCards = 0;
    [SerializeField] private string[] requiredCardIds = Array.Empty<string>();

    [Header("Eventos")]
    public UnityEvent onCardCollected;
    public UnityEvent onAllCardsCollected;
    public UnityEvent onGameOver;
    public UnityEvent onVictory;

    public int CollectedCards => collectedCards;
    public int TotalCardsRequired => totalCardsRequired;
    public bool HasAllCards => UsesCardIds
        ? Array.TrueForAll(requiredCardIds, cardIds.Contains)
        : collectedCards >= totalCardsRequired;
    public bool IsFinished { get; private set; }
    public bool HasWon { get; private set; }
    public bool IsGameplaySuspended { get; private set; }
    private bool UsesCardIds => requiredCardIds.Length > 0;
    private readonly HashSet<string> cardIds = new HashSet<string>(StringComparer.Ordinal);

    public bool HasCard(string cardId) => cardIds.Contains(cardId);

    public void SetGameplaySuspended(bool value)
    {
        IsGameplaySuspended = value;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void CollectCard()
    {
        if (UsesCardIds || IsFinished || IsGameplaySuspended || collectedCards >= totalCardsRequired)
            return;

        collectedCards++;
        NotifyCollection();
    }

    public bool TryCollectCard(string cardId)
    {
        if (IsFinished || IsGameplaySuspended || !UsesCardIds || string.IsNullOrEmpty(cardId) ||
            Array.IndexOf(requiredCardIds, cardId) < 0 || !cardIds.Add(cardId))
            return false;
        collectedCards = cardIds.Count;
        NotifyCollection();
        return true;
    }

    private void NotifyCollection()
    {
        onCardCollected?.Invoke();

        if (HasAllCards)
            onAllCardsCollected?.Invoke();
    }

    public void GameOver()
    {
        if (UsesCardIds)
        {
            if (IsFinished || IsGameplaySuspended) return;
            IsFinished = true;
        }
        onGameOver?.Invoke();
    }

    public void Victory()
    {
        if (UsesCardIds)
        {
            if (IsFinished || IsGameplaySuspended || !HasAllCards) return;
            IsFinished = true;
            HasWon = true;
        }
        onVictory?.Invoke();
    }

    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
