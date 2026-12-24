using UnityEngine;

namespace IslandEmpire {
    public static class IslandGenerator {
        static Material Make(Color c, float smooth = 0.1f) {
            var m = new Material(Shader.Find("Standard")); m.color = c;
            m.SetFloat("_Glossiness", smooth); return m;
        }

        public static void Generate(Transform parent) {
            var sand = Make(new Color(0.88f, 0.78f, 0.57f));
            var grass = Make(new Color(0.19f, 0.43f, 0.22f));
            var darkGrass = Make(new Color(0.10f, 0.29f, 0.16f));
            var rock = Make(new Color(0.34f, 0.37f, 0.34f));
            var trunk = Make(new Color(0.35f, 0.20f, 0.10f));
            var leaf = Make(new Color(0.08f, 0.35f, 0.19f));

            // Soft, irregular island silhouette made from overlapping flattened forms.
            CreateSphere(parent, "Island Sand Base", new Vector3(0, -0.1f, 0), new Vector3(15, 1.05f, 12), sand);
            CreateSphere(parent, "Island Green Interior", new Vector3(0, 0.15f, 0), new Vector3(12.8f, 1.0f, 10.0f), grass);
            CreateSphere(parent, "Northern Ridge", new Vector3(1.0f, 0.55f, 4.1f), new Vector3(5.5f, 2.5f, 3.2f), darkGrass);
            CreateSphere(parent, "Western Hill", new Vector3(-5.4f, 0.45f, 1.8f), new Vector3(3.2f, 1.8f, 4.2f), grass);
            CreateSphere(parent, "Eastern Hill", new Vector3(5.4f, 0.5f, 2.0f), new Vector3(3.2f, 2.0f, 3.6f), darkGrass);
            CreateSphere(parent, "Rocky Peak", new Vector3(1.2f, 2.2f, 4.3f), new Vector3(2.2f, 2.3f, 2.0f), rock);

            // Beach coves and scattered boulders.
            for (int i = 0; i < 34; i++) {
                float a = i * Mathf.PI * 2f / 34f;
                float x = Mathf.Cos(a) * Random.Range(10.2f, 12.4f);
                float z = Mathf.Sin(a) * Random.Range(8.0f, 10.1f);
                if (Random.value < .55f) CreateSphere(parent, "Shore Boulder", new Vector3(x, 0.05f, z),
                    Vector3.one * Random.Range(.25f, .8f), rock);
            }

            // Palm groves around the perimeter; keep central building area open.
            for (int i = 0; i < 42; i++) {
                float a = Random.Range(0f, Mathf.PI * 2f);
                float r = Random.Range(7.7f, 10.5f);
                float x = Mathf.Cos(a) * r;
                float z = Mathf.Sin(a) * r * .78f;
                if (Mathf.Abs(x) < 4.5f && Mathf.Abs(z) < 3.8f) continue;
                CreatePalm(parent, new Vector3(x, .35f, z), trunk, leaf);
            }
            // Small tropical islets in the distance.
            for (int i = 0; i < 5; i++) {
                float x = (i - 2) * 24f + Random.Range(-3, 3);
                float z = Random.Range(23f, 34f);
                CreateSphere(parent, "Distant Islet", new Vector3(x, -.1f, z),
                    new Vector3(Random.Range(3,5), .55f, Random.Range(2,4)), sand);
                CreateSphere(parent, "Distant Green", new Vector3(x, .15f, z),
                    new Vector3(2.5f, .5f, 2f), grass);
            }
        }

        static void CreatePalm(Transform p, Vector3 pos, Material bark, Material leaves) {
            var root = new GameObject("Palm Tree"); root.transform.SetParent(p); root.transform.position = pos;
            var t = GameObject.CreatePrimitive(PrimitiveType.Cylinder); t.transform.SetParent(root.transform);
            t.transform.localPosition = new Vector3(0, 1.45f, 0); t.transform.localScale = new Vector3(.22f, 1.55f, .22f);
            t.transform.localRotation = Quaternion.Euler(0, 0, Random.Range(-7f, 7f)); t.GetComponent<Renderer>().sharedMaterial = bark;
            for (int j = 0; j < 7; j++) {
                var f = GameObject.CreatePrimitive(PrimitiveType.Sphere); f.transform.SetParent(root.transform);
                float a = j * Mathf.PI * 2f / 7f;
                f.transform.localPosition = new Vector3(Mathf.Cos(a)*.95f, 2.95f + Mathf.Sin(j*2f)*.12f, Mathf.Sin(a)*.95f);
                f.transform.localScale = new Vector3(.25f, .12f, 1.25f);
                f.transform.localRotation = Quaternion.Euler(0, -a * Mathf.Rad2Deg, -25);
                f.GetComponent<Renderer>().sharedMaterial = leaves;
            }
        }

        static void CreateSphere(Transform p, string name, Vector3 pos, Vector3 scale, Material mat) {
            var g = GameObject.CreatePrimitive(PrimitiveType.Sphere); g.name = name;
            g.transform.SetParent(p); g.transform.position = pos; g.transform.localScale = scale;
            g.GetComponent<Renderer>().sharedMaterial = mat;
        }
    }
}
