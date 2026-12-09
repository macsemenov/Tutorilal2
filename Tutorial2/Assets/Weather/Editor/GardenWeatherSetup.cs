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

        var particles = CreateRain(root.transform);
        var camera = Camera.main;
        controller.Configure(sunnyVolume, cloudyVolume, light, particles, camera);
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

    private static ParticleSystem CreateRain(Transform parent)
    {
        var child = parent.Find("Rain");
        var obj = child != null ? child.gameObject : new GameObject("Rain");
        obj.transform.SetParent(parent, false);

        var system = obj.GetComponent<ParticleSystem>();
        if (system == null) system = obj.AddComponent<ParticleSystem>();

        var main = system.main;
        main.loop = true;
        main.playOnAwake = false;
        main.duration = 4;
        main.startLifetime = 1.55f;
        main.startSpeed = 12f;
        main.startSize = 0.052f;
        main.startColor = new Color(0.74f, 0.85f, 1f, 0.62f);
        main.maxParticles = 3000;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = system.emission;
        emission.enabled = true;
        emission.rateOverTime = 500f;

        var shape = system.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(23f, 0.2f, 17f);

        var velocity = system.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        velocity.x = 0.8f;

        var renderer = obj.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Stretch;
        renderer.lengthScale = 4.4f;
        renderer.velocityScale = 0.025f;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        const string materialPath = ProfileFolder + "/RainParticles.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
            if (shader != null)
            {
                material = new Material(shader) { name = "RainParticles" };
                // Transparent thin streaks, rather than opaque particle squares.
                material.SetFloat("_Surface", 1f);
                material.SetFloat("_Blend", 0f);
                material.SetFloat("_ZWrite", 0f);
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;

                const string texturePath = ProfileFolder + "/RainStreak.asset";
                Texture2D streak = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
                if (streak == null)
                {
                    streak = new Texture2D(8, 64, TextureFormat.RGBA32, false);
                    streak.name = "RainStreak";
                    streak.wrapMode = TextureWrapMode.Clamp;
                    for (int y = 0; y < 64; y++)
                    {
                        float longitudinal = Mathf.Sin(Mathf.PI * (y + 0.5f) / 64f);
                        for (int x = 0; x < 8; x++)
                        {
                            float u = (x - 3.5f) / 3.5f;
                            float alpha = Mathf.Pow(Mathf.Max(0f, 1f - u * u), 3f) * longitudinal * 0.75f;
                            streak.SetPixel(x, y, new Color(0.82f, 0.91f, 1f, alpha));
                        }
                    }
                    streak.Apply();
                    AssetDatabase.CreateAsset(streak, texturePath);
                }
                if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", streak);
                if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", Color.white);
                AssetDatabase.CreateAsset(material, materialPath);
            }
        }
        if (material != null) renderer.sharedMaterial = material;
        system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        return system;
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
        EditorGUILayout.HelpBox("Preview post processing requires the Scene View Post Processing toggle. Rain particles animate in Play mode.", MessageType.Info);
    }
}
#endif
