using UnityEditor;
using UnityEditor.ShortcutManagement; // Required for mouse bindings
using UnityEngine;

public class PrefabShortcuts
{
    // 1. Keeps the standard menu item and keyboard shortcut (Ctrl+Shift+A)
    [MenuItem("Tools/Prefab/Apply All Overrides %#a")]
    
    // 2. Binds the M4 mouse button globally.
    // Unity's mouse inputs are 0-indexed: 0=Left, 1=Right, 2=Middle, 3=M4 (Back button).
    [Shortcut("Prefab/Apply All Overrides", KeyCode.Mouse3)]
    public static void ApplyAllPrefabOverrides()
    {
        GameObject selectedGO = Selection.activeGameObject;

        // Fail silently here instead of throwing a warning.
        // Because M4 is a common button, you might click it accidentally. 
        // We don't want to spam your console with warnings every time you do!
        if (selectedGO == null || !PrefabUtility.IsPartOfPrefabInstance(selectedGO))
        {
            return;
        }

        GameObject prefabRoot = PrefabUtility.GetNearestPrefabInstanceRoot(selectedGO);

        if (prefabRoot != null)
        {
            PrefabUtility.ApplyPrefabInstance(prefabRoot, InteractionMode.UserAction);
            Debug.Log($"<b>Success:</b> Applied all overrides to prefab '{prefabRoot.name}'.");
        }
    }

    // Validation strictly for the top dropdown menu (greys it out if no prefab is selected)
    [MenuItem("Tools/Prefab/Apply All Overrides %#a", true)]
    public static bool ValidateApplyAllPrefabOverrides()
    {
        GameObject selectedGO = Selection.activeGameObject;
        return selectedGO != null && PrefabUtility.IsPartOfPrefabInstance(selectedGO);
    }
}