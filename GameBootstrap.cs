using UnityEngine;

namespace IslandEmpire {
    public class GameBootstrap : MonoBehaviour {
        void Awake() {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            if (FindObjectOfType<GameManager>() != null) return;

            var systems = new GameObject("Island Empire Systems");
            var game = systems.AddComponent<GameManager>();
            systems.AddComponent<BuildingManager>();
            systems.AddComponent<SaveManager>();
            systems.AddComponent<IslandUI>();
            CreateWorld();
            game.Initialize();
        }

        void CreateWorld() {
            var world = new GameObject("Island World");
            IslandGenerator.Generate(world.transform);

            var water = GameObject.CreatePrimitive(PrimitiveType.Plane);
            water.name = "Ocean";
            water.transform.position = new Vector3(0, -0.55f, 0);
            water.transform.localScale = new Vector3(30, 1, 30);
            water.GetComponent<Renderer>().sharedMaterial = Mat(new Color(0.02f, 0.48f, 0.66f, 1), 0.78f);

            var sun = new GameObject("Tropical Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.15f;
            sun.transform.rotation = Quaternion.Euler(48, -32, 0);
            RenderSettings.ambientLight = new Color(0.55f, 0.62f, 0.68f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.55f, 0.75f, 0.78f);
            RenderSettings.fogDensity = 0.0025f;
            Camera cam = Camera.main;
            if (cam == null) {
                var c = new GameObject("Main Camera");
                c.tag = "MainCamera";
                cam = c.AddComponent<Camera>();
                c.AddComponent<AudioListener>();
            }
            cam.fieldOfView = 48;
            cam.gameObject.AddComponent<IslandCamera>();
            cam.transform.position = new Vector3(0, 15, -20);
            cam.transform.LookAt(new Vector3(0, 0, 0));
        }

        static Material Mat(Color c, float smooth = 0.15f) {
            var m = new Material(Shader.Find("Standard"));
            m.color = c; m.SetFloat("_Glossiness", smooth); return m;
        }
    }
}
