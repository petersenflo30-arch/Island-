using UnityEngine;
using System.Collections.Generic;

namespace IslandEmpire {
    public class BuildingManager : MonoBehaviour {
        public readonly List<Building> Buildings = new List<Building>();
        public Building Selected;
        public BuildingDef[] Catalog;
        public int placingIndex = -1;
        Material previewMat;

        void Awake() {
            Catalog = new BuildingDef[] {
                new BuildingDef("hut","Holzhütte",150,12,2,2,new Vector3(1.6f,1.3f,1.6f),new Color(.60f,.34f,.16f)),
                new BuildingDef("home","Wohnhaus",300,22,4,5,new Vector3(2.0f,2.0f,1.8f),new Color(.85f,.78f,.60f)),
                new BuildingDef("farm","Bauernhof",420,38,7,3,new Vector3(2.6f,1.1f,2.4f),new Color(.48f,.62f,.28f)),
                new BuildingDef("shop","Kleiner Laden",500,55,12,2,new Vector3(2.2f,1.8f,2.0f),new Color(.28f,.55f,.68f)),
                new BuildingDef("cafe","Strandcafé",650,78,18,4,new Vector3(2.8f,1.7f,2.2f),new Color(.78f,.48f,.28f))
            };
            previewMat = new Material(Shader.Find("Standard")); previewMat.color = new Color(.2f,1f,.3f,.45f);
        }
        void Update() {
            if (placingIndex >= 0) {
                Ray r = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(r, out RaycastHit hit, 300f)) {
                    Vector3 p = hit.point; p.y = .8f;
                    if (Input.GetMouseButtonDown(0) && !IslandUI.PointerOverUI) Place(p);
                }
                if (Input.GetKeyDown(KeyCode.Escape)) placingIndex = -1;
            } else if (Input.GetMouseButtonDown(0) && !IslandUI.PointerOverUI) {
                Ray r = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(r, out RaycastHit hit, 300f)) {
                    var b = hit.collider.GetComponentInParent<Building>();
                    Select(b);
                } else Select(null);
            }
        }
        public void BeginPlace(int index) { placingIndex = index; Select(null); }
        public void Place(Vector3 pos) {
            if (placingIndex < 0 || placingIndex >= Catalog.Length) return;
            var d = Catalog[placingIndex];
            if (Mathf.Abs(pos.x) > 10.5f || Mathf.Abs(pos.z) > 8.5f) return;
            if (!GameManager.I.Spend(d.cost)) { placingIndex = -1; return; }
            var go = new GameObject(d.title); go.transform.position = pos;
            var b = go.AddComponent<Building>(); b.Def = d;
            CreateModel(go.transform, d);
            Buildings.Add(b); Select(b); placingIndex = -1;
            GameManager.I.State.xp += 20;
            FindObjectOfType<SaveManager>().Save();
        }
        void CreateModel(Transform root, BuildingDef d) {
            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Building Model"; body.transform.SetParent(root);
            body.transform.localPosition = new Vector3(0,d.size.y*.5f,0); body.transform.localScale = d.size;
            var mat = new Material(Shader.Find("Standard")); mat.color = d.color;
            body.GetComponent<Renderer>().sharedMaterial = mat;
            var roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.name = "Roof"; roof.transform.SetParent(root);
            roof.transform.localPosition = new Vector3(0,d.size.y + .12f,0);
            roof.transform.localScale = new Vector3(d.size.x*1.12f,.25f,d.size.z*1.12f);
            var rm = new Material(Shader.Find("Standard")); rm.color = new Color(.22f,.19f,.17f);
            roof.GetComponent<Renderer>().sharedMaterial = rm;
            bCollider(root);
            var main = body.GetComponent<Renderer>();
            root.GetComponent<Building>().MainRenderer = main;
        }
        void bCollider(Transform root) { /* primitive colliders are retained for selection */ }
        public void Select(Building b) {
            if (Selected) Selected.SetSelected(false);
            Selected = b;
            if (Selected) Selected.SetSelected(true);
        }
        public void RotateSelected() { if (Selected) Selected.transform.Rotate(0,90,0); }
        public void UpgradeSelected() { if (Selected) Selected.Upgrade(); }
        public void DemolishSelected() {
            if (!Selected) return;
            Buildings.Remove(Selected); Destroy(Selected.gameObject); Selected = null;
            GameManager.I.AddCoins(50); FindObjectOfType<SaveManager>().Save();
        }
        public void Restore(string id, Vector3 pos, float yaw, int level) {
            int i = System.Array.FindIndex(Catalog, x => x.id == id);
            if (i < 0) return;
            var d = Catalog[i]; var go = new GameObject(d.title); go.transform.position = pos; go.transform.rotation = Quaternion.Euler(0,yaw,0);
            var b = go.AddComponent<Building>(); b.Def = d; b.level = level; CreateModel(go.transform,d);
            go.transform.localScale = Vector3.one * (1f + (level-1)*.08f); Buildings.Add(b);
        }
    }
}
