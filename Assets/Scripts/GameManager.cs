using UnityEngine;
using TMPro; // Nutné pro moderní UI texty v Unity

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Nastavení hráèe")]
    public string playerCountry = "Nìmecké císaøství"; // Musí pøesnì odpovídat State Group tvého státu
    public int currentMoney = 500;
    public int upgradeCost = 100; // Cena za vylepšení provincie

    [Header("Èas (Start 1. 1. 1910)")]
    public int day = 1;
    public int month = 1;
    public int year = 1910;
    public float secondsPerDay = 1.0f; // Jak rychle bìží 1 herní den
    public bool isPaused = false;

    [Header("Horní lišta UI (Pøetáhni sem texty)")]
    public TMP_Text moneyText;
    public TMP_Text dateText;
    public TMP_Text speedStatusText;

    [Header("Panel správy provincie UI")]
    public GameObject provincePanel;      // Celé okno provincie
    public TMP_Text provinceNameText;
    public TMP_Text provinceOwnerText;
    public TMP_Text provincePopText;
    public TMP_Text provinceIncomeText;
    public TMP_Text provinceLevelText;

    private float timer = 0f;
    private RegionSelector selectedProvince;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (provincePanel != null) provincePanel.SetActive(false);
        UpdateTopBarUI();
    }

    void Update()
    {
        // Mezerníkem lze hru zapauzovat / spustit
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TogglePause();
        }

        if (isPaused) return;

        timer += Time.deltaTime;
        if (timer >= secondsPerDay)
        {
            timer = 0f;
            AdvanceDay();
        }
    }

    void AdvanceDay()
    {
        day++;
        if (day > 30) // Každý mìsíc má pro jednoduchost 30 dní
        {
            day = 1;
            month++;
            CollectMonthlyIncome(); // Na konci mìsíce pøièteme peníze!

            if (month > 12)
            {
                month = 1;
                year++;
            }
        }
        UpdateTopBarUI();
    }

    void CollectMonthlyIncome()
    {
        int totalIncome = CalculateMonthlyIncome();
        currentMoney += totalIncome;
    }

    public int CalculateMonthlyIncome()
    {
        int sum = 0;
        foreach (var region in RegionSelector.allRegions)
        {
            if (region.stateGroup == playerCountry)
            {
                sum += region.GetCurrentIncome();
            }
        }
        return sum;
    }

    public void UpdateTopBarUI()
    {
        if (moneyText != null)
        {
            int monthly = CalculateMonthlyIncome();
            moneyText.text = $"Pokladna: {currentMoney} M (+{monthly}/mìs.)";
        }

        if (dateText != null)
        {
            dateText.text = $"{day}. {month}. {year}";
        }

        if (speedStatusText != null)
        {
            speedStatusText.text = isPaused ? "PAUZA" : "BÌŽÍ";
        }
    }

    // --- Tlaèítka pro rychlost èasu ---
    public void TogglePause()
    {
        isPaused = !isPaused;
        UpdateTopBarUI();
    }

    public void SetNormalSpeed()
    {
        isPaused = false;
        secondsPerDay = 1.0f;
        UpdateTopBarUI();
    }

    public void SetFastSpeed()
    {
        isPaused = false;
        secondsPerDay = 0.25f;
        UpdateTopBarUI();
    }

    // --- Správa provincie ---
    public void OpenProvincePanel(RegionSelector region)
    {
        selectedProvince = region;
        if (provincePanel != null)
        {
            provincePanel.SetActive(true);
            RefreshProvinceUI();
        }
    }

    public void CloseProvincePanel()
    {
        selectedProvince = null;
        if (provincePanel != null)
        {
            provincePanel.SetActive(false);
        }
    }

    void RefreshProvinceUI()
    {
        if (selectedProvince == null) return;

        if (provinceNameText != null) provinceNameText.text = selectedProvince.regionName;
        if (provinceOwnerText != null) provinceOwnerText.text = $"Stát: {selectedProvince.stateGroup}";
        if (provincePopText != null) provincePopText.text = $"Obyvatelstvo: {selectedProvince.population:N0}";
        if (provinceIncomeText != null) provinceIncomeText.text = $"Pøíjem: +{selectedProvince.GetCurrentIncome()} M / mìs.";
        if (provinceLevelText != null) provinceLevelText.text = $"Úroveò infrastruktury: {selectedProvince.developmentLevel}";
    }

    // Tlaèítko v panelu provincie: Vylepšit infrastrukturu za peníze
    public void UpgradeSelectedProvince()
    {
        if (selectedProvince == null) return;

        // Hráè mùže vylepšovat jen svùj vlastní stát
        if (selectedProvince.stateGroup != playerCountry)
        {
            Debug.Log("Nemùžeš stavìt na cizím území!");
            return;
        }

        if (currentMoney >= upgradeCost)
        {
            currentMoney -= upgradeCost;
            selectedProvince.developmentLevel++;
            RefreshProvinceUI();
            UpdateTopBarUI();
        }
    }
}