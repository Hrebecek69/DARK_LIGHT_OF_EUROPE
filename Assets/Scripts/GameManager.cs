using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Nastavení hráèe a státu (1910)")]
    public string playerCountry = "Nìmecké císaøství"; // Musí pøesnì sedìt se State Group na mapì
    public string leaderName = "Císaø Vilém II.";
    public string governmentType = "Konstituèní monarchie";
    public Sprite leaderPortraitSprite; // Fotka / portrét vùdce státu
    public int currentMoney = 500;
    public int upgradeCost = 100;

    [Header("Rozpoèet státu (Výdaje za mìsíc)")]
    public int familySpending = 20;   // Výdaje na rodiny / obyvatelstvo
    public int militarySpending = 30; // Výdaje na armádu

    [Header("Èas (Start 1. 1. 1910)")]
    public int day = 1;
    public int month = 1;
    public int year = 1910;
    public float secondsPerDay = 1.0f; // 2.0 = 0.5x, 1.0 = 1x, 0.5 = 2x, 0.25 = 4x
    public bool isPaused = false;

    [Header("Horní lišta UI")]
    public TMP_Text moneyText;
    public TMP_Text dateText;
    public TMP_Text speedStatusText;
    public Image playPauseButtonImage;
    public Sprite playSprite;
    public Sprite pauseSprite;

    [Header("Panel správy státu (Po kliknutí na vlajku v lištì)")]
    public GameObject countryPanel;        // Velká tabulka/karta státu
    public Image leaderPortraitImage;      // UI Image pro fotku vùdce v kartì
    public TMP_Text countryTitleText;      // Název státu
    public TMP_Text leaderNameText;        // Jméno vládce / prezidenta
    public TMP_Text governmentTypeText;    // Typ vlády
    public TMP_Text countryRegionsText;    // Poèet vlastnìných krajù
    public TMP_Text countryGrossText;      // Hrubý pøíjem z daní
    public TMP_Text familySpendingText;    // Text výdajù na rodiny
    public TMP_Text militarySpendingText;  // Text výdajù na armádu
    public TMP_Text countryNetBalanceText; // Èistý mìsíèní zisk/ztráta

    [Header("Panel správy provincie UI")]
    public GameObject provincePanel;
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
        if (countryPanel != null) countryPanel.SetActive(false);
        UpdateTopBarUI();
        RefreshCountryUI();
    }

    void Update()
    {
        // Mezerník = Pauza / Spuštìní
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TogglePause();
        }

        // Klávesy + a - pro zrychlení a zpomalení èasu
        if (Input.GetKeyDown(KeyCode.Equals) || Input.GetKeyDown(KeyCode.KeypadPlus))
        {
            SpeedUp();
        }
        if (Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.KeypadMinus))
        {
            SpeedDown();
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
        if (day > 30)
        {
            day = 1;
            month++;
            CollectMonthlyIncome();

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
        currentMoney += CalculateNetMonthlyIncome();
    }

    public int CalculateGrossIncome()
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

    public int CalculateNetMonthlyIncome()
    {
        return CalculateGrossIncome() - familySpending - militarySpending;
    }

    public void UpdateTopBarUI()
    {
        if (moneyText != null)
        {
            int net = CalculateNetMonthlyIncome();
            string sign = net >= 0 ? "+" : "";
            moneyText.text = $"Pokladna: {currentMoney} M ({sign}{net}/mìs.)";
        }

        if (dateText != null)
        {
            dateText.text = $"{day}. {month}. {year}";
        }

        if (speedStatusText != null)
        {
            if (isPaused)
                speedStatusText.text = "PAUZA";
            else if (secondsPerDay <= 0.26f)
                speedStatusText.text = "BÌŽÍ (4x)";
            else if (secondsPerDay <= 0.55f)
                speedStatusText.text = "BÌŽÍ (2x)";
            else if (secondsPerDay <= 1.1f)
                speedStatusText.text = "BÌŽÍ (1x)";
            else
                speedStatusText.text = "BÌŽÍ (0.5x)";
        }

        if (playPauseButtonImage != null && playSprite != null && pauseSprite != null)
        {
            playPauseButtonImage.sprite = isPaused ? playSprite : pauseSprite;
        }
    }

    // --- Tlaèítka pro rychlost èasu (Pauza + Šipky doleva/doprava) ---
    public void TogglePause()
    {
        isPaused = !isPaused;
        UpdateTopBarUI();
    }

    // Šipka DOPRAVA: 0.5x -> 1x -> 2x -> 4x (strop)
    public void SpeedUp()
    {
        isPaused = false;

        if (secondsPerDay > 1.5f)
            secondsPerDay = 1.0f;   // Z 0.5x na 1x
        else if (secondsPerDay > 0.6f)
            secondsPerDay = 0.5f;   // Z 1x na 2x
        else if (secondsPerDay > 0.3f)
            secondsPerDay = 0.25f;  // Z 2x na 4x (víc už nejde)

        UpdateTopBarUI();
    }

    // Šipka DOLEVA: 4x -> 2x -> 1x -> 0.5x (minimum)
    public void SpeedDown()
    {
        isPaused = false;

        if (secondsPerDay < 0.3f)
            secondsPerDay = 0.5f;   // Z 4x na 2x
        else if (secondsPerDay < 0.6f)
            secondsPerDay = 1.0f;   // Z 2x na 1x
        else if (secondsPerDay < 1.5f)
            secondsPerDay = 2.0f;   // Z 1x na 0.5x (níž už nejde)

        UpdateTopBarUI();
    }

    // --- Ovládání panelu státu (Kliknutí na vlajku v horní lištì) ---
    public void ToggleCountryPanel()
    {
        if (countryPanel == null) return;

        bool newState = !countryPanel.activeSelf;
        countryPanel.SetActive(newState);

        if (newState)
        {
            RefreshCountryUI();
        }
    }

    public void CloseCountryPanel()
    {
        if (countryPanel != null) countryPanel.SetActive(false);
    }

    public void RefreshCountryUI()
    {
        int ownedCount = 0;
        foreach (var region in RegionSelector.allRegions)
        {
            if (region.stateGroup == playerCountry) ownedCount++;
        }

        int gross = CalculateGrossIncome();
        int net = CalculateNetMonthlyIncome();
        string sign = net >= 0 ? "+" : "";

        if (leaderPortraitImage != null && leaderPortraitSprite != null)
        {
            leaderPortraitImage.sprite = leaderPortraitSprite;
        }

        if (countryTitleText != null) countryTitleText.text = playerCountry;
        if (leaderNameText != null) leaderNameText.text = $"Hlava státu: {leaderName}";
        if (governmentTypeText != null) governmentTypeText.text = $"Vláda: {governmentType}";
        if (countryRegionsText != null) countryRegionsText.text = $"Poèet krajù: {ownedCount}";
        if (countryGrossText != null) countryGrossText.text = $"Pøíjem z provincií: +{gross} M / mìs.";
        if (familySpendingText != null) familySpendingText.text = $"Podpora rodin: -{familySpending} M";
        if (militarySpendingText != null) militarySpendingText.text = $"Armádní rozpoèet: -{militarySpending} M";
        if (countryNetBalanceText != null) countryNetBalanceText.text = $"Èistá bilance: {sign}{net} M / mìs.";
    }

    public void ChangeFamilySpending(int amount)
    {
        familySpending = Mathf.Max(0, familySpending + amount);
        RefreshCountryUI();
        UpdateTopBarUI();
    }

    public void ChangeMilitarySpending(int amount)
    {
        militarySpending = Mathf.Max(0, militarySpending + amount);
        RefreshCountryUI();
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

    public void UpgradeSelectedProvince()
    {
        if (selectedProvince == null) return;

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
            if (countryPanel != null && countryPanel.activeSelf) RefreshCountryUI();
        }
    }
}