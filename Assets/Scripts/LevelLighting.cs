using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-10)]
public class LevelLighting : MonoBehaviour
{
    [Serializable]
    public struct LevelLook
    {
        public string mood;
        public Color sun;
        public float intensity;
        public Color ambient;
        public Color fog;
        public float fogDensity;
    }

    [SerializeField] Light sun;
    [SerializeField] LevelLook[] looks = new LevelLook[]
    {
        // 0: MainMenu
        new LevelLook
        {
            mood = "a room with the lights on",
            sun = new Color(1f, 1f, 1f),
            intensity = 0.60f,
            ambient = new Color(0.290f, 0.333f, 0.408f), // #4A5568
            fog = new Color(0.290f, 0.333f, 0.408f),
            fogDensity = 0f
        },
        // 1: Blockout_01 — Morning courtyard
        new LevelLook
        {
            mood = "morning",
            sun = new Color(1.000f, 0.914f, 0.784f), // #FFE9C8
            intensity = 1.10f,
            ambient = new Color(0.431f, 0.525f, 0.659f), // #6E86A8
            fog = new Color(0.604f, 0.663f, 0.745f),     // #9AA9BE
            fogDensity = 0.002f
        },
        // 2: Blockout_02 — Late afternoon
        new LevelLook
        {
            mood = "afternoon",
            sun = new Color(1.000f, 0.757f, 0.471f), // #FFC178
            intensity = 0.95f,
            ambient = new Color(0.353f, 0.420f, 0.549f), // #5A6B8C
            fog = new Color(0.753f, 0.706f, 0.620f),     // #C0B49E
            fogDensity = 0.005f
        },
        // 3: Blockout_03 — Night by the fire
        new LevelLook
        {
            mood = "night",
            sun = new Color(0.290f, 0.353f, 0.471f), // #4A5A78
            intensity = 0.28f,
            ambient = new Color(0.137f, 0.173f, 0.267f), // #232C44
            fog = new Color(0.055f, 0.075f, 0.110f),     // #0E131C
            fogDensity = 0.012f
        },
        // 4: Blockout_04 — Ice cavern
        new LevelLook
        {
            mood = "glacial",
            sun = new Color(0.749f, 0.902f, 1.000f), // #BFE6FF
            intensity = 0.55f,
            ambient = new Color(0.243f, 0.361f, 0.471f), // #3E5C78
            fog = new Color(0.086f, 0.196f, 0.290f),     // #16324A
            fogDensity = 0.020f
        },
        // 5: Blockout_05 — The storm
        new LevelLook
        {
            mood = "storm",
            sun = new Color(0.784f, 0.812f, 0.863f), // #C8CFDC
            intensity = 0.50f,
            ambient = new Color(0.333f, 0.376f, 0.431f), // #55606E
            fog = new Color(0.227f, 0.251f, 0.282f),     // #3A4048
            fogDensity = 0.028f
        },
        // 6: Credits
        new LevelLook
        {
            mood = "dusk",
            sun = new Color(1.000f, 0.850f, 0.720f),
            intensity = 0.65f,
            ambient = new Color(0.24f, 0.28f, 0.36f),
            fog = new Color(0.15f, 0.17f, 0.22f),
            fogDensity = 0.004f
        }
    };

    public float TargetSunIntensity { get; private set; }
    public Light Sun => sun;

    void Awake()
    {
        if (sun == null)
        {
            Light[] lights = FindObjectsByType<Light>(FindObjectsSortMode.None);
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i].type == LightType.Directional)
                {
                    sun = lights[i];
                    break;
                }
            }
        }

        if (looks == null || looks.Length == 0) return;

        int index = Mathf.Clamp(SceneManager.GetActiveScene().buildIndex, 0, looks.Length - 1);
        LevelLook look = looks[index];

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = look.ambient;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fog = look.fogDensity > 0f;
        RenderSettings.fogColor = look.fog;
        RenderSettings.fogDensity = look.fogDensity;

        TargetSunIntensity = look.intensity;
        if (sun != null)
        {
            sun.color = look.sun;
            sun.intensity = look.intensity;
        }
    }
}
