using UnityEngine;
using UnityEngine.Rendering;

// The Rain object is saved in GardenManager.unity. This component builds its
// particles on Play, so no editor setup step is required.
[DefaultExecutionOrder(-200)]
[DisallowMultipleComponent]
public sealed class GardenSceneRain : MonoBehaviour
{
    private Material runtimeMaterial;
    private Texture2D runtimeTexture;

    private void Awake()
    {
        if (!Application.isPlaying) return;

        ParticleSystem rain = GetComponent<ParticleSystem>();
        if (rain == null) rain = gameObject.AddComponent<ParticleSystem>();

        var main = rain.main;
        main.loop = true;
        main.duration = 4f;
        main.playOnAwake = false;
        main.startLifetime = 1.6f;
        main.startSpeed = 0f;
        main.startSize = 0.055f;
        main.startColor = new Color(0.75f, 0.86f, 1f, 0.75f);
        main.maxParticles = 3200;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = rain.emission;
        emission.enabled = true;
        emission.rateOverTime = 500f;

        var shape = rain.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(24f, 0.2f, 18f);

        var velocity = rain.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        velocity.x = 0.6f;
        velocity.y = -14f;

        var renderer = rain.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Stretch;
        renderer.lengthScale = 4f;
        renderer.velocityScale = 0.025f;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        // A slim procedural texture makes recognizable transparent rain
        // streaks without requiring students to import textures.
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
        if (shader != null)
        {
            runtimeMaterial = new Material(shader) { name = "Garden Rain (Runtime)" };
            runtimeTexture = new Texture2D(8, 64, TextureFormat.RGBA32, false)
            {
                name = "Garden Rain Streak (Runtime)",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            for (int y = 0; y < 64; y++)
            {
                float vertical = Mathf.Sin(Mathf.PI * (y + 0.5f) / 64f);
                for (int x = 0; x < 8; x++)
                {
                    float horizontal = (x - 3.5f) / 3.5f;
                    float alpha = Mathf.Pow(Mathf.Max(0f, 1f - horizontal * horizontal), 3f) * vertical;
                    runtimeTexture.SetPixel(x, y, new Color(0.84f, 0.93f, 1f, alpha * 0.65f));
                }
            }
            runtimeTexture.Apply();

            if (runtimeMaterial.HasProperty("_Surface")) runtimeMaterial.SetFloat("_Surface", 1f);
            if (runtimeMaterial.HasProperty("_Blend")) runtimeMaterial.SetFloat("_Blend", 0f);
            if (runtimeMaterial.HasProperty("_SrcBlend")) runtimeMaterial.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            if (runtimeMaterial.HasProperty("_DstBlend")) runtimeMaterial.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            if (runtimeMaterial.HasProperty("_ZWrite")) runtimeMaterial.SetFloat("_ZWrite", 0f);
            runtimeMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            runtimeMaterial.renderQueue = (int)RenderQueue.Transparent;
            if (runtimeMaterial.HasProperty("_BaseMap")) runtimeMaterial.SetTexture("_BaseMap", runtimeTexture);
            if (runtimeMaterial.HasProperty("_MainTex")) runtimeMaterial.SetTexture("_MainTex", runtimeTexture);
            renderer.sharedMaterial = runtimeMaterial;
        }

        Camera camera = Camera.main;
        if (camera != null) transform.position = camera.transform.position + Vector3.up * 10f;

        rain.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var controller = GetComponentInParent<GardenWeatherController>();
        if (controller != null) controller.RegisterRain(rain);
        else Debug.LogWarning("Garden Scene Rain: GardenWeatherController not found in parent.");
    }

    private void OnDestroy()
    {
        if (runtimeMaterial != null) Destroy(runtimeMaterial);
        if (runtimeTexture != null) Destroy(runtimeTexture);
    }
}
