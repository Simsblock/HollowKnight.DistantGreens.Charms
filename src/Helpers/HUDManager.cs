using System;
using System.Collections;
using System.Collections.Generic;
using DistantGreensCharms.HUDElements;
using HutongGames.Utility;
using ItemChanger.Extensions;
using JetBrains.Annotations;
using Modding;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DistantGreensCharms.Helper;

public static class HUDManager
{
    private static bool _isInitialized = false;
    private static Dictionary<string, AHUDElement> HUDElements = new();
    private static Dictionary<string, AHUDRowElement> HUDRowElements = new();
    private static GameObject RowRoot = new GameObject();
    private static bool baldursShellEquipped = false;
    private static List<int> HudRowCharmNums = new() {5};
    
    public static void Hook()
    {
        if (_isInitialized) return;
        
        ModHooks.AfterSavegameLoadHook += OnSaveLoaded;
        On.GameManager.EquipCharm += OnCharmEquiped;
        On.GameManager.UnequipCharm += OnCharmUnequipped;

        RowRoot.transform.localPosition = new (-12.425f, 4.65f, 1);
        RowRoot.transform.SetParent(GameCameras.instance.hudCanvas.transform);
        
        _isInitialized = true;
        DistantGreensCharms.Instance.Log("[HUDHelper] Initialized");
    }
    
    //ROW HUD
    private static void OnCharmEquiped(On.GameManager.orig_EquipCharm orig, GameManager self, int charmnum)
    {
        orig(self, charmnum);
        if(charmnum==5) baldursShellEquipped = true;
        if(HudRowCharmNums.Contains(charmnum)) UpdateHUDRowElements();
    }
    
    //ROW HUD
    private static void OnCharmUnequipped(On.GameManager.orig_UnequipCharm orig, GameManager self, int charmnum)
    {
        orig(self, charmnum);
        if(charmnum==5) baldursShellEquipped = false;
        if(HudRowCharmNums.Contains(charmnum)) UpdateHUDRowElements();
    }
    
    private static void OnSaveLoaded(SaveGameData data)
    {
        DistantGreensCharms.Instance.Log("[HUDHelper] Save loaded, recreating HUD");
        if (data.playerData.equippedCharm_5) baldursShellEquipped = true;
        RecreateAllElements();
        UpdateHUDRowElements();
    }

    //both
    private static void RecreateAllElements()
    {
        List<AHUDElement> elementsToRecreate = new List<AHUDElement>(HUDElements.Values);
        
        foreach (var element in elementsToRecreate)
        {
            element.GameObject = null;
        }
        
        foreach (var element in elementsToRecreate)
        {
            Add(element, isRecreation: true);
        }
        
        List<AHUDRowElement> rowElementsToRecreate = new List<AHUDRowElement>(HUDRowElements.Values);
        
        foreach (var element in rowElementsToRecreate)
        {
            element.GameObject = null;
        }
        
        foreach (var element in rowElementsToRecreate)
        {
            Add(element, isRecreation: true);
        }
    }
    
    //Standard HUD
    public static void Add(AHUDElement hudElement, bool isRecreation = false)
    {
        //yield return WaitForUI();
        GameObject gameObject = new(hudElement.Name);
        gameObject.layer = 5;
        
        hudElement.GameObject = gameObject;
        
        hudElement.SpriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        hudElement.SpriteRenderer.sortingLayerName = "HUD";
        //spriteRenderer.sortingOrder = hudElement.SortingOrder; //Seems irrelevant
        hudElement.SpriteRenderer.enabled = false;
        hudElement.SpriteRenderer.sprite = SpriteManager.Get(hudElement.DefaultSpritePath);

        gameObject.transform.localPosition =
            new Vector3(hudElement.X, hudElement.Y, hudElement.Z);
        gameObject.transform.localScale = Vector3.one * hudElement.Scale;
        
        GameObject gameObjectParent = hudElement.OverrideParent ?? GameCameras.instance.hudCanvas;
        gameObject.transform.SetParent(gameObjectParent.transform);

        if (!isRecreation && !HUDElements.ContainsKey(hudElement.Name)) HUDElements.Add(hudElement.Name, hudElement);
        else GetElement(hudElement.Name).GameObject = gameObject;
    }
    
    //Standard HUD
    public static AHUDElement GetElement(string key)
    {
        if (HUDElements.TryGetValue(key, out AHUDElement hudElement)) return hudElement;
        return null;
    }

    //ROW HUD
    public static void Add(AHUDRowElement hudElement, bool isRecreation = false)
    {
        GameObject gameObject = new(hudElement.Name);
        gameObject.layer = 5;
        
        hudElement.GameObject = gameObject;
        
        hudElement.SpriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        hudElement.SpriteRenderer.sortingLayerName = "HUD";
        
        hudElement.SpriteRenderer.enabled = false;
        hudElement.SpriteRenderer.sprite = SpriteManager.Get(hudElement.DefaultSpritePath);
        
        hudElement.SpriteWidth = hudElement.SpriteRenderer.sprite.bounds.size.x;
        float scale = 1f / hudElement.SpriteWidth;
        gameObject.transform.localScale = Vector3.one * scale;

        gameObject.transform.SetParent(RowRoot.transform);
        
        if (!isRecreation && !HUDRowElements.ContainsKey(hudElement.Name)) HUDRowElements.Add(hudElement.Name, hudElement);
        else GetElement(hudElement.Name).GameObject = gameObject;
    }
    
    //ROW HUD
    public static AHUDRowElement GetRowElement(string key)
    {
        if (HUDRowElements.TryGetValue(key, out AHUDRowElement hudElement)) return hudElement;
        return null;
    }
    
    //ROW HUD
    public static void UpdateHUDRowElements()
    {
        float width = -0.5f;
        if (baldursShellEquipped) width+=1.20f;
        foreach (var pair in HUDRowElements)
        {
            if(!pair.Value.Visible) continue;
            pair.Value.GameObject.transform.localPosition = new Vector3(width + 0.5f, 0f, 0f); //to be radjusted maybe if more shit ever gets added
            width += pair.Value.SpriteWidth + 0.5f;
        }
    }

    //ROW HUD
    public static void AddToHudRowCharmNums(int num)
    {
        HudRowCharmNums.Add(num);
    }
    
}