using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class CardCounterText : MonoBehaviour
{
    [SerializeField] private TMP_Text textField;
    private GameManager manager;

    private void Awake()
    {
        if (textField == null)
            textField = GetComponent<TMP_Text>();
    }

    private void Start()
    {
        Connect();
    }

    private void OnEnable()
    {
        Connect();
    }

    private void Connect()
    {
        if (manager != null || GameManager.Instance == null)
            return;
        manager = GameManager.Instance;
        if (manager.onCardCollected != null)
            manager.onCardCollected.AddListener(Refresh);
        Refresh();
    }

    private void Refresh()
    {
        if (manager != null && textField != null)
            textField.text = "Cartoes: " + manager.CollectedCards + "/" + manager.TotalCardsRequired;
    }

    private void OnDisable()
    {
        if (manager != null && manager.onCardCollected != null)
            manager.onCardCollected.RemoveListener(Refresh);
        manager = null;
    }
}
