using TMPro;
using UnityEngine;

public class LoadingUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI loadingText;

    void Update()
    {
        loadingText.text = "Inicializando servicios...";
    }
}