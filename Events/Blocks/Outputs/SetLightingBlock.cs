using System;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

namespace Architect.Events.Blocks.Outputs;

public class SetLightingBlock : ScriptBlock
{
    public static bool IsLocked;
    public static float SaturationLock;

    public static void Init()
    {
        typeof(HeroController).Hook(nameof(HeroController.SceneInit),
            (Action<HeroController> orig, HeroController self) =>
            {
                IsLocked = false;
                orig(self);
            });
        
        typeof(SceneManager).Hook(nameof(SceneManager.SetLighting),
            (Action<Color, float> orig, Color color, float intensity) =>
            {
                if (IsLocked) return;
                orig(color, intensity);
            });
        
        typeof(ColorCorrectionCurves).Hook(nameof(ColorCorrectionCurves.UpdateTextures),
            (Action<ColorCorrectionCurves> orig, ColorCorrectionCurves self) =>
            {
                if (IsLocked) self.saturation = SaturationLock;
                orig(self);
            });

        HookUtils.OnHeroUpdate += _ =>
        {
            if (IsLocked)
            {
                if (!_gc) _gc = GameCameras.instance;
                _gc.colorCorrectionCurves.saturation = SaturationLock;
            }
        };
    }

    private static GameCameras _gc;
    
    protected override IEnumerable<string> Inputs => ["Set"];
    
    protected override string Name => "Set Lighting";

    public override void Reset()
    {
        R = 1;
        G = 1;
        B = 1;
        Intensity = 1;
        Saturation = 1;
        Lock = true;
    }

    public float R = 1;
    public float G = 1;
    public float B = 1;
    public float Intensity = 1;
    public float Saturation = 1;
    public bool Lock;

    protected override void Trigger(string trigger)
    {
        IsLocked = false;
        var sm = GameManager.instance.sm;
        
        sm.saturation = Saturation;
        GameCameras.instance.colorCorrectionCurves.saturation = Saturation;
        sm.setSaturation = true;
        sm.saturation = Saturation;
        SaturationLock = Saturation;
        
        SceneManager.SetLighting(new Color(R, G, B), Intensity);
        IsLocked = Lock;
    }
}