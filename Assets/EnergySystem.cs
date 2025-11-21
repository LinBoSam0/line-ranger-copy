using UnityEngine;
using UnityEngine.UI;
using TMPro; // 如果你用 TextMeshPro

public class EnergySystem : MonoBehaviour
{
    public Slider energyBar;
    public TextMeshProUGUI energyText; // 如果用舊版 UI Text 就改成 public Text energyText;

    public float currentEnergy = 0f;
    public float maxEnergy = 1000f;
    public float regenRate = 10f;

    void Update()
    {
        // 能量回復
        currentEnergy += regenRate * Time.deltaTime;
        currentEnergy = Mathf.Min(currentEnergy, maxEnergy);

        // 更新 Slider
        energyBar.value = currentEnergy / maxEnergy;

        // 更新文字顯示
        energyText.text = $"DNA: {Mathf.FloorToInt(currentEnergy)} / {maxEnergy}";
    }

    public bool SpendEnergy(float cost)
    {
        if (currentEnergy >= cost)
        {
            currentEnergy -= cost;
            return true;
        }
        return false;
    }
}