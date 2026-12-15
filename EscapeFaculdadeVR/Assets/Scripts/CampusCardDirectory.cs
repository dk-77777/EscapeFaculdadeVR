using TMPro;
using UnityEngine;

public class CampusCardDirectory : MonoBehaviour
{
    [SerializeField] private GameManager manager;
    [SerializeField] private TMP_Text nextDestination;
    [SerializeField] private TMP_Text labStatus;
    [SerializeField] private TMP_Text libraryStatus;
    [SerializeField] private TMP_Text officeStatus;

    private void OnEnable()
    {
        manager.onCardCollected.AddListener(Refresh);
        Refresh();
    }

    private void OnDisable()
    {
        if (manager != null) manager.onCardCollected.RemoveListener(Refresh);
    }

    private void Refresh()
    {
        bool lab = manager.HasCard("LAB");
        bool library = manager.HasCard("BIB");
        bool office = manager.HasCard("PROF");
        SetStatus(labStatus, lab);
        SetStatus(libraryStatus, library);
        SetStatus(officeStatus, office);
        string destination = !lab ? "Laboratório" : !library ? "Biblioteca"
            : !office ? "Sala do professor" : "Saída do campus";
        nextDestination.fontSize=.405f;
        nextDestination.text = $"CARTÕES   {manager.CollectedCards} / {manager.TotalCardsRequired}\n<color=#92FFE3>{destination}</color>\n<size=77%>O professor manteve o prazo. Dia 4.</size>";
    }

    private static void SetStatus(TMP_Text label, bool collected)
    {
        label.text = collected ? "OK" : "--";
        label.color = collected ? new Color(.49f, 1f, .79f) : new Color(1f, .71f, .32f);
    }
}
