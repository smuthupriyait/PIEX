using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class TempCityScenery
{
    const string P = "Assets/ithappy/Cartoon_City_Free/Prefabs/";

    static GameObject Place(string path, Transform parent, Vector3 localPos, float yRot)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(P + path + ".prefab");
        if (prefab == null) { Debug.LogWarning("Missing " + path); return null; }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.Euler(0, yRot, 0);
        return go;
    }

    // Moves a building sideways until its nearest edge is behind the sidewalk (|x| >= 23)
    static void PushBack(GameObject go, int side)
    {
        if (go == null) return;
        var rends = go.GetComponentsInChildren<Renderer>();
        if (rends.Length == 0) return;
        var b = rends[0].bounds;
        foreach (var r in rends) b.Encapsulate(r.bounds);
        float inner = side < 0 ? b.max.x : b.min.x;          // edge closest to the road
        float shift = side < 0 ? Mathf.Min(0, -23f - inner) : Mathf.Max(0, 23f - inner);
        go.transform.position += new Vector3(shift, 0, 0);
    }

    [MenuItem("Lane Rush/Add City Scenery")]
    public static void Build()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (scene.name != "LaneRush")
        {
            EditorUtility.DisplayDialog("Lane Rush", "Please open the LaneRush scene first.", "OK");
            return;
        }
        foreach (var root in scene.GetRootGameObjects())
            if (root.name == "CityScenery") Object.DestroyImmediate(root);   // safe to click again

        var scenery = new GameObject("CityScenery").transform;
        scenery.position = new Vector3(0, -2.1f, 0);   // same height as CityRoad
        var sidewalks = new GameObject("Sidewalks").transform; sidewalks.SetParent(scenery, false);
        var buildings = new GameObject("Buildings").transform; buildings.SetParent(scenery, false);
        var props = new GameObject("Props").transform; props.SetParent(scenery, false);

        string[] houses = {
            "Buildings/Eco_Building_Grid", "Buildings/Regular_Building_TwistedTower_Large",
            "Buildings/Eco_Building_Slope", "Buildings/Eco_Building_Terrace" };

        for (int i = 0; i < 14; i++)
        {
            float z = i * 15f;
            // Sidewalk tiles on both sides of the road
            Place("Sidewalks/Set_B_Tiles_09", sidewalks, new Vector3(-15, 0, z), 0);
            Place("Sidewalks/Set_B_Tiles_09", sidewalks, new Vector3(15, 0, z), 180);

            // A building every second tile, alternating sides, facing the road
            if (i % 2 == 0)
            {
                PushBack(Place(houses[(i / 2) % houses.Length], buildings, new Vector3(-28, 0, z), 90), -1);
                PushBack(Place(houses[(i / 2 + 2) % houses.Length], buildings, new Vector3(28, 0, z + 15), -90), 1);
            }

            // Trees along the sidewalks
            if (i % 2 == 1)
            {
                Place("Vegetation/Palm_03", props, new Vector3(-9.5f, 0, z), 0);
                Place("Vegetation/Bush_10", props, new Vector3(9.5f, 0, z), 0);
            }

            // Traffic lights every few tiles
            if (i % 4 == 2)
            {
                Place("Props/traffic_light_001", props, new Vector3(-8.5f, 0, z), 90);
                Place("Props/traffic_light_001", props, new Vector3(8.5f, 0, z), -90);
            }
        }

        // Lighting like the demo scene: soft flat ambient light and a warm sun
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.756f, 0.787f, 0.849f);
        foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (light.type == LightType.Directional) light.color = new Color(1f, 0.957f, 0.839f);

        // Reconnect the road recycler to the new groups
        var recycler = Object.FindFirstObjectByType<RoadRecycler>();
        var road = GameObject.Find("CityRoad");
        if (recycler != null && road != null)
            recycler.groups = new Transform[] { road.transform, sidewalks, buildings, props };

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Lane Rush: city scenery added.");
    }
}
