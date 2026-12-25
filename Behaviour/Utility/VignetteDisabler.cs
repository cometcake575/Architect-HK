using Architect.Prefabs;
using UnityEngine;

namespace Architect.Behaviour.Utility;

public class VignetteDisabler : MonoBehaviour
{
    public static int Disablers;

    private static bool _vignetteOff;
    
    public static void Init()
    {
        HookUtils.OnHeroUpdate += self =>
        {
            if ((PrefabManager.InPrefabScene || Disablers > 0) != _vignetteOff)
            {
                self.vignette.gameObject.SetActive(_vignetteOff);
                _vignetteOff = !_vignetteOff;
            }
        };
    }

    private void OnEnable()
    {
        Disablers++;
    }

    private void OnDisable()
    {
        Disablers--;
    }
}