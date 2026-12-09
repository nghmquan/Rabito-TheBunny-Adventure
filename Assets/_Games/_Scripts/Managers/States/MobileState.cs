using System.Runtime.InteropServices;
using UnityEngine;

public class MobileState : IState
{
    #if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern int IsMobileOrTabletBrowser();
    #endif

    private readonly UIMobile uiMobile;
    private readonly bool forceShowInEditor;

    public bool IsMobileDevice { get; private set; }

    public MobileState(UIMobile _uiMobile, bool _forceShowInEditor = false)
    {
        uiMobile = _uiMobile;
        forceShowInEditor = _forceShowInEditor;
        IsMobileDevice = DetectMobileDevice();
    }

    public bool DetectMobileDevice()
    {
        #if UNITY_EDITOR
        if (forceShowInEditor)
        {
            return true;
        }
        #endif

        #if UNITY_WEBGL && !UNITY_EDITOR
        if (IsMobileOrTabletBrowser() == 1)
        {
            return true;
        }
        #endif

        return Application.isMobilePlatform || SystemInfo.deviceType == DeviceType.Handheld;
    }

    public void OnEnterState()
    {
        IsMobileDevice = DetectMobileDevice();
        if (uiMobile != null)
        {
            uiMobile.ResetMobileInputs();
        }
    }

    public void OnUpdateState() { }

    public void OnExitState()
    {
        if (uiMobile != null)
        {
            uiMobile.ResetMobileInputs();
        }
    }
}
