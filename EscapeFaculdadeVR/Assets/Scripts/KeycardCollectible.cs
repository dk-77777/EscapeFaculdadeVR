using UnityEngine;
using UnityEngine.Events;

public class KeycardCollectible : MonoBehaviour
{
    [SerializeField] private bool destroyAfterCollect = true;
    [Tooltip("Mantem o receptor do reticulo ativo, ocultando apenas visuais e colisores.")]
    [SerializeField] private bool preserveGazeReceiver = false;
    [SerializeField] private string cardId;
    public UnityEvent onCollected;

    private bool collected;

    public void Collect()
    {
        TryCollect();
    }

    public bool TryCollect()
    {
        if (collected)
            return false;

        var manager = GameManager.Instance;
        if (!string.IsNullOrEmpty(cardId) && (manager == null || !manager.TryCollectCard(cardId)))
            return false;

        collected = true;

        if (string.IsNullOrEmpty(cardId) && manager != null)
            manager.CollectCard();

        onCollected?.Invoke();

        if (preserveGazeReceiver)
        {
            foreach (var targetCollider in GetComponentsInChildren<Collider>(true))
                targetCollider.enabled = false;
            foreach (var targetRenderer in GetComponentsInChildren<Renderer>(true))
                targetRenderer.enabled = false;
        }
        else if (destroyAfterCollect)
            Destroy(gameObject);
        else
            gameObject.SetActive(false);
        return true;
    }
}
