using UnityEditor;
using UnityEngine;

// One-time helper: keeps only the church from the BrokenVector pack, with URP materials. Delete after use.
public static class CleanupChurch
{
    [MenuItem("Lane Rush/Cleanup Church Pack")]
    static void Cleanup()
    {
        if (Application.isPlaying) { Debug.LogError("CleanupChurch: stop Play mode first"); return; }

        const string dir = "Assets/LaneRush/Church";
        if (!AssetDatabase.IsValidFolder(dir)) AssetDatabase.CreateFolder("Assets/LaneRush", "Church");

        // 1. Move the 3 files we need (moving keeps the links to them)
        Log(AssetDatabase.MoveAsset("Assets/BrokenVector/LowPolyBrickHouses/Models/Church.dae", dir + "/Church.dae"));
        Log(AssetDatabase.MoveAsset("Assets/BrokenVector/LowPolyBrickHouses/Palettes/Houses Colorscheme 2.png", dir + "/ChurchColors.png"));
        Log(AssetDatabase.MoveAsset("Assets/BrokenVector/LowPolyBrickHouses/Prefabs/Church.prefab", dir + "/Church.prefab"));

        // 2. New URP materials
        Shader lit = Shader.Find("Universal Render Pipeline/Lit");
        Material brick = new Material(lit);
        brick.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(dir + "/ChurchColors.png"));
        brick.SetFloat("_Smoothness", 0.1f);
        AssetDatabase.CreateAsset(brick, dir + "/ChurchBrick.mat");

        Material glass = new Material(lit);
        glass.SetColor("_BaseColor", new Color(0.55f, 0.75f, 0.95f));
        glass.SetFloat("_Smoothness", 0.8f);
        AssetDatabase.CreateAsset(glass, dir + "/ChurchGlass.mat");

        // 3. Put them on the church prefab and remove the pack's script from it
        GameObject root = PrefabUtility.LoadPrefabContents(dir + "/Church.prefab");
        foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
        {
            Material[] mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
                mats[i] = (mats[i] != null && mats[i].name.Contains("Glass")) ? glass : brick;
            r.sharedMaterials = mats;
        }
        foreach (MonoBehaviour mb in root.GetComponentsInChildren<MonoBehaviour>(true))
        {
            Debug.Log("CleanupChurch: removing script " + mb.GetType().Name);
            Object.DestroyImmediate(mb);
        }
        PrefabUtility.SaveAsPrefabAsset(root, dir + "/Church.prefab");
        PrefabUtility.UnloadPrefabContents(root);

        // 4. Delete the rest of the pack
        Log(AssetDatabase.DeleteAsset("Assets/BrokenVector") ? "" : "could not delete BrokenVector");
        Log(AssetDatabase.DeleteAsset("Assets/_TerrainAutoUpgrade") ? "" : "could not delete _TerrainAutoUpgrade");
        AssetDatabase.SaveAssets();
        Debug.Log("CleanupChurch: done");
    }

    static void Log(string result)
    {
        if (result != "") Debug.LogError("CleanupChurch: " + result);
    }
}
