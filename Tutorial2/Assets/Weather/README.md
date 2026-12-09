# Garden Weather — sunny and cloudy URP demo

Project: Unity 6000.6, URP 17.6. Scene: `Assets/Scenes/GardenManager.unity`.

1. Open the **GardenManager** scene.
2. Run **GardenManager > Weather > Setup Sunny + Cloudy + Rain** once.
   This installs two global Volumes, connects the scene Directional Light, creates the rain Particle System, disables the previous Global Volume to avoid double post processing, and saves the scene.
3. Select **Garden Weather** in Hierarchy. Press **Sunny** or **Cloudy + Rain** in its Inspector. You can also use **GardenManager > Weather** menu.
4. To see the animated rain, enter Play mode. To preview color grading and bloom in Scene View, enable **Post Processing** in Scene View effects.

Assets committed: `SunnyGarden.asset`, `CloudyGarden.asset`. They include **Tonemapping**, **Bloom**, and **Color Adjustments**. They are separate and editable.

Sunny: warm strong directional light, bright colors, gentle bloom, light fog.
Cloudy: softer cool light, desaturated image, denser fog, follow-camera rainfall.

The fog, ambient illumination and light are handled by `GardenWeatherController` because those settings are not ordinary URP Volume overrides. Rain is made from Unity particles with no external textures required. The demonstration does not modify plant scripts or prefabs.

Notes:
- In Scene View, rain starts only in Play mode. Weather color/fog/light can be previewed via the Inspector buttons without Play.
- If a specific camera does not have URP post-processing enabled, activate **Render Post-processing** on that camera.
- Shader and visual appearance should be verified in the Unity Editor; this repository change cannot run the Unity Editor itself.

## Direct scene rain toggle (no weather switch needed)

The `GardenManager.unity` scene now includes a disabled root object **Rain (Toggle In Hierarchy)**.
Enable its GameObject checkbox in the Hierarchy and enter Play mode to see rain, or leave
it disabled for dry weather. It follows the main camera automatically.

This **does not require** running the weather setup menu, selecting a profile, or
using the weather controller. Rain is generated from particles on Play when active.
Both URP Volume profiles remain available as independent assets if you want to compare
sunny and cloudy settings.
