using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class RegionSelector : MonoBehaviour
{
    [Header("Identifikace")]
    public string regionName;
    public string stateGroup = "Nìmecké císaøství";

    [Header("Ekonomika kraje (Prosinec)")]
    public int population = 500000;
    public int baseIncome = 10;      // Kolik penìz kraj vydìlá za mìsíc
    public int developmentLevel = 1; // Úroveò rozvoje kraje

    [Header("Barevné fáze")]
    public Color normalColor = new Color(0f, 0.19f, 0.33f);
    public Color hoverColor = new Color(0.2f, 0.5f, 0.8f);
    public Color selectedColor = new Color(0.9f, 0.7f, 0.1f);

    [Header("Rychlost pøechodu barev")]
    public float colorChangeSpeed = 8f;

    private SpriteRenderer spriteRenderer;
    private Color targetColor;

    public static List<RegionSelector> allRegions = new List<RegionSelector>();
    public static RegionSelector activeSelectedRegion = null;
    private static string activeSelectedGroup = "";

    void Awake() { allRegions.Add(this); }
    void OnDestroy() { allRegions.Remove(this); }

    void OnValidate()
    {
        regionName = gameObject.name;
    }

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            regionName = gameObject.name;
            spriteRenderer.color = normalColor;
            targetColor = normalColor;
        }
    }

    void Update()
    {
        if (spriteRenderer != null)
            spriteRenderer.color = Color.Lerp(spriteRenderer.color, targetColor, Time.deltaTime * colorChangeSpeed);

        if ((Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape)) &&
            (activeSelectedRegion != null || activeSelectedGroup != ""))
        {
            DeselectAll();
        }
    }

    void OnMouseEnter()
    {
        // Pokud je myš nad UI (lišta, tlaèítko, karta), kraj se nerozsvítí
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        if (!IsThisSelected()) targetColor = hoverColor;
    }

    void OnMouseExit()
    {
        if (!IsThisSelected()) targetColor = normalColor;
    }

    void OnMouseDown()
    {
        // Pokud klikáš na UI (tlaèítko Stop, karta provincie), kliknutí neprojde na mapu
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        // 2. kliknutí na stejný kraj -> vybere celý stát
        if (activeSelectedRegion == this && activeSelectedGroup == "")
        {
            activeSelectedRegion = null;
            activeSelectedGroup = stateGroup;
            SetGroupTargetColor(stateGroup, selectedColor);
            if (GameManager.instance != null) GameManager.instance.CloseProvincePanel();
            return;
        }

        if (activeSelectedGroup == stateGroup) return;

        // 1. kliknutí -> vybere JEDEN KRAJ a otevøe jeho panel správy
        DeselectAll();
        activeSelectedRegion = this;
        targetColor = selectedColor;

        if (GameManager.instance != null)
        {
            GameManager.instance.OpenProvincePanel(this);
        }
    }

    // Vypoèítá aktuální pøíjem kraje podle jeho úrovnì
    public int GetCurrentIncome()
    {
        return baseIncome * developmentLevel;
    }

    private bool IsThisSelected()
    {
        return activeSelectedRegion == this || (activeSelectedGroup != "" && activeSelectedGroup == stateGroup);
    }

    private static void SetGroupTargetColor(string groupName, Color newColor)
    {
        foreach (var region in allRegions)
            if (region.stateGroup == groupName) region.targetColor = newColor;
    }

    private static void DeselectAll()
    {
        foreach (var region in allRegions)
            region.targetColor = region.normalColor;
        activeSelectedRegion = null;
        activeSelectedGroup = "";

        if (GameManager.instance != null)
        {
            GameManager.instance.CloseProvincePanel();
        }
    }
}