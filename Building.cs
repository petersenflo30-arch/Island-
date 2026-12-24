using UnityEngine;

namespace IslandEmpire {
    [System.Serializable] public class BuildingDef {
        public string id, title;
        public int cost, income, upkeep, population;
        public Vector3 size;
        public Color color;
        public BuildingDef(string i, string t, int c, int inc, int up, int pop, Vector3 s, Color col) {
            id=i; title=t; cost=c; income=inc; upkeep=up; population=pop; size=s; color=col;
        }
    }

    public class Building : MonoBehaviour {
        public BuildingDef Def;
        public int level = 1;
        public Renderer MainRenderer;
        public void SetSelected(bool selected) {
            if (MainRenderer) MainRenderer.material.SetFloat("_Emission", selected ? .18f : 0f);
        }
        public void Upgrade() {
            int cost = Def.cost * level;
            if (!GameManager.I.Spend(cost)) return;
            level++;
            transform.localScale = Def.size * (1f + (level-1)*.08f);
            GameManager.I.AddCoins(Def.income * 2);
            FindObjectOfType<SaveManager>().Save();
        }
    }
}
