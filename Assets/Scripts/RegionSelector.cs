using UnityEngine;
using System.Collections.Generic;

public class RegionSelector : MonoBehaviour
{
    [Header("Identifikace")]
    public string regionName;
    public string stateGroup = "Nìmecké císaøství";

    [Header("Barevné fáze")]
    public Color normalColor = new Color(0f, 0.19f, 0.33f);
    public Color hoverColor = new Color(0.2f, 0.5f, 0.8f);
    public Color selectedColor = new Color(0.9f, 0.7f, 0.1f);

    [Header("Rychlost pøechodu barev")]
    public float colorChangeSpeed = 8f;

    private SpriteRenderer spriteRenderer;
    private Color targetColor;

    private static List<RegionSelector> allRegions = new List<RegionSelector>();
    private static RegionSelector activeSelectedRegion = null;
    private static string activeSelectedGroup = "";

    void Awake() { allRegions.Add(this); }
    void OnDestroy() { allRegions.Remove(this); }

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            regionName = spriteRenderer.sprite != null ? spriteRenderer.sprite.name : gameObject.name;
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
        if (!IsThisSelected()) targetColor = hoverColor;
    }

    void OnMouseExit()
    {
        if (!IsThisSelected()) targetColor = normalColor;
    }

    void OnMouseDown()
    {
        if (activeSelectedRegion == this && activeSelectedGroup == "")
        {
            activeSelectedRegion = null;
            activeSelectedGroup = stateGroup;
            SetGroupTargetColor(stateGroup, selectedColor);
            Debug.Log($"Vybrán CELÝ STÁT: {stateGroup}");
            return;
        }

        if (activeSelectedGroup == stateGroup) return;

        DeselectAll();
        activeSelectedRegion = this;
        targetColor = selectedColor;
        Debug.Log($"Vybrán KRAJ: {regionName} ({stateGroup})");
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
    }
}