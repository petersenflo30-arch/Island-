using UnityEngine;
using System;
using System.IO;

namespace IslandEmpire {
    [Serializable] class BuildingSave { public string id; public float x,y,z,yaw; public int level; }
    [Serializable] class SaveData { public GameState state; public BuildingSave[] buildings; }

    public class SaveManager : MonoBehaviour {
        string PathName => System.IO.Path.Combine(Application.persistentDataPath, "island_empire_save.json");
        public void Save() {
            if (GameManager.I == null) return;
            var all = FindObjectsOfType<Building>();
            var data = new SaveData { state = GameManager.I.State, buildings = new BuildingSave[all.Length] };
            for (int i=0;i<all.Length;i++) {
                var b=all[i]; var p=b.transform.position;
                data.buildings[i]=new BuildingSave { id=b.Def.id,x=p.x,y=p.y,z=p.z,yaw=b.transform.eulerAngles.y,level=b.level };
            }
            File.WriteAllText(PathName, JsonUtility.ToJson(data,true));
        }
        public void Load() {
            if (!File.Exists(PathName)) return;
            try {
                var data=JsonUtility.FromJson<SaveData>(File.ReadAllText(PathName));
                if (data == null) return;
                GameManager.I.State = data.state ?? new GameState();
                var bm=FindObjectOfType<BuildingManager>();
                if (data.buildings != null) foreach(var b in data.buildings)
                    bm.Restore(b.id,new Vector3(b.x,b.y,b.z),b.yaw,b.level);
            } catch(Exception e) { Debug.LogWarning("Save could not be loaded: "+e.Message); }
        }
    }
}
