using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ActionConfirmMenu : Panel
{
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private TextMeshProUGUI buttonPositiveText;
    [SerializeField] private TextMeshProUGUI buttonNegativeText;
    [SerializeField] private Button positiveButton;
    [SerializeField] private Button negativeButton;
    
    public delegate void Callback(Result result);
    private Callback callback;

    public enum Result
    {
        Positive = 1, Negative = 2
    }

    public override void Initialize()
    {
        if (IsInitialized) return;
        positiveButton.onClick.AddListener(Positive);
        negativeButton.onClick.AddListener(Negative);
        base.Initialize();
    }

    public void Open(Callback callback, string message = "Are you sure?", string buttonPositive = "Yes", string buttonNegative = "No")
    {
        Open();
        this.callback = callback;
        if (string.IsNullOrEmpty(message) == false)
        {
            messageText.text = message;
        }
        if (string.IsNullOrEmpty(buttonNegative) == false)
        {
            buttonPositiveText.text = buttonNegative;
        }
        if (string.IsNullOrEmpty(buttonPositive) == false)
        {
            buttonPositiveText.text = buttonPositive;
        }
    }

    private void Positive()
    {
        if (callback != null)
        {
            callback.Invoke(Result.Positive);
        }
        Close();
    }
    
    private void Negative()
    {
        if (callback != null)
        {
            callback.Invoke(Result.Negative);
        }
        Close();
    }
    
}
