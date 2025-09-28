using UnityEngine;
using UnityEngine.UI;

public class PackageCounterUI : MonoBehaviour
{
    [SerializeField] Text packageText;
    [SerializeField] int totalPackages = 3;
    void Start()
    {
        UpdateText();
    }

    public void DecreasePackageCount()
    {
        totalPackages--;
        UpdateText();
    }

    void UpdateText()
    {
        packageText.text = "Encomendas Restantes: " + totalPackages;
    }
}