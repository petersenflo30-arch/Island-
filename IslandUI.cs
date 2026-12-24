using UnityEngine;

namespace IslandEmpire {
    public class IslandUI : MonoBehaviour {
        public static bool PointerOverUI;
        BuildingManager bm;
        GameManager gm;
        bool buildOpen=true;
        GUIStyle panel, button, title, small;
        void Start() { bm=FindObjectOfType<BuildingManager>(); gm=GameManager.I; }
        void InitStyles() {
            if(panel!=null)return;
            panel=new GUIStyle(GUI.skin.box); panel.normal.background=Tex(new Color(.035f,.10f,.13f,.88f)); panel.padding=new RectOffset(12,12,10,10);
            button=new GUIStyle(GUI.skin.button); button.fontSize=14; button.fontStyle=FontStyle.Bold; button.normal.textColor=Color.white;
            button.normal.background=Tex(new Color(.10f,.35f,.38f,.96f)); button.hover.background=Tex(new Color(.15f,.48f,.48f,1));
            title=new GUIStyle(GUI.skin.label); title.fontSize=18; title.fontStyle=FontStyle.Bold; title.normal.textColor=Color.white;
            small=new GUIStyle(GUI.skin.label); small.fontSize=12; small.normal.textColor=new Color(.8f,.9f,.9f);
        }
        Texture2D Tex(Color c) { var t=new Texture2D(1,1); t.SetPixel(0,0,c); t.Apply(); return t; }
        void OnGUI() {
            InitStyles();
            float s=Mathf.Clamp(Screen.width/900f,.72f,1.2f);
            GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(s,s,1));
            float w=Screen.width/s,h=Screen.height/s;
            GUI.Box(new Rect(12,12,Mathf.Min(w-24,650),58),GUIContent.none,panel);
            GUI.Label(new Rect(26,18,220,25),"ISLAND EMPIRE",title);
            var st=gm!=null?gm.State:new GameState();
            GUI.Label(new Rect(26,43,610,22),$"LEVEL {st.level}   ◈ {st.coins:N0}   ◆ {st.gems}   Bewohner {st.population}   Zufriedenheit {st.happiness}%",small);

            float bw=buildOpen?Mathf.Min(310,w-24):190;
            GUI.Box(new Rect(12,h-174,bw,160),GUIContent.none,panel);
            if(GUI.Button(new Rect(24,h-162,130,30),buildOpen?"BAUMENÜ −":"BAUMENÜ +",button)) buildOpen=!buildOpen;
            if(buildOpen) {
                string[] names={"Holzhütte 150","Wohnhaus 300","Bauernhof 420","Laden 500","Strandcafé 650"};
                for(int i=0;i<names.Length;i++) {
                    int col=i%2,row=i/2;
                    if(GUI.Button(new Rect(24+col*137,h-124+row*34,130,30),names[i],button)) bm.BeginPlace(i);
                }
                GUI.Label(new Rect(24,h-52,bw-35,20),"Gebäude antippen → Insel antippen",small);
            }

            if(bm!=null && bm.Selected!=null) {
                GUI.Box(new Rect(w-214,82,202,150),GUIContent.none,panel);
                GUI.Label(new Rect(w-200,90,180,25),bm.Selected.Def.title,title);
                GUI.Label(new Rect(w-200,118,180,20),$"Stufe {bm.Selected.level}  •  +{bm.Selected.Def.income}/Tick",small);
                if(GUI.Button(new Rect(w-200,146,178,28),"DREHEN",button)) bm.RotateSelected();
                if(GUI.Button(new Rect(w-200,178,86,28),"UPGRADE",button)) bm.UpgradeSelected();
                if(GUI.Button(new Rect(w-108,178,86,28),"ABREISSEN",button)) bm.DemolishSelected();
            }
            if(bm!=null && bm.placingIndex>=0) {
                GUI.Box(new Rect(w*.5f-135,78,270,42),GUIContent.none,panel);
                GUI.Label(new Rect(w*.5f-120,87,250,25),"BAUPLATZ ANTIPPEN  •  ESC = ABBRUCH",small);
            }
            if(GUI.Button(new Rect(w-126,h-58,112,42),"SPEICHERN",button)) FindObjectOfType<SaveManager>().Save();
            GUI.Label(new Rect(w-250,h-25,235,20),"Einnahmen werden alle 15 Sek. verbucht",small);
            PointerOverUI=Event.current.type==EventType.MouseDown && GUIUtility.hotControl!=0;
        }
    }
}
