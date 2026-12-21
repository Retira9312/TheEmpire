using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace TinyEmpire
{
    /// <summary>Playable, dependency-free vertical slice. All visuals are generated from Unity primitives.</summary>
    public sealed class TinyEmpireGame : MonoBehaviour
    {
        const int Size = 12;
        const float Cell = 1.15f;
        const int SaveVersion = 1;
        [Serializable] class Placed { public int kind, x, z; }
        [Serializable] class SaveData { public int version = SaveVersion; public int coins = 250; public int day = 1; public List<Placed> buildings = new List<Placed>(); }
        sealed class BuildingType { public string name; public int cost, income; public Color color; public float height; public BuildingType(string n,int c,int i,Color col,float h){name=n;cost=c;income=i;color=col;height=h;} }
        readonly BuildingType[] types = {
            new BuildingType("Home",50,3,new Color(.95f,.48f,.31f),.8f),
            new BuildingType("Shop",100,8,new Color(.25f,.65f,.92f),1.15f),
            new BuildingType("Park",75,1,new Color(.25f,.72f,.42f),.25f)
        };
        readonly Dictionary<Vector2Int, GameObject> buildings = new Dictionary<Vector2Int, GameObject>();
        readonly List<GameObject> citizens = new List<GameObject>();
        Material groundMat, gridMat;
        int coins = 250, selectedType, day = 1, population;
        float incomeTimer, eventTimer = 18f, eventEnds, citizenTimer;
        string status = "Tap a tile to build. Keep your citizens happy!";
        bool eventActive, showHelp = true;
        Camera cam;
        string SavePath => Path.Combine(Application.persistentDataPath, "tiny_empire_save.json");

        void Start() { Application.targetFrameRate = 60; BuildWorld(); LoadGame(); UpdatePopulation(); }
        void Update()
        {
            incomeTimer += Time.deltaTime;
            if (incomeTimer >= 5f) { incomeTimer -= 5f; int earned = 0; foreach (var kv in buildings) earned += types[GetKind(kv.Value)].income; coins += earned; if (earned > 0) status = "City income: +" + earned + " coins"; }
            eventTimer -= Time.deltaTime;
            if (!eventActive && eventTimer <= 0f) StartEvent();
            if (eventActive && Time.time >= eventEnds) { eventActive = false; status = "Tourist rush ended. Your city is growing!"; eventTimer = UnityEngine.Random.Range(35f, 55f); }
            citizenTimer += Time.deltaTime;
            if (citizenTimer > 2.5f) { citizenTimer = 0; MoveCitizens(); }
            if (Input.GetKeyDown(KeyCode.Escape)) SaveGame();
            HandlePointer();
        }
        void BuildWorld()
        {
            cam = Camera.main;
            if (!cam) { var c = new GameObject("Main Camera"); cam = c.AddComponent<Camera>(); c.tag = "MainCamera"; }
            cam.orthographic = true; cam.orthographicSize = 10.5f; cam.transform.position = new Vector3(9,-12,10); cam.transform.rotation = Quaternion.Euler(48,0,0); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.58f,.78f,.88f);
            var lightGo = new GameObject("Sun"); var light = lightGo.AddComponent<Light>(); light.type = LightType.Directional; light.intensity = 1.15f; lightGo.transform.rotation = Quaternion.Euler(50,-30,0);
            groundMat = Mat(new Color(.82f,.83f,.69f)); gridMat = Mat(new Color(.63f,.67f,.55f));
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube); ground.name="Island Ground"; ground.transform.position=new Vector3(0,-.18f,0); ground.transform.localScale=new Vector3(Size*Cell,.3f,Size*Cell); ground.GetComponent<Renderer>().sharedMaterial=groundMat;
            for(int x=0;x<Size;x++) for(int z=0;z<Size;z++) { var tile=GameObject.CreatePrimitive(PrimitiveType.Cube); tile.name=$"Tile_{x}_{z}"; tile.transform.position=CellPos(x,z); tile.transform.localScale=new Vector3(Cell-.035f,.035f,Cell-.035f); tile.GetComponent<Renderer>().sharedMaterial=Mat(((x+z)%2==0)?new Color(.74f,.79f,.62f):new Color(.69f,.76f,.58f)); }
            for(int i=0;i<5;i++) SpawnCitizen();
        }
        Material Mat(Color c) { var m=new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")); m.color=c; return m; }
        Vector3 CellPos(int x,int z) => new Vector3((x-(Size-1)/2f)*Cell,0,(z-(Size-1)/2f)*Cell);
        void HandlePointer()
        {
            if (!Input.GetMouseButtonDown(0)) return;
            if (EventSystemLikePointerOverUI()) return;
            Ray ray=cam.ScreenPointToRay(Input.mousePosition); if(!Physics.Raycast(ray,out RaycastHit hit,200f)) return;
            if(!hit.collider.gameObject.name.StartsWith("Tile_")) return;
            string[] p=hit.collider.gameObject.name.Split('_'); if(p.Length!=3) return;
            int x=int.Parse(p[1]), z=int.Parse(p[2]); Place(x,z);
        }
        bool EventSystemLikePointerOverUI() => Input.mousePosition.y < 190f; // HUD is anchored at the bottom.
        void Place(int x,int z)
        {
            var key=new Vector2Int(x,z); if(buildings.ContainsKey(key)){status="That tile is occupied.";return;}
            var t=types[selectedType]; if(coins<t.cost){status="Not enough coins for a "+t.name+".";return;}
            coins-=t.cost; var go=GameObject.CreatePrimitive(selectedType==2?PrimitiveType.Cylinder:PrimitiveType.Cube); go.name="Building_"+selectedType; go.transform.position=CellPos(x,z)+Vector3.up*(t.height/2f+.04f); go.transform.localScale=new Vector3(.76f,t.height,.76f); go.GetComponent<Renderer>().sharedMaterial=Mat(t.color);
            if(selectedType==0){var roof=GameObject.CreatePrimitive(PrimitiveType.Cube);roof.name="Roof";roof.transform.SetParent(go.transform,false);roof.transform.localPosition=new Vector3(0,.58f,0);roof.transform.localScale=new Vector3(1.05f,.18f,1.05f);roof.GetComponent<Renderer>().sharedMaterial=Mat(new Color(.48f,.25f,.22f));}
            buildings[key]=go; UpdatePopulation(); status=t.name+" built!"; SaveGame();
        }
        void StartEvent(){eventActive=true;eventEnds=Time.time+15f;coins+=60;status="TOURIST RUSH! +60 coins — the city is buzzing!";for(int i=0;i<3;i++)SpawnCitizen();}
        void SpawnCitizen(){var go=GameObject.CreatePrimitive(PrimitiveType.Capsule);go.name="Citizen";go.transform.localScale=new Vector3(.2f,.42f,.2f);go.GetComponent<Renderer>().sharedMaterial=Mat(new Color(UnityEngine.Random.Range(.25f,.9f),UnityEngine.Random.Range(.25f,.85f),UnityEngine.Random.Range(.3f,.9f)));go.transform.position=CellPos(UnityEngine.Random.Range(0,Size),UnityEngine.Random.Range(0,Size))+Vector3.up*.27f;citizens.Add(go);}
        void MoveCitizens(){foreach(var c in citizens){if(!c)continue;var target=CellPos(UnityEngine.Random.Range(0,Size),UnityEngine.Random.Range(0,Size))+Vector3.up*.27f;c.transform.position=Vector3.MoveTowards(c.transform.position,target,Cell*.7f);}}
        int GetKind(GameObject go){if(go.name=="Building_1")return 1;if(go.name=="Building_2")return 2;return 0;}
        void UpdatePopulation(){population=5+buildings.Count*2;while(citizens.Count<Mathf.Min(18,population))SpawnCitizen();}
        void SaveGame(){try{var d=new SaveData{coins=coins,day=day};foreach(var kv in buildings){d.buildings.Add(new Placed{kind=GetKind(kv.Value),x=kv.Key.x,z=kv.Key.y});}File.WriteAllText(SavePath,JsonUtility.ToJson(d,true));}catch(Exception e){Debug.LogWarning("Save failed: "+e.Message);}}
        void LoadGame(){try{if(!File.Exists(SavePath))return;var d=JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));if(d==null||d.version!=SaveVersion)return;coins=Mathf.Max(0,d.coins);day=Mathf.Max(1,d.day);foreach(var b in d.buildings){if(b.x<0||b.x>=Size||b.z<0||b.z>=Size||b.kind<0||b.kind>=types.Length||buildings.ContainsKey(new Vector2Int(b.x,b.z)))continue;int old=selectedType;selectedType=b.kind;PlaceLoaded(b.x,b.z);selectedType=old;}}catch(Exception e){Debug.LogWarning("Load failed: "+e.Message);}}
        void PlaceLoaded(int x,int z){var t=types[selectedType];var go=GameObject.CreatePrimitive(selectedType==2?PrimitiveType.Cylinder:PrimitiveType.Cube);go.name="Building_"+selectedType;go.transform.position=CellPos(x,z)+Vector3.up*(t.height/2f+.04f);go.transform.localScale=new Vector3(.76f,t.height,.76f);go.GetComponent<Renderer>().sharedMaterial=Mat(t.color);buildings[new Vector2Int(x,z)]=go;}
        void OnApplicationPause(bool paused){if(paused)SaveGame();} void OnApplicationQuit(){SaveGame();}
        void OnGUI()
        {
            GUI.skin.label.fontSize=18;GUI.skin.button.fontSize=16;
            GUI.Box(new Rect(12,12,Screen.width-24,72),"");GUI.Label(new Rect(26,20,Screen.width-50,28),"TINY EMPIRE   •   DAY "+day+"     🪙 "+coins+"     Citizens "+population+"     Buildings "+buildings.Count);
            GUI.Label(new Rect(26,48,Screen.width-50,28),status);
            float w=Mathf.Min(150,(Screen.width-48)/3f);float y=Screen.height-112;
            for(int i=0;i<types.Length;i++){var r=new Rect(12+i*(w+6),y,w,48);if(GUI.Button(r,(selectedType==i?"✓ ":"")+types[i].name+"\n"+types[i].cost+" coins"))selectedType=i;}
            if(GUI.Button(new Rect(Screen.width-118,Screen.height-54,106,42),"Save city")) {SaveGame();status="City saved locally.";}
            if(showHelp){GUI.Box(new Rect(12,94,Mathf.Min(330,Screen.width-24),82),"");GUI.Label(new Rect(22,100,Mathf.Min(310,Screen.width-44),72),"Choose a building below, then tap an empty tile.\nBuildings generate coins every 5 seconds.\nTourist Rush brings a bonus every so often.");if(Time.time>12)showHelp=false;}
            if(eventActive){GUI.Box(new Rect(Screen.width/2-145,Screen.height/2-28,290,56),"TOURIST RUSH!   +60 COINS");}
        }
    }
}
