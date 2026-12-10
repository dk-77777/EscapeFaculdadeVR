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

    private string currentInput = "";
    private bool solved = false;
    public bool IsSolved => solved;

    private bool CheckPrerequisite()
    {
        var manager = GameManager.Instance;
        if (manager != null && manager.IsFinished) return false;
        if (string.IsNullOrEmpty(requiredCardId) || (manager != null && manager.HasCard(requiredCardId)))
            return true;
        onPrerequisiteMissing?.Invoke();
        return false;
    }

    private void Start()
    {
        RefreshDisplay();
    }

    public void PressDigit(string digit)
    {
        if (solved || string.IsNullOrEmpty(digit) || !CheckPrerequisite())
            return;

        if (currentInput.Length >= maxDigits)
            return;

        currentInput += digit;
        RefreshDisplay();
        onDigitAccepted?.Invoke();
    }

    public void Submit()
    {
        if (solved || !CheckPrerequisite())
            return;

        if (currentInput == correctCode)
        {
            solved = true;
            if (displayText != null)
                displayText.text = "OK";
            onCorrectCode?.Invoke();
        }
        else
        {
            onWrongCode?.Invoke();
            ClearAll();
        }
    }

    public void Clear()
    {
        if (solved || !CheckPrerequisite())
            return;

        if (currentInput.Length > 0)
            currentInput = currentInput.Substring(0, currentInput.Length - 1);
        RefreshDisplay();
    }

    public void ClearAll()
    {
        if (solved || !CheckPrerequisite())
            return;

        currentInput = "";
        RefreshDisplay();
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
