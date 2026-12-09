using UnityEngine;
using UnityEngine.Rendering;

// Small demonstration of lighting, fog, post-processing and weather in one scene.
[ExecuteAlways]
public sealed class GardenWeatherController : MonoBehaviour
{
    public enum WeatherMode { Sunny, Cloudy }

    [SerializeField] private WeatherMode mode = WeatherMode.Sunny;
    [SerializeField] private Volume sunnyVolume;
    [SerializeField] private Volume cloudyVolume;
    [SerializeField] private Light directionalLight;
    [SerializeField] private ParticleSystem rain;
    [SerializeField] private Camera followCamera;

    public WeatherMode Mode
    {
        get => mode;
        set { mode = value; Apply(); }
    }

    private void OnEnable()
    {
        if (Application.isPlaying) Apply();
    }

    private void LateUpdate()
    {
        if (!Application.isPlaying || rain == null || !rain.gameObject.activeInHierarchy)
            return;

        if (followCamera != null)
            rain.transform.position = followCamera.transform.position + Vector3.up * 10f;
    }

    // Called by the scene's rain bootstrap after it has created the particles.
    public void RegisterRain(ParticleSystem particleSystem)
    {
        rain = particleSystem;
        Apply();
    }

    public void SetSunny() => Mode = WeatherMode.Sunny;
    public void SetCloudy() => Mode = WeatherMode.Cloudy;

    public void Apply()
    {
        bool sunny = mode == WeatherMode.Sunny;
        if (sunnyVolume != null) { sunnyVolume.enabled = sunny; sunnyVolume.weight = sunny ? 1f : 0f; }
        if (cloudyVolume != null) { cloudyVolume.enabled = !sunny; cloudyVolume.weight = sunny ? 0f : 1f; }

        if (directionalLight != null)
        {
            directionalLight.color = sunny ? new Color(1f, 0.93f, 0.78f) : new Color(0.78f, 0.85f, 0.96f);
            directionalLight.intensity = sunny ? 1.65f : 0.72f;
            directionalLight.transform.rotation = Quaternion.Euler(sunny ? new Vector3(44f, -32f, 0f) : new Vector3(65f, -18f, 0f));
        }

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = sunny ? new Color(0.84f, 0.91f, 0.88f) : new Color(0.61f, 0.69f, 0.75f);
        RenderSettings.fogDensity = sunny ? 0.003f : 0.025f;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = sunny ? new Color(0.75f, 0.83f, 0.87f) : new Color(0.38f, 0.46f, 0.55f);
        RenderSettings.ambientEquatorColor = sunny ? new Color(0.59f, 0.64f, 0.56f) : new Color(0.36f, 0.41f, 0.46f);
        RenderSettings.ambientGroundColor = sunny ? new Color(0.37f, 0.33f, 0.27f) : new Color(0.22f, 0.26f, 0.29f);
        DynamicGI.UpdateEnvironment();

        if (rain != null)
        {
            if (sunny)
            {
                if (rain.isPlaying) rain.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
            else if (Application.isPlaying && !rain.isPlaying)
            {
                rain.Play(true);
            }
        }
    }

#if UNITY_EDITOR
    public void Configure(Volume sunny, Volume cloudy, Light sun, ParticleSystem particles, Camera camera)
    {
        sunnyVolume = sunny;
        cloudyVolume = cloudy;
        directionalLight = sun;
        rain = particles;
        followCamera = camera;
    }
#endif
}
