using TMPro;
using UnityEngine;

public class CampaignOutcomePanel : MonoBehaviour
{
    [SerializeField] private Transform view;
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text message;
    [SerializeField] private GameObject exitConfirmation;

    public void ShowVictory()
    {
        Show("<b><color=#FFBE61>VOCÊ ESCAPOU</color></b>\n\nHum, muito bem.\nO trabalho ainda é pra dia 4.");
    }

    public void ShowDefeat()
    {
        Show("<b><color=#FFBE61>FIM DA FUGA</color></b>\n\nO professor encontrou você.\nTente outra vez.");
    }

    private void Show(string content)
    {
        if (view == null || panel == null || message == null) return;
        if (exitConfirmation != null)
        {
            // Cardboard checks the last target's layer before sending OnPointerExit.
            // Retire it from the interaction mask before deactivating its receiver.
            exitConfirmation.layer = LayerMask.NameToLayer("Ignore Raycast");
            exitConfirmation.SetActive(false);
        }
        Vector3 forward = Vector3.ProjectOnPlane(view.forward,Vector3.up);
        if (forward.sqrMagnitude < .001f) forward = Vector3.forward;
        forward.Normalize();
        Vector3 best = forward;
        float distance = 0f;
        foreach (float angle in new[] {0f,45f,-45f,90f,-90f,135f,-135f,180f})
        {
            Vector3 candidate = Quaternion.Euler(0,angle,0)*forward;
            float room = Physics.Raycast(view.position,candidate,out var hit,2.1f,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) ? hit.distance-.23f : 2.1f;
            if (room > distance)
            {
                best = candidate;
                distance = room;
            }
            if (room >= 1.4f) break;
        }
        panel.transform.SetPositionAndRotation(view.position+best*Mathf.Clamp(distance,.5f,1.65f),
            Quaternion.LookRotation(best,Vector3.up));
        message.text = content;
        panel.SetActive(true);
    }
}
