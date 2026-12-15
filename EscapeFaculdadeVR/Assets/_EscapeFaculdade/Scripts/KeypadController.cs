using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class KeypadController : MonoBehaviour
{
    [Header("Codigo")]
    [SerializeField] private string correctCode = "4362";
    [SerializeField] private int maxDigits = 4;
    [SerializeField] private string requiredCardId;

    [Header("Tela")]
    [SerializeField] private TMP_Text displayText;
    [SerializeField] private string emptyText = "----";

    [Header("Eventos")]
    public UnityEvent onCorrectCode;
    public UnityEvent onWrongCode;
    public UnityEvent onPrerequisiteMissing;
    public UnityEvent onDigitAccepted;
    public UnityEvent onDigitErased;

    private string currentInput = "";
    private Coroutine feedback;
    private Color displayColor;
    private bool solved = false;
    public bool IsSolved => solved;
    private bool activity;

    public void UseActivity() => activity = true;

    public void ResolveActivity()
    {
        if (!activity || solved || !CheckPrerequisite()) return;
        solved = true;
        onCorrectCode?.Invoke();
    }

    private bool CheckPrerequisite()
    {
        var manager = GameManager.Instance;
        if (manager != null && (manager.IsFinished || manager.IsGameplaySuspended)) return false;
        if (string.IsNullOrEmpty(requiredCardId) || (manager != null && manager.HasCard(requiredCardId)))
            return true;
        onPrerequisiteMissing?.Invoke();
        return false;
    }

    private void Start()
    {
        if (displayText != null) displayColor = displayText.color;
        RefreshDisplay();
    }

    public void PressDigit(string digit)
    {
        if (activity || solved || string.IsNullOrEmpty(digit) || !CheckPrerequisite())
            return;

        if (currentInput.Length >= maxDigits)
            return;

        currentInput += digit;
        RefreshDisplay();
        Flash(Color.white, .14f);
        onDigitAccepted?.Invoke();
    }

    public void Submit()
    {
        if (activity || solved || !CheckPrerequisite())
            return;

        if (currentInput == correctCode)
        {
            solved = true;
            if (displayText != null)
            {
                if (feedback != null) StopCoroutine(feedback);
                displayText.color = new Color(.42f, 1f, .76f);
                displayText.text = "OK";
            }
            onCorrectCode?.Invoke();
        }
        else
        {
            onWrongCode?.Invoke();
            ClearAll();
            Flash(new Color(1f, .28f, .16f), .62f);
        }
    }

    public void Clear()
    {
        if (activity || solved || !CheckPrerequisite())
            return;

        if (currentInput.Length > 0)
        {
            currentInput = currentInput.Substring(0, currentInput.Length - 1);
            Flash(new Color(1f, .74f, .35f), .2f);
            onDigitErased?.Invoke();
        }
        RefreshDisplay();
    }

    public void ClearAll()
    {
        if (activity || solved || !CheckPrerequisite())
            return;

        currentInput = "";
        RefreshDisplay();
    }

    private void Flash(Color color, float duration)
    {
        if (displayText == null || !isActiveAndEnabled) return;
        if (feedback != null) StopCoroutine(feedback);
        feedback = StartCoroutine(FadeDisplay(color, duration));
    }

    private System.Collections.IEnumerator FadeDisplay(Color color, float duration)
    {
        for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
        {
            displayText.color = Color.Lerp(color, displayColor, elapsed / duration);
            yield return null;
        }
        displayText.color = displayColor;
        feedback = null;
    }

    private void RefreshDisplay()
    {
        if (displayText == null)
            return;

        if (string.IsNullOrEmpty(currentInput))
            displayText.text = emptyText;
        else
            displayText.text = currentInput.PadRight(maxDigits, '-');
    }
}
