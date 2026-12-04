using UnityEngine;
using UnityEngine.Events;

public class KeycardCollectible : MonoBehaviour
{
    [SerializeField] private bool destroyAfterCollect = true;
    [Tooltip("Mantem o receptor do reticulo ativo, ocultando apenas visuais e colisores.")]
    [SerializeField] private bool preserveGazeReceiver = false;
    public UnityEvent onCollected;

    private bool collected;

    public void Collect()
    {
        if (collected)
            return;

        collected = true;

        if (GameManager.Instance != null)
            GameManager.Instance.CollectCard();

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
    }
}
