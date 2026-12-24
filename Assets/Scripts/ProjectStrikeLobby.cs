using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace ProjectStrike
{
    public class ProjectStrikeLobby : MonoBehaviour
    {
        private static readonly Color Ink = new Color(0.025f, 0.035f, 0.05f);
        private static readonly Color Panel = new Color(0.055f, 0.075f, 0.095f, 0.96f);
        private static readonly Color Accent = new Color(1f, 0.36f, 0.12f);
        private static readonly Color Cyan = new Color(0.15f, 0.78f, 0.92f);
        private Canvas canvas;
        private Text statusText;
        private GameObject modePanel;
        private GameObject settingsPanel;
        private float pulse;

        private void Start()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            BuildWorld();
            BuildUI();
        }

        private void Update()
        {
            pulse += Time.deltaTime;
            var operatorRoot = GameObject.Find("OperatorRoot");
            if (operatorRoot != null)
                operatorRoot.transform.rotation = Quaternion.Euler(0, Mathf.Sin(Time.time * 0.22f) * 4f, 0);
        }

        private Material Mat(Color c, float metallic = 0f, float smooth = 0.35f)
        {
            var m = new Material(Shader.Find("Standard"));
            m.color = c; m.SetFloat("_Metallic", metallic); m.SetFloat("_Glossiness", smooth);
            return m;
        }

        private GameObject Shape(PrimitiveType type, string name, Vector3 pos, Vector3 scale, Material mat, Transform parent = null)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name; go.transform.position = pos; go.transform.localScale = scale;
            if (parent != null) go.transform.SetParent(parent, true);
            go.GetComponent<Renderer>().sharedMaterial = mat;
            var col = go.GetComponent<Collider>(); if (col != null) Destroy(col);
            return go;
        }

        private void BuildWorld()
        {
            RenderSettings.ambientLight = new Color(0.23f, 0.27f, 0.32f);
            RenderSettings.fog = true; RenderSettings.fogColor = new Color(0.045f, 0.065f, 0.085f); RenderSettings.fogDensity = 0.012f;
            var floor = Mat(new Color(0.075f, 0.095f, 0.115f), 0.72f, 0.65f);
            var dark = Mat(new Color(0.025f, 0.035f, 0.045f), 0.55f, 0.4f);
            var metal = Mat(new Color(0.19f, 0.24f, 0.29f), 0.82f, 0.58f);
            var orange = Mat(Accent, 0.35f, 0.7f);
            var glow = Mat(Cyan, 0.15f, 0.85f);
            Shape(PrimitiveType.Cube, "HangarFloor", new Vector3(0,-0.18f,0), new Vector3(34,0.35f,28), floor);
            for (int i=0;i<12;i++)
            {
                float x = -15 + i*2.7f;
                Shape(PrimitiveType.Cube, "FloorSeam", new Vector3(x,0.005f,0), new Vector3(0.025f,0.012f,26), dark);
            }
            Shape(PrimitiveType.Cube,"BackWall",new Vector3(0,5.5f,10),new Vector3(34,11,0.7f),dark);
            Shape(PrimitiveType.Cube,"LeftWall",new Vector3(-16.8f,5,0),new Vector3(0.7f,10,21),dark);
            Shape(PrimitiveType.Cube,"RightWall",new Vector3(16.8f,5,0),new Vector3(0.7f,10,21),dark);
            for (int i=0;i<7;i++)
            {
                float x=-13+i*4.3f;
                Shape(PrimitiveType.Cube,"HangarRib",new Vector3(x,5.2f,9.45f),new Vector3(0.22f,10.2f,0.35f),metal);
                Shape(PrimitiveType.Cube,"LightStrip",new Vector3(x+0.18f,7.6f,9.2f),new Vector3(0.08f,2.2f,0.08f),glow);
            }
            for (int i=0;i<5;i++)
            {
                var beam=Shape(PrimitiveType.Cube,"CeilingBeam",new Vector3(0,10.2f,-8+i*4.2f),new Vector3(33,0.28f,0.32f),metal);
            }
            Shape(PrimitiveType.Cylinder,"ShowcaseBase",new Vector3(0,0.15f,1.5f),new Vector3(3.7f,0.16f,3.7f),dark);
            Shape(PrimitiveType.Cylinder,"ShowcaseRing",new Vector3(0,0.27f,1.5f),new Vector3(3.35f,0.055f,3.35f),orange);
            var root=new GameObject("OperatorRoot"); root.transform.position=new Vector3(0,0.32f,1.45f);
            var armor=Mat(new Color(0.13f,0.17f,0.21f),0.55f,0.55f);
            var black=Mat(new Color(0.035f,0.045f,0.055f),0.35f,0.45f);
            var visor=Mat(new Color(0.025f,0.12f,0.16f),0.6f,0.9f);
            Shape(PrimitiveType.Capsule,"Torso",new Vector3(0,1.45f,0),new Vector3(0.78f,0.95f,0.48f),armor,root.transform);
            Shape(PrimitiveType.Sphere,"Helmet",new Vector3(0,2.32f,0.02f),new Vector3(0.55f,0.58f,0.53f),black,root.transform);
            Shape(PrimitiveType.Cube,"Visor",new Vector3(0,2.34f,0.265f),new Vector3(0.42f,0.17f,0.055f),visor,root.transform);
            Shape(PrimitiveType.Capsule,"LeftArm",new Vector3(-0.53f,1.48f,0.03f),new Vector3(0.23f,0.72f,0.24f),armor,root.transform).transform.localRotation=Quaternion.Euler(0,0,-18);
            Shape(PrimitiveType.Capsule,"RightArm",new Vector3(0.53f,1.48f,0.03f),new Vector3(0.23f,0.72f,0.24f),armor,root.transform).transform.localRotation=Quaternion.Euler(0,0,18);
            Shape(PrimitiveType.Capsule,"LeftLeg",new Vector3(-0.22f,0.55f,0),new Vector3(0.27f,0.8f,0.3f),black,root.transform);
            Shape(PrimitiveType.Capsule,"RightLeg",new Vector3(0.22f,0.55f,0),new Vector3(0.27f,0.8f,0.3f),black,root.transform);
            Shape(PrimitiveType.Cube,"ChestPlate",new Vector3(0,1.62f,0.25f),new Vector3(0.53f,0.44f,0.12f),metal,root.transform);
            Shape(PrimitiveType.Cube,"ShoulderMark",new Vector3(-0.45f,1.8f,0.18f),new Vector3(0.2f,0.12f,0.08f),orange,root.transform);
            var rifle=Shape(PrimitiveType.Cube,"RifleBody",new Vector3(0.43f,1.35f,0.48f),new Vector3(0.16f,0.18f,1.05f),black,root.transform);
            Shape(PrimitiveType.Cube,"RifleBarrel",new Vector3(0.43f,1.39f,1.08f),new Vector3(0.075f,0.075f,0.55f),metal,root.transform);
            Shape(PrimitiveType.Cube,"RifleSight",new Vector3(0.43f,1.52f,0.55f),new Vector3(0.07f,0.12f,0.12f),orange,root.transform);
            var key=new GameObject("KeyLight"); var kl=key.AddComponent<Light>(); kl.type=LightType.Directional; kl.intensity=1.25f; kl.color=new Color(0.72f,0.82f,1f); key.transform.rotation=Quaternion.Euler(42,-28,0);
            var spot=new GameObject("OperatorSpot"); var sl=spot.AddComponent<Light>(); sl.type=LightType.Spot; sl.color=new Color(1f,0.38f,0.18f); sl.intensity=8; sl.range=16; sl.spotAngle=62; spot.transform.position=new Vector3(-3,7,2); spot.transform.rotation=Quaternion.Euler(35,-28,0);
            var camObj=new GameObject("LobbyCamera"); var cam=camObj.AddComponent<Camera>(); cam.fieldOfView=42; cam.nearClipPlane=0.1f; cam.farClipPlane=100; camObj.transform.position=new Vector3(0,3.25f,-8.8f); camObj.transform.LookAt(new Vector3(0,1.45f,1.4f)); camObj.tag="MainCamera";
            cam.allowHDR=false; cam.allowMSAA=false;
        }

        private void BuildUI()
        {
            var go=new GameObject("LobbyCanvas"); canvas=go.AddComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=5; var scaler=go.AddComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1920,1080); scaler.matchWidthOrHeight=0.5f; go.AddComponent<GraphicRaycaster>();
            var eventGo=new GameObject("EventSystem"); eventGo.AddComponent<UnityEngine.EventSystems.EventSystem>(); eventGo.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            PanelRect("TopBar",canvas.transform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,100),new Vector2(0,-100),new Color(0.015f,0.025f,0.04f,0.9f));
            Label("PROJECT",canvas.transform,52,new Vector2(0,1),new Vector2(0,0),new Vector2(70,-52),TextAnchor.MiddleLeft,Color.white);
            Label("STRIKE",canvas.transform,52,new Vector2(0,1),new Vector2(0,0),new Vector2(300,-52),TextAnchor.MiddleLeft,Accent);
            Label("SEASON 01  /  PRE-ALPHA",canvas.transform,18,new Vector2(0,1),new Vector2(0,0),new Vector2(75,-82),TextAnchor.MiddleLeft,new Color(0.56f,0.67f,0.75f));
            Label("PLAYER 01     •     LEVEL 1",canvas.transform,20,new Vector2(1,1),new Vector2(1,1),new Vector2(-55,-50),TextAnchor.MiddleRight,Color.white);
            Label("ONLINE  /  EUROPE",canvas.transform,16,new Vector2(1,1),new Vector2(1,1),new Vector2(-55,-80),TextAnchor.MiddleRight,Cyan);
            PanelRect("LeftMenu",canvas.transform,new Vector2(0,0),new Vector2(0,0),new Vector2(0,0),new Vector2(560,590),Panel);
            Label("MAIN MENU",canvas.transform,18,new Vector2(0,0),new Vector2(0,0),new Vector2(38,555),TextAnchor.MiddleLeft,new Color(0.55f,0.66f,0.74f));
            MakeButton("PLAY", "FIND A MATCH",canvas.transform,new Vector2(0,0),new Vector2(0,0),new Vector2(36,455),new Vector2(488,82),Accent,()=>ShowModes(true));
            MakeButton("LOADOUT","WEAPONS & EQUIPMENT",canvas.transform,new Vector2(0,0),new Vector2(0,0),new Vector2(36,350),new Vector2(488,72),new Color(0.12f,0.17f,0.22f),()=>SetStatus("LOADOUT  •  COMING IN THE NEXT BUILD"));
            MakeButton("OPERATORS","CHARACTER",canvas.transform,new Vector2(0,0),new Vector2(0,0),new Vector2(36,260),new Vector2(488,72),new Color(0.12f,0.17f,0.22f),()=>SetStatus("OPERATORS  •  COMING IN THE NEXT BUILD"));
            MakeButton("SETTINGS","GRAPHICS & CONTROLS",canvas.transform,new Vector2(0,0),new Vector2(0,0),new Vector2(36,170),new Vector2(488,72),new Color(0.12f,0.17f,0.22f),()=>ShowSettings(true));
            Label("BUILD  0.1.0  •  LOBBY PROTOTYPE",canvas.transform,15,new Vector2(0,0),new Vector2(0,0),new Vector2(38,26),TextAnchor.MiddleLeft,new Color(0.45f,0.55f,0.62f));
            PanelRect("BottomStatus",canvas.transform,new Vector2(1,0),new Vector2(1,0),new Vector2(-520,0),new Vector2(0,76),new Color(0.015f,0.025f,0.04f,0.9f));
            statusText=Label("READY TO DEPLOY",canvas.transform,18,new Vector2(1,0),new Vector2(1,0),new Vector2(-490,38),TextAnchor.MiddleLeft,Cyan);
            modePanel=BuildOverlay("SELECT GAME MODE","Choose your first operation.",new[]{"5V5  •  CLASSIC","TEAM DEATHMATCH","TRAINING RANGE"},()=>{ShowModes(false);SetStatus("MATCHMAKING IS NOT CONNECTED YET");});
            settingsPanel=BuildOverlay("SETTINGS","Mobile performance preset",new[]{"PERFORMANCE  •  60 FPS","BALANCED  •  45 FPS","QUALITY  •  30 FPS"},()=>{ShowSettings(false);SetStatus("GRAPHICS PRESET SAVED");});
            modePanel.SetActive(false); settingsPanel.SetActive(false);
        }

        private GameObject BuildOverlay(string title,string subtitle,string[] choices,UnityEngine.Events.UnityAction action)
        {
            var root=new GameObject(title); root.transform.SetParent(canvas.transform,false);
            var rootRt=root.GetComponent<RectTransform>(); rootRt.anchorMin=Vector2.zero; rootRt.anchorMax=Vector2.one; rootRt.offsetMin=Vector2.zero; rootRt.offsetMax=Vector2.zero;
            var bg=root.AddComponent<Image>(); bg.color=new Color(0,0,0,0.72f);
            var card=PanelRect("Card",root.transform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(680,520),new Color(.035f,.055f,.075f,1));
            Label(title,card.transform,32,new Vector2(0,1),new Vector2(0,1),new Vector2(35,-48),TextAnchor.MiddleLeft,Color.white);
            Label(subtitle,card.transform,17,new Vector2(0,1),new Vector2(0,1),new Vector2(35,-86),TextAnchor.MiddleLeft,new Color(.6f,.7f,.77f));
            for(int i=0;i<choices.Length;i++)
            {
                int y=155-i*72;
                MakeButton(choices[i],"SELECT",card.transform,new Vector2(0,1),new Vector2(0,1),new Vector2(30,-y-38),new Vector2(580,58),new Color(.12f,.18f,.23f),action);
            }
            MakeButton("BACK","RETURN TO LOBBY",card.transform,new Vector2(0,0),new Vector2(0,0),new Vector2(30,20),new Vector2(580,52),Accent,()=>root.SetActive(false));
            return root;
        }

        private RectTransform PanelRect(string name,Transform parent,Vector2 amin,Vector2 amax,Vector2 pos,Vector2 size,Color color)
        {
            var go=new GameObject(name); go.transform.SetParent(parent,false); var img=go.AddComponent<Image>(); img.color=color;
            var rt=go.GetComponent<RectTransform>(); rt.anchorMin=amin;rt.anchorMax=amax;rt.anchoredPosition=pos;rt.sizeDelta=size; return rt;
        }

        private Text Label(string value,Transform parent,int size,Vector2 amin,Vector2 amax,Vector2 pos,TextAnchor align,Color color)
        {
            var go=new GameObject("Text_"+value);go.transform.SetParent(parent,false);var t=go.AddComponent<Text>();t.text=value;t.font=Resources.GetBuiltinResource<Font>("Arial.ttf");t.fontSize=size;t.alignment=align;t.color=color;t.fontStyle=FontStyle.Bold;t.horizontalOverflow=HorizontalWrapMode.Overflow;t.verticalOverflow=VerticalWrapMode.Overflow;
            var rt=go.GetComponent<RectTransform>();rt.anchorMin=amin;rt.anchorMax=amax;rt.anchoredPosition=pos;rt.sizeDelta=new Vector2(850,42);return t;
        }

        private void MakeButton(string title,string sub,Transform parent,Vector2 amin,Vector2 amax,Vector2 pos,Vector2 size,Color color,UnityEngine.Events.UnityAction action)
        {
            var rt=PanelRect("Button_"+title,parent,amin,amax,pos,size,color);var b=rt.gameObject.AddComponent<Button>();b.targetGraphic=rt.GetComponent<Image>();b.onClick.AddListener(action);
            var t=Label(title,rt,24,new Vector2(0,0),new Vector2(0,1),new Vector2(22,0),TextAnchor.MiddleLeft,Color.white);t.rectTransform.sizeDelta=new Vector2(size.x-40,size.y*0.55f);
            var s=Label(sub,rt,13,new Vector2(0,0),new Vector2(0,0),new Vector2(22,5),TextAnchor.MiddleLeft,new Color(.75f,.82f,.87f));s.rectTransform.sizeDelta=new Vector2(size.x-40,25);
        }

        private void ShowModes(bool value){modePanel.SetActive(value);settingsPanel.SetActive(false);}
        private void ShowSettings(bool value){settingsPanel.SetActive(value);modePanel.SetActive(false);}
        private void SetStatus(string value){if(statusText!=null)statusText.text=value;}
    }
}
