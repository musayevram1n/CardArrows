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
