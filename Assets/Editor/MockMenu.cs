#if UNITY_EDITOR
using CardArrows.Services;
using UnityEditor;

namespace CardArrows.EditorTools
{
    /// <summary>Switches of the stand-in services (menu CardArrows > Mock), to see rare screens in Play mode.</summary>
    public static class MockMenu
    {
        const string Privacy = "CardArrows/Mock/Ad choices are required", Offline = "CardArrows/Mock/App Store is offline";

        [MenuItem(Privacy)] static void TogglePrivacy() { Toggle(MockConsentService.EditorSwitch); }
        [MenuItem(Privacy, true)] static bool ShowPrivacy() { return Show(Privacy, MockConsentService.EditorSwitch); }
        [MenuItem(Offline)] static void ToggleOffline() { Toggle(MockIapService.OfflineSwitch); }
        [MenuItem(Offline, true)] static bool ShowOffline() { return Show(Offline, MockIapService.OfflineSwitch); }

        static void Toggle(string key) { EditorPrefs.SetBool(key, !EditorPrefs.GetBool(key, false)); }
        static bool Show(string menu, string key) { Menu.SetChecked(menu, EditorPrefs.GetBool(key, false)); return true; }
    }
}
#endif
