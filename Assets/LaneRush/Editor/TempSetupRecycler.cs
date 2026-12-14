using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class TempSetupRecycler
{
    [MenuItem("Lane Rush/Setup Road Recycler")]
    public static void Setup()
    {
        var scene = EditorSceneManager.GetActiveScene();
        var car = GameObject.Find("Vehicle");
        var road = GameObject.Find("CityRoad");
        var scenery = GameObject.Find("CityScenery");
        if (scene.name != "LaneRush" || car == null || road == null || scenery == null)
        {
            EditorUtility.DisplayDialog("Lane Rush", "Open LaneRush and add the city scenery first.", "OK");
            return;
        }
        foreach (var root in scene.GetRootGameObjects())
            if (root.name == "RoadRecycler") Object.DestroyImmediate(root);

        var go = new GameObject("RoadRecycler");
        var r = go.AddComponent<RoadRecycler>();
        r.car = car.transform;
        r.groups = new Transform[] {
            road.transform,
            scenery.transform.Find("Sidewalks"),
            scenery.transform.Find("Buildings"),
            scenery.transform.Find("Props") };

        Selection.activeGameObject = go;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Lane Rush: road recycler set up.");
    }
}
