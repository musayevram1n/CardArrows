// One-time project setup for Card Arrows (iOS, portrait).
// Runs automatically once after Unity compiles it, and can be re-run from the menu: CardArrows > Apply iOS setup.
// Safe to run many times: it only sets values.
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace CardArrows.EditorTools
{
    [InitializeOnLoad]
    public static class ProjectSetup
    {
        // Fill in the final bundle id (e.g. "com.yourname.cardarrows") and re-run the menu item.
        // Empty = leave the current bundle id untouched.
        const string BundleId = "com.tosu.cardarrows";
        const string ProductName = "Card Arrows";
        const string DoneKey = "CardArrows.ProjectSetup.v1";

        static ProjectSetup()
        {
            if (EditorPrefs.GetBool(DoneKey + "." + Application.dataPath, false)) return;
            EditorApplication.delayCall += () =>
            {
                Apply();
                EditorPrefs.SetBool(DoneKey + "." + Application.dataPath, true);
            };
        }

        const string IconPath = "Assets/Art/Branding/app_icon_v1.png", LogoPath = "Assets/Art/Resources/Branding/logo_v2.png";

        /// <summary>The same picture for every icon size; Unity scales it.</summary>
        static void SetIcon()
        {
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
            if (icon == null) { Debug.LogWarning("[CardArrows] Icon is missing: " + IconPath); return; }
            foreach (var kind in PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.iOS))
            {
                var icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.iOS, kind);
                foreach (var i in icons) i.SetTexture(icon);
                PlayerSettings.SetPlatformIcons(NamedBuildTarget.iOS, kind, icons);
            }
        }

        /// <summary>Before the game runs iOS shows a still picture: only the logo on navy, half as wide as the screen, like on the loading screen.</summary>
        static void SetLaunchScreen()
        {
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.SplashScreen.backgroundColor = CardArrows.UI.Theme.Navy;
            var logo = AssetDatabase.LoadAssetAtPath<Texture2D>(LogoPath);
            PlayerSettings.iOS.SetiPhoneLaunchScreenType(iOSLaunchScreenType.ImageAndBackgroundRelative);
            PlayerSettings.iOS.SetiPadLaunchScreenType(iOSLaunchScreenType.ImageAndBackgroundRelative);
            PlayerSettings.iOS.SetLaunchScreenImage(logo, iOSLaunchScreenImageType.iPhonePortraitImage);
            PlayerSettings.iOS.SetLaunchScreenImage(logo, iOSLaunchScreenImageType.iPadImage);

            // These have no public property.
            var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
            foreach (string name in new[] { "iOSLaunchScreenBackgroundColor", "iOSLaunchScreeniPadBackgroundColor" })
                settings.FindProperty(name).colorValue = CardArrows.UI.Theme.Navy;
            foreach (string name in new[] { "iOSLaunchScreenFillPct", "iOSLaunchScreeniPadFillPct" })
                settings.FindProperty(name).floatValue = 49f;
            settings.ApplyModifiedPropertiesWithoutUndo();
        }

        [MenuItem("CardArrows/Apply iOS setup")]
        public static void Apply()
        {
            PlayerSettings.productName = ProductName;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;

            if (!string.IsNullOrEmpty(BundleId))
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, BundleId);

            SetIcon();
            SetLaunchScreen();
            AssetDatabase.SaveAssets();

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS)
            {
                bool ok = EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS);
                Debug.Log(ok ? "[CardArrows] Switched build target to iOS." : "[CardArrows] Could not switch to iOS. Is iOS Build Support installed?");
            }

            Debug.Log("[CardArrows] iOS setup applied: product name, portrait orientation"
                      + (string.IsNullOrEmpty(BundleId) ? " (bundle id not set yet)." : ", bundle id " + BundleId + "."));
        }
    }
}
#endif
