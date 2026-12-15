#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public static class GardenWeatherSetup
{
    private const string ScenePath = "Assets/Scenes/GardenManager.unity";
    private const string ProfileFolder = "Assets/Weather";
    private const string SunnyPath = ProfileFolder + "/SunnyGarden.asset";
    private const string CloudyPath = ProfileFolder + "/CloudyGarden.asset";

    [MenuItem("GardenManager/Weather/Setup Sunny + Cloudy + Rain")]
    public static void Setup()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Exit Play mode before editing the scene.");
            return;
        }

        Scene scene = EditorSceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            scene = EditorSceneManager.OpenScene(ScenePath);
        }

        var root = GameObject.Find("Garden Weather");
        if (root == null) root = new GameObject("Garden Weather");

        var controller = root.GetComponent<GardenWeatherController>();
        if (controller == null) controller = root.AddComponent<GardenWeatherController>();

        VolumeProfile sunny = AssetDatabase.LoadAssetAtPath<VolumeProfile>(SunnyPath);
        VolumeProfile cloudy = AssetDatabase.LoadAssetAtPath<VolumeProfile>(CloudyPath);
        if (sunny == null || cloudy == null)
        {
            Debug.LogError("Missing Weather profiles. Reimport Assets/Weather.");
            return;
        }

        var sunnyVolume = CreateVolume(root.transform, "Sunny Volume", sunny);
        var cloudyVolume = CreateVolume(root.transform, "Cloudy Volume", cloudy);

        // Disable the scene's old volume to prevent two profiles stacking.
        var old = GameObject.Find("Global Volume");
        if (old != null)
        {
            var volume = old.GetComponent<Volume>();
            if (volume != null) volume.enabled = false;
        }

        Light light = null;
        var sceneLight = GameObject.Find("Directional Light");
        if (sceneLight != null) light = sceneLight.GetComponent<Light>();
        if (light == null)
        {
            var lightObject = new GameObject("Garden Sun");
            light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
        }

        var resources = Object.FindFirstObjectByType<ResourceManager>(FindObjectsInactive.Include);
        var particles = resources.rain.GetComponent<ParticleSystem>();
        controller.Configure(sunnyVolume, cloudyVolume, light, particles, null);
        controller.Mode = GardenWeatherController.WeatherMode.Sunny;

        EditorUtility.SetDirty(controller);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Garden Weather installed. Select 'Garden Weather' and use Sunny/Cloudy buttons in the Inspector.");
    }

    private static Volume CreateVolume(Transform parent, string name, VolumeProfile profile)
    {
        var child = parent.Find(name);
        var obj = child != null ? child.gameObject : new GameObject(name);
        obj.transform.SetParent(parent, false);
        var volume = obj.GetComponent<Volume>();
        if (volume == null) volume = obj.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 10f;
        volume.sharedProfile = profile;
        return volume;
    }

    [MenuItem("GardenManager/Weather/Sunny")]
    private static void Sunny() => SetMode(GardenWeatherController.WeatherMode.Sunny);

    [MenuItem("GardenManager/Weather/Cloudy + Rain")]
    private static void Cloudy() => SetMode(GardenWeatherController.WeatherMode.Cloudy);

    private static void SetMode(GardenWeatherController.WeatherMode mode)
    {
        var obj = GameObject.Find("Garden Weather");
        var controller = obj != null ? obj.GetComponent<GardenWeatherController>() : null;
        if (controller == null)
        {
            Debug.LogWarning("Run GardenManager/Weather/Setup Sunny + Cloudy + Rain first.");
            return;
        }
        Undo.RecordObject(controller, "Change Garden Weather");
        controller.Mode = mode;
        EditorUtility.SetDirty(controller);
        EditorSceneManager.MarkSceneDirty(controller.gameObject.scene);
    }
}

[CustomEditor(typeof(GardenWeatherController))]
public class GardenWeatherControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.Space();
        var controller = (GardenWeatherController)target;
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Sunny"))
        {
            Undo.RecordObject(controller, "Sunny Garden");
            controller.SetSunny();
            EditorUtility.SetDirty(controller);
            EditorSceneManager.MarkSceneDirty(controller.gameObject.scene);
        }
        if (GUILayout.Button("Cloudy + Rain"))
        {
            Undo.RecordObject(controller, "Cloudy Garden");
            controller.SetCloudy();
            EditorUtility.SetDirty(controller);
            EditorSceneManager.MarkSceneDirty(controller.gameObject.scene);
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.HelpBox("Preview post processing requires the Scene View Post Processing toggle. Select Rain in the scene to preview particles.", MessageType.Info);
    }
}
#endif
