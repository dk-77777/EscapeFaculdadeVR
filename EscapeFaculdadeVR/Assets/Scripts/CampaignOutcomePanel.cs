using TMPro;
using UnityEngine;

public class CampaignOutcomePanel : MonoBehaviour
{
    [SerializeField] private Transform view;
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text message;
    [SerializeField] private GameObject exitConfirmation;

    private bool ending;

    public void ShowVictory()
    {
        if (ending) return;
        ending = true;
        view.GetComponentInChildren<VRGazeInteractor>()?.ReleaseFocus();
        if (exitConfirmation != null)
        {
            exitConfirmation.layer = LayerMask.NameToLayer("Ignore Raycast");
            exitConfirmation.SetActive(false);
        }
        StartCoroutine(EndSequence());
    }

    private static string Clock(float seconds) => $"{(int)seconds/60:00}:{(int)seconds%60:00}";

    private System.Collections.IEnumerator EndSequence()
    {
        var menus = FindAnyObjectByType<CampusMenus>();
        var opening = FindAnyObjectByType<ClassroomOpening>();
        yield return null;
        while (menus.Farewell != null && menus.Farewell.isPlaying) yield return null;
        for (float t=0; t<1; t+=Time.deltaTime*1.7f)
        {
            opening.CloseScene(Mathf.SmoothStep(0,.99f,t));
            yield return null;
        }
        opening.SetMenuVisible(true);
        var again = panel.transform.Find("Reiniciar");
        var home = Instantiate(again,panel.transform);
        home.name = "Menu_Retornar";
        home.GetComponentInChildren<TMP_Text>(true).text="MENU";
        again.localPosition=new Vector3(-.328f,-.412f,0);
        home.localPosition=new Vector3(.328f,-.412f,0);
        var target=again.GetComponent<VRActionTarget>();
        target.onConfirmed=new UnityEngine.Events.UnityEvent();
        target.onConfirmed.AddListener(menus.Replay);
        message.rectTransform.sizeDelta=new Vector2(1.78f,.75f);
        message.transform.localPosition = new Vector3(0,.095f,-.017f);
        message.enableAutoSizing=false;
        message.fontSize=.80f;
        Show("<b><color=#FFBE61>VOCÊ ESCAPOU</color></b>\nHum, muito bem... O trabalho ainda é pra dia 4.\n\n"+
            $"<color=#A1F4DF>{Clock(menus.Elapsed)}     {menus.Mistakes} erros     Mira {menus.Profile}</color>\n"+
            $"Recorde local   {Clock(menus.Best)}\n\n<size=76%>Gustavo Henrique da Silva Barbosa Pereira\nLouize Vinciaqui Garcia</size>");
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
