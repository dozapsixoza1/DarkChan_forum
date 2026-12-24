using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

namespace DZX
{
    public class DZXGameBootstrap : MonoBehaviour
    {
        public static DZXGameBootstrap Instance;
        public DZXPlayerController Player;
        public Text Hud;
        private int kills;
        private int ammo = 30;
        private int reserve = 120;
        private float nextShot;
        private Light muzzleFlash;
        private ParticleSystem muzzleParticles;
        private LineRenderer tracerTemplate;
        private Text hitMarker;
        private Transform weaponRoot;
        private bool reloading;
        private GameObject mainMenu;
        private GameObject settingsMenu;
        private GameObject pauseMenu;
        private AudioSource weaponAudio;
        private AudioClip gunshotClip;
        private AudioClip reloadClip;
        private bool paused;
        private Text sensitivityLabel;
        private float sensitivity = 0.12f;
        private bool survivalMode;
        private readonly List<DZXBot> bots = new List<DZXBot>();

        void Awake() { Instance = this; }
        void Start()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            BuildArena();
            BuildPlayer();
            BuildUI();
            for (int i = 0; i < 5; i++) SpawnBot(i);
            Player.enabled=false;
            foreach(var bot in bots) bot.enabled=false;
            BuildMainMenu(GameObject.Find("DZX HUD").transform);
            UpdateHud();
        }

        Material Mat(Color c, float metallic = 0f)
        {
            var m = new Material(Shader.Find("Standard"));
            m.color = c; m.SetFloat("_Metallic", metallic); m.SetFloat("_Glossiness", 0.35f);
            return m;
        }
        GameObject Cube(string n, Vector3 p, Vector3 s, Material m)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = n; g.transform.position = p; g.transform.localScale = s;
            g.GetComponent<Renderer>().sharedMaterial = m; return g;
        }
        void BuildArena()
        {
            RenderSettings.ambientLight = new Color(.48f,.5f,.53f);
            RenderSettings.fog = true; RenderSettings.fogColor = new Color(.38f,.42f,.45f); RenderSettings.fogDensity = .009f;
            var concrete=Mat(new Color(.25f,.29f,.31f),.15f);
            var wall=Mat(new Color(.12f,.16f,.18f),.35f);
            var orange=Mat(new Color(.95f,.28f,.08f),.1f);
            var yellow=Mat(new Color(.85f,.65f,.12f),.1f);
            Cube("Arena floor",new Vector3(0,-.3f,0),new Vector3(70,.6f,70),concrete);
            Cube("North wall",new Vector3(0,3,34),new Vector3(70,6,1),wall);
            Cube("South wall",new Vector3(0,3,-34),new Vector3(70,6,1),wall);
            Cube("East wall",new Vector3(34,3,0),new Vector3(1,6,70),wall);
            Cube("West wall",new Vector3(-34,3,0),new Vector3(1,6,70),wall);
            for(int i=-2;i<=2;i++)
            {
                Cube("Container A",new Vector3(i*10,1.4f,8),new Vector3(6,2.8f,4),i%2==0?orange:wall);
                Cube("Container B",new Vector3(i*10,1.4f,-12),new Vector3(6,2.8f,4),i%2==0?wall:yellow);
            }
            for(int i=0;i<8;i++)
            {
                float x=(i%4)*15-22.5f, z=(i/4)*24-12;
                Cube("Cover",new Vector3(x,.8f,z),new Vector3(4,1.6f,2),wall);
            }
            BuildIndustrialDetails(concrete,wall,orange,yellow);
            var light=new GameObject("Sun"); var l=light.AddComponent<Light>(); l.type=LightType.Directional; l.intensity=1.1f; light.transform.rotation=Quaternion.Euler(48,-32,0);
        }
        GameObject Cylinder(string n,Vector3 p,Vector3 scale,Material m)
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            g.name=n;g.transform.position=p;g.transform.localScale=scale;
            g.GetComponent<Renderer>().sharedMaterial=m;return g;
        }
        void BuildIndustrialDetails(Material concrete,Material wall,Material orange,Material yellow)
        {
            var stripe=Mat(new Color(.95f,.72f,.12f),.15f);
            var dark=Mat(new Color(.045f,.055f,.065f),.75f);
            var rust=Mat(new Color(.32f,.16f,.095f),.55f);
            var pale=Mat(new Color(.48f,.51f,.5f),.25f);

            // Painted lane markings and loading-bay boundaries.
            for(int i=-3;i<=3;i++)
            {
                Cube("Yellow floor lane",new Vector3(i*8,.012f,-29),new Vector3(.16f,.025f,5),stripe);
                Cube("Yellow floor lane",new Vector3(i*8,.012f,29),new Vector3(.16f,.025f,5),stripe);
            }
            Cube("Loading bay line",new Vector3(-27,.014f,0),new Vector3(8,.025f,.16f),stripe);
            Cube("Loading bay line",new Vector3(27,.014f,0),new Vector3(8,.025f,.16f),stripe);

            // Stacked cargo crates with metal corner braces.
            Vector3[] crates={new Vector3(-27,1,-8),new Vector3(27,1,8),new Vector3(-27,1,8),new Vector3(27,1,-8),new Vector3(-15,1,-25),new Vector3(15,1,25)};
            for(int i=0;i<crates.Length;i++)
            {
                Vector3 p=crates[i];
                Cube("Cargo crate",p,new Vector3(2.4f,2f,2.4f),i%2==0?rust:wall);
                Cube("Crate front brace",p+new Vector3(0,0,-1.22f),new Vector3(2.42f,1.8f,.08f),dark);
                Cube("Crate top plate",p+new Vector3(0,1.04f,0),new Vector3(2.5f,.08f,2.5f),pale);
            }

            // Industrial drums and short concrete barricades.
            Vector3[] drums={new Vector3(-8,.65f,18),new Vector3(-6,.65f,18),new Vector3(8,.65f,-19),new Vector3(10,.65f,-19),new Vector3(24,.65f,18),new Vector3(-24,.65f,-18)};
            for(int i=0;i<drums.Length;i++)
            {
                Cylinder("Steel drum",drums[i],new Vector3(.72f,.65f,.72f),i%2==0?orange:dark);
                Cylinder("Drum rim",drums[i]+Vector3.up*.57f,new Vector3(.75f,.055f,.75f),pale);
            }
            for(int i=0;i<4;i++)
            {
                float x=-24+i*16;
                Cube("Concrete road barrier",new Vector3(x,.55f,0),new Vector3(5,.9f,.8f),concrete);
                for(int k=-1;k<=1;k++)
                    Cube("Barrier warning stripe",new Vector3(x+k*1.5f,.56f,-.415f),new Vector3(.42f,.82f,.035f),stripe);
            }

            // Overhead industrial gantry and loading frames.
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*29;
                Cube("Gantry upright",new Vector3(x,5,0),new Vector3(.55f,10,.65f),dark);
                Cube("Gantry crossbeam",new Vector3(x,9.7f,0),new Vector3(.65f,.55f,42),dark);
                for(int z=-15;z<=15;z+=10)
                    Cube("Gantry brace",new Vector3(x,7.1f,z),new Vector3(.18f,5.2f,.18f),rust);
            }

            // Tall floodlight poles with restrained point lights for mobile performance.
            for(int i=0;i<4;i++)
            {
                float x=(i%2==0?-25:25),z=(i<2?-25:25);
                Cylinder("Floodlight pole",new Vector3(x,4.5f,z),new Vector3(.12f,4.5f,.12f),dark);
                Cube("Floodlight housing",new Vector3(x,8.9f,z),new Vector3(1.1f,.35f,.65f),pale);
                var lamp=new GameObject("Floodlight");
                lamp.transform.position=new Vector3(x,8.55f,z);
                var point=lamp.AddComponent<Light>();point.type=LightType.Point;
                point.color=new Color(.72f,.82f,1f);point.intensity=1.2f;point.range=17;
            }

            // Low industrial structures at the perimeter create a stronger skyline.
            Cube("Warehouse loading block",new Vector3(-30,2.4f,15),new Vector3(5,4.8f,12),wall);
            Cube("Warehouse roof",new Vector3(-30,5,15),new Vector3(5.8f,.35f,13),dark);
            Cube("Warehouse loading door",new Vector3(-27.43f,2,15),new Vector3(.08f,3.8f,5),orange);
            Cube("Warehouse loading block",new Vector3(30,2.4f,-15),new Vector3(5,4.8f,12),wall);
            Cube("Warehouse roof",new Vector3(30,5,-15),new Vector3(5.8f,.35f,13),dark);
            Cube("Warehouse loading door",new Vector3(27.43f,2,-15),new Vector3(.08f,3.8f,5),yellow);
        }
        void BuildPlayer()
        {
            var go=new GameObject("DZX Player");
            go.transform.position=new Vector3(0,1,0);
            var cc=go.AddComponent<CharacterController>(); cc.height=1.8f; cc.radius=.38f; cc.center=new Vector3(0,0,0);
            Player=go.AddComponent<DZXPlayerController>();
            Player.LookSensitivity=sensitivity;
            var cam=new GameObject("FPS Camera"); cam.transform.SetParent(go.transform,false); cam.transform.localPosition=new Vector3(0,.65f,0);
            var c=cam.AddComponent<Camera>(); c.fieldOfView=78; c.nearClipPlane=.05f; c.farClipPlane=150; c.tag="MainCamera";
            cam.AddComponent<AudioListener>();
            weaponAudio=cam.AddComponent<AudioSource>();weaponAudio.playOnAwake=false;weaponAudio.spatialBlend=0f;weaponAudio.volume=.72f;
            gunshotClip=CreateSound("DZX Gunshot",.16f,95f,1250f,.9f);
            reloadClip=CreateSound("DZX Reload",.12f,180f,520f,.45f);
            Player.CameraTransform=cam.transform;
            BuildWeapon(cam.transform);
        }
        void BuildWeapon(Transform cameraRoot)
        {
            var dark=Mat(new Color(.055f,.065f,.075f),.8f);
            var metal=Mat(new Color(.22f,.25f,.28f),.9f);
            var grip=Mat(new Color(.09f,.075f,.065f),.05f);
            weaponRoot=new GameObject("Weapon Animation Pivot").transform;
            weaponRoot.SetParent(cameraRoot,false);
            GameObject part(string name, Vector3 pos, Vector3 scale, Material mat)
            {
                var p=GameObject.CreatePrimitive(PrimitiveType.Cube);
                p.name=name; p.transform.SetParent(weaponRoot,false);
                p.transform.localPosition=pos; p.transform.localScale=scale;
                p.GetComponent<Renderer>().sharedMaterial=mat;
                var col=p.GetComponent<Collider>(); if(col)Destroy(col);
                return p;
            }
            part("DZX Rifle Receiver",new Vector3(.29f,-.25f,.52f),new Vector3(.18f,.16f,.48f),dark);
            part("DZX Rifle Handguard",new Vector3(.29f,-.235f,.79f),new Vector3(.145f,.13f,.32f),metal);
            part("DZX Rifle Stock",new Vector3(.29f,-.26f,.22f),new Vector3(.13f,.12f,.27f),grip);
            part("DZX Rifle Magazine",new Vector3(.29f,-.37f,.52f),new Vector3(.105f,.25f,.15f),dark);
            part("DZX Rifle Grip",new Vector3(.29f,-.39f,.39f),new Vector3(.10f,.20f,.12f),grip);
            var barrel=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            barrel.name="DZX Rifle Barrel";barrel.transform.SetParent(weaponRoot,false);
            barrel.transform.localPosition=new Vector3(.29f,-.225f,1.04f);
            barrel.transform.localRotation=Quaternion.Euler(90,0,0);
            barrel.transform.localScale=new Vector3(.035f,.19f,.035f);
            barrel.GetComponent<Renderer>().sharedMaterial=dark;Destroy(barrel.GetComponent<Collider>());
            part("DZX Rifle Sight",new Vector3(.29f,-.145f,.63f),new Vector3(.055f,.07f,.12f),dark);
            var flash=new GameObject("Muzzle Flash Light");flash.transform.SetParent(weaponRoot,false);
            flash.transform.localPosition=new Vector3(.29f,-.22f,1.19f);
            muzzleFlash=flash.AddComponent<Light>();muzzleFlash.type=LightType.Point;
            muzzleFlash.color=new Color(1f,.48f,.12f);muzzleFlash.range=4;muzzleFlash.intensity=0;
            muzzleParticles=flash.AddComponent<ParticleSystem>();
            var flashMain=muzzleParticles.main;flashMain.loop=false;flashMain.playOnAwake=false;flashMain.startLifetime=.07f;flashMain.startSpeed=2.5f;flashMain.startSize=.12f;flashMain.startColor=new Color(1f,.68f,.25f);flashMain.maxParticles=24;
            var flashEmission=muzzleParticles.emission;flashEmission.enabled=false;
            var flashShape=muzzleParticles.shape;flashShape.shapeType=ParticleSystemShapeType.Cone;flashShape.angle=12;flashShape.radius=.025f;
            var flashRenderer=muzzleParticles.GetComponent<ParticleSystemRenderer>();flashRenderer.material=new Material(Shader.Find("Sprites/Default"));
        }
        void BuildUI()
        {
            var canvasGo=new GameObject("DZX HUD");
            var canvas=canvasGo.AddComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=canvasGo.AddComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1920,1080);
            canvasGo.AddComponent<GraphicRaycaster>();
            var es=new GameObject("EventSystem"); es.AddComponent<EventSystem>(); es.AddComponent<StandaloneInputModule>();
            Hud=MakeText(canvas.transform,"",26,new Vector2(0,1),new Vector2(0,1),new Vector2(28,-25),new Vector2(650,120),TextAnchor.UpperLeft,Color.white);
            hitMarker=MakeText(canvas.transform,"×",58,new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(72,72),TextAnchor.MiddleCenter,Color.white);hitMarker.enabled=false;
            MakeText(canvas.transform,"+",48,new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(50,60),TextAnchor.MiddleCenter,Color.white);
            var look=MakeImage(canvas.transform,new Color(1,1,1,.012f),new Vector2(.43f,0),new Vector2(1,1),Vector2.zero,Vector2.zero);
            look.gameObject.AddComponent<DZXLookPad>().Controller=Player;
            var joy=MakeImage(canvas.transform,new Color(.05f,.08f,.1f,.45f),new Vector2(0,0),new Vector2(0,0),new Vector2(155,155),new Vector2(210,210));
            var knob=MakeImage(joy.transform,new Color(.8f,.86f,.9f,.55f),new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(90,90));
            var joystick=joy.gameObject.AddComponent<DZXJoystick>(); joystick.Knob=knob.rectTransform; joystick.Controller=Player;
            var fire=MakeImage(canvas.transform,new Color(.88f,.2f,.08f,.78f),new Vector2(1,0),new Vector2(1,0),new Vector2(-150,165),new Vector2(130,130));
            MakeText(fire.transform,"FIRE",25,new Vector2(0,0),new Vector2(1,1),Vector2.zero,Vector2.zero,TextAnchor.MiddleCenter,Color.white);
            fire.gameObject.AddComponent<DZXFireButton>();
            var reload=MakeImage(canvas.transform,new Color(.12f,.18f,.22f,.8f),new Vector2(1,0),new Vector2(1,0),new Vector2(-300,110),new Vector2(115,75));
            MakeText(reload.transform,"RELOAD",16,new Vector2(0,0),new Vector2(1,1),Vector2.zero,Vector2.zero,TextAnchor.MiddleCenter,Color.white);
            reload.gameObject.AddComponent<DZXReloadButton>();
            var pause=MakeImage(canvas.transform,new Color(.08f,.12f,.15f,.88f),new Vector2(1,1),new Vector2(1,1),new Vector2(-88,-66),new Vector2(120,66));
            var pauseButton=pause.gameObject.AddComponent<Button>();pauseButton.targetGraphic=pause;pauseButton.onClick.AddListener(TogglePause);
            var pauseLabel=MakeText(pause.transform,"PAUSE",20,new Vector2(0,0),new Vector2(1,1),Vector2.zero,Vector2.zero,TextAnchor.MiddleCenter,Color.white);pauseLabel.raycastTarget=false;
        }
        void BuildMainMenu(Transform canvas)
        {
            mainMenu=new GameObject("DZX Main Menu");
            mainMenu.transform.SetParent(canvas,false);
            var bg=mainMenu.AddComponent<Image>();bg.color=new Color(.025f,.035f,.045f,.97f);
            Stretch(mainMenu.GetComponent<RectTransform>());
            MakeText(mainMenu.transform,"DEAD ZONE X",64,new Vector2(.5f,.72f),new Vector2(.5f,.72f),Vector2.zero,new Vector2(900,100),TextAnchor.MiddleCenter,Color.white);
            MakeText(mainMenu.transform,"DZX  /  TACTICAL COMBAT",22,new Vector2(.5f,.65f),new Vector2(.5f,.65f),Vector2.zero,new Vector2(700,45),TextAnchor.MiddleCenter,new Color(.65f,.72f,.76f));
            MakeMenuButton(mainMenu.transform,"START MATCH",new Vector2(.5f,.49f),new Vector2(330,76),StartMatch);
            MakeMenuButton(mainMenu.transform,"GAME MODE: TRAINING",new Vector2(.5f,.37f),new Vector2(330,64),ToggleMode);
            MakeMenuButton(mainMenu.transform,"SETTINGS",new Vector2(.5f,.26f),new Vector2(330,64),OpenSettings);
            MakeText(mainMenu.transform,"MOBILE FPS  •  EARLY BUILD",16,new Vector2(.5f,.07f),new Vector2(.5f,.07f),Vector2.zero,new Vector2(500,32),TextAnchor.MiddleCenter,new Color(.48f,.55f,.6f));

            settingsMenu=new GameObject("DZX Settings Menu");
            settingsMenu.transform.SetParent(canvas,false);
            var panel=settingsMenu.AddComponent<Image>();panel.color=new Color(.035f,.05f,.06f,.98f);
            var rect=settingsMenu.GetComponent<RectTransform>();rect.anchorMin=new Vector2(.5f,.5f);rect.anchorMax=new Vector2(.5f,.5f);rect.sizeDelta=new Vector2(720,540);rect.anchoredPosition=Vector2.zero;
            MakeText(settingsMenu.transform,"SETTINGS",42,new Vector2(.5f,.82f),new Vector2(.5f,.82f),Vector2.zero,new Vector2(500,70),TextAnchor.MiddleCenter,Color.white);
            sensitivityLabel=MakeText(settingsMenu.transform,"LOOK SENSITIVITY: "+Mathf.RoundToInt(sensitivity*100),25,new Vector2(.5f,.58f),new Vector2(.5f,.58f),Vector2.zero,new Vector2(520,50),TextAnchor.MiddleCenter,Color.white);
            MakeMenuButton(settingsMenu.transform,"−",new Vector2(.36f,.43f),new Vector2(100,65),()=>ChangeSensitivity(-.01f));
            MakeMenuButton(settingsMenu.transform,"+",new Vector2(.64f,.43f),new Vector2(100,65),()=>ChangeSensitivity(.01f));
            MakeMenuButton(settingsMenu.transform,"BACK",new Vector2(.5f,.2f),new Vector2(250,65),CloseSettings);
            settingsMenu.SetActive(false);

            pauseMenu=new GameObject("DZX Pause Menu");pauseMenu.transform.SetParent(canvas,false);
            var pauseBg=pauseMenu.AddComponent<Image>();pauseBg.color=new Color(.018f,.027f,.035f,.97f);Stretch(pauseMenu.GetComponent<RectTransform>());
            MakeText(pauseMenu.transform,"PAUSED",58,new Vector2(.5f,.7f),new Vector2(.5f,.7f),Vector2.zero,new Vector2(700,90),TextAnchor.MiddleCenter,Color.white);
            MakeMenuButton(pauseMenu.transform,"RESUME",new Vector2(.5f,.53f),new Vector2(330,72),ResumeMatch);
            MakeMenuButton(pauseMenu.transform,"RESTART",new Vector2(.5f,.41f),new Vector2(330,66),RestartMatch);
            MakeMenuButton(pauseMenu.transform,"MAIN MENU",new Vector2(.5f,.29f),new Vector2(330,66),ReturnToMainMenu);
            pauseMenu.SetActive(false);
        }
        void Stretch(RectTransform rect)
        {
            rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=Vector2.zero;rect.offsetMax=Vector2.zero;
        }
        void MakeMenuButton(Transform parent,string caption,Vector2 anchor,Vector2 size,UnityEngine.Events.UnityAction action)
        {
            var go=new GameObject("Menu Button");
            go.transform.SetParent(parent,false);
            var image=go.AddComponent<Image>();image.color=new Color(.12f,.19f,.22f,.98f);
            var button=go.AddComponent<Button>();button.targetGraphic=image;button.onClick.AddListener(action);
            var rect=go.GetComponent<RectTransform>();rect.anchorMin=anchor;rect.anchorMax=anchor;rect.anchoredPosition=Vector2.zero;rect.sizeDelta=size;
            var label=MakeText(go.transform,caption,24,new Vector2(0,0),new Vector2(1,1),Vector2.zero,Vector2.zero,TextAnchor.MiddleCenter,Color.white);
            label.raycastTarget=false;
        }
        void StartMatch()
        {
            Time.timeScale=1f;paused=false;
            mainMenu.SetActive(false);settingsMenu.SetActive(false);pauseMenu.SetActive(false);
            Player.enabled=true;
            foreach(var bot in bots)bot.enabled=true;
            UpdateHud();
        }
        void TogglePause()
        {
            if(mainMenu.activeSelf||settingsMenu.activeSelf)return;
            if(paused){ResumeMatch();return;}
            paused=true;Time.timeScale=0f;Player.enabled=false;
            foreach(var bot in bots)bot.enabled=false;
            pauseMenu.SetActive(true);
        }
        void ResumeMatch()
        {
            Time.timeScale=1f;paused=false;pauseMenu.SetActive(false);
            Player.enabled=true;foreach(var bot in bots)if(bot!=null)bot.enabled=true;
        }
        void RestartMatch()
        {
            Time.timeScale=1f;paused=false;pauseMenu.SetActive(false);
            foreach(var bot in bots)if(bot!=null)Destroy(bot.gameObject);
            bots.Clear();kills=0;ammo=30;reserve=120;reloading=false;
            Player.enabled=false;Player.Health=100;Player.transform.position=new Vector3(0,1,0);Player.transform.rotation=Quaternion.identity;
            for(int i=0;i<5;i++)SpawnBot(i);
            Player.enabled=true;foreach(var bot in bots)bot.enabled=true;
            UpdateHud();
        }
        void ReturnToMainMenu()
        {
            Time.timeScale=1f;paused=false;pauseMenu.SetActive(false);
            Player.enabled=false;foreach(var bot in bots)if(bot!=null)bot.enabled=false;
            mainMenu.SetActive(true);UpdateHud();
        }
        void ToggleMode()
        {
            survivalMode=!survivalMode;
            foreach(var bot in bots){bot.MoveSpeed=survivalMode?2.35f:1.65f;bot.AttackDamage=survivalMode?10f:7f;}
            var labels=mainMenu.GetComponentsInChildren<Text>();
            foreach(var label in labels)if(label.text.StartsWith("GAME MODE:"))label.text=survivalMode?"GAME MODE: SURVIVAL":"GAME MODE: TRAINING";
        }
        void OpenSettings(){mainMenu.SetActive(false);settingsMenu.SetActive(true);}
        void CloseSettings(){settingsMenu.SetActive(false);mainMenu.SetActive(true);}
        void ChangeSensitivity(float delta)
        {
            sensitivity=Mathf.Clamp(sensitivity+delta,.04f,.3f);
            Player.LookSensitivity=sensitivity;
            sensitivityLabel.text="LOOK SENSITIVITY: "+Mathf.RoundToInt(sensitivity*100);
        }
        Image MakeImage(Transform parent,Color color,Vector2 amin,Vector2 amax,Vector2 pos,Vector2 size)
        {
            var g=new GameObject("Touch Control"); g.transform.SetParent(parent,false); var im=g.AddComponent<Image>(); im.color=color;
            var r=g.GetComponent<RectTransform>(); r.anchorMin=amin;r.anchorMax=amax;r.anchoredPosition=pos;r.sizeDelta=size; return im;
        }
        Text MakeText(Transform parent,string value,int size,Vector2 amin,Vector2 amax,Vector2 pos,Vector2 dims,TextAnchor align,Color color)
        {
            var g=new GameObject("HUD Text");g.transform.SetParent(parent,false);var t=g.AddComponent<Text>();t.font=Resources.GetBuiltinResource<Font>("Arial.ttf");t.text=value;t.fontSize=size;t.alignment=align;t.color=color;t.fontStyle=FontStyle.Bold;
            var r=g.GetComponent<RectTransform>();r.anchorMin=amin;r.anchorMax=amax;r.anchoredPosition=pos;r.sizeDelta=dims;return t;
        }
        void SpawnBot(int index)
        {
            Vector3[] spots={new Vector3(-22,1,20),new Vector3(20,1,20),new Vector3(-20,1,-22),new Vector3(22,1,-20),new Vector3(0,1,27)};
            var bot=GameObject.CreatePrimitive(PrimitiveType.Capsule);bot.name="Hostile";bot.transform.position=spots[index%spots.Length];
            bot.GetComponent<Renderer>().enabled=false;
            BuildBotVisual(bot.transform);
            var ai=bot.AddComponent<DZXBot>();ai.Manager=this;ai.MoveSpeed=survivalMode?2.35f:1.65f;ai.AttackDamage=survivalMode?10f:7f;bots.Add(ai);
        }
        GameObject BotPart(Transform root,PrimitiveType type,string name,Vector3 pos,Vector3 scale,Material mat)
        {
            var p=GameObject.CreatePrimitive(type);
            p.name=name;p.transform.SetParent(root,false);
            p.transform.localPosition=pos;p.transform.localScale=scale;
            p.GetComponent<Renderer>().sharedMaterial=mat;
            var col=p.GetComponent<Collider>();if(col)Destroy(col);
            return p;
        }
        void BuildBotVisual(Transform root)
        {
            var uniform=Mat(new Color(.12f,.17f,.16f),.15f);
            var armor=Mat(new Color(.075f,.09f,.095f),.55f);
            var helmet=Mat(new Color(.16f,.2f,.19f),.45f);
            var skin=Mat(new Color(.48f,.34f,.25f),0f);
            var visor=Mat(new Color(.025f,.035f,.04f),.8f);
            var red=Mat(new Color(.65f,.08f,.045f),.1f);

            BotPart(root,PrimitiveType.Capsule,"Operator torso",new Vector3(0,.12f,0),new Vector3(.62f,.78f,.34f),uniform);
            BotPart(root,PrimitiveType.Cube,"Tactical vest",new Vector3(0,.16f,.19f),new Vector3(.54f,.55f,.12f),armor);
            BotPart(root,PrimitiveType.Cube,"Chest plate",new Vector3(0,.25f,.265f),new Vector3(.34f,.25f,.035f),helmet);
            BotPart(root,PrimitiveType.Capsule,"Operator head",new Vector3(0,.78f,0),new Vector3(.31f,.34f,.3f),skin);
            BotPart(root,PrimitiveType.Sphere,"Combat helmet",new Vector3(0,.91f,0),new Vector3(.39f,.22f,.37f),helmet);
            BotPart(root,PrimitiveType.Cube,"Dark visor",new Vector3(0,.79f,.151f),new Vector3(.25f,.09f,.025f),visor);
            BotPart(root,PrimitiveType.Cube,"Radio backpack",new Vector3(0,.2f,-.22f),new Vector3(.38f,.48f,.2f),armor);
            for(int side=-1;side<=1;side+=2)
            {
                BotPart(root,PrimitiveType.Capsule,"Operator arm",new Vector3(side*.39f,.12f,-.015f),new Vector3(.2f,.52f,.2f),uniform);
                BotPart(root,PrimitiveType.Capsule,"Operator leg",new Vector3(side*.17f,-.42f,0),new Vector3(.24f,.58f,.25f),uniform);
                BotPart(root,PrimitiveType.Cube,"Shoulder patch",new Vector3(side*.43f,.31f,-.02f),new Vector3(.035f,.16f,.17f),red);
                BotPart(root,PrimitiveType.Cube,"Knee pad",new Vector3(side*.17f,-.43f,.13f),new Vector3(.22f,.17f,.055f),armor);
                BotPart(root,PrimitiveType.Cube,"Boot",new Vector3(side*.17f,-.78f,.07f),new Vector3(.25f,.13f,.38f),armor);
            }
        }
        public void Fire()
        {
            if(reloading||Time.time<nextShot)return;
            nextShot=Time.time+.105f;
            if(ammo<=0){UpdateHud();return;}
            ammo--;
            if(muzzleFlash!=null){muzzleFlash.intensity=3f;CancelInvoke(nameof(StopMuzzleFlash));Invoke(nameof(StopMuzzleFlash),.045f);}
            if(muzzleParticles!=null)muzzleParticles.Emit(14);
            if(weaponAudio!=null&&gunshotClip!=null)weaponAudio.PlayOneShot(gunshotClip);
            Player.ApplyRecoil();
            Ray ray=new Ray(Player.CameraTransform.position,Player.CameraTransform.forward);
            Vector3 tracerEnd=ray.origin+ray.direction*85f;
            if(Physics.Raycast(ray,out RaycastHit hit,110f))
            {
                tracerEnd=hit.point;
                var bot=hit.collider.GetComponentInParent<DZXBot>();
                if(bot!=null){bot.TakeDamage(34);ShowHitMarker();}
                var mark=GameObject.CreatePrimitive(PrimitiveType.Sphere);
                mark.name="Bullet impact";mark.transform.position=hit.point+hit.normal*.025f;
                mark.transform.localScale=Vector3.one*.055f;
                mark.GetComponent<Renderer>().sharedMaterial=Mat(new Color(.035f,.03f,.025f));
                Destroy(mark,2f);
                SpawnImpact(hit.point,hit.normal);
            }
            SpawnTracer(weaponRoot.TransformPoint(new Vector3(.29f,-.22f,1.12f)),tracerEnd);
            UpdateHud();
        }
        void ShowHitMarker()
        {
            if(hitMarker==null)return;
            hitMarker.enabled=true;hitMarker.color=Color.white;
            CancelInvoke(nameof(HideHitMarker));Invoke(nameof(HideHitMarker),.13f);
        }
        void HideHitMarker(){if(hitMarker!=null)hitMarker.enabled=false;}
        public void EnemyFire(Vector3 from,Vector3 target,float damage)
        {
            Vector3 direction=target-from;
            float distance=direction.magnitude;
            if(distance<.1f)return;
            direction/=distance;
            Vector3 rayStart=from+direction*.8f;
            if(Physics.Linecast(rayStart,target,out RaycastHit hit))
            {
                if(hit.collider.GetComponentInParent<DZXPlayerController>()!=null)
                {
                    Player.Damage(damage);
                    PlayerDamaged();
                }
            }
            SpawnEnemyTracer(from,target);
        }
        public void PlayerDamaged()
        {
            if(Hud==null)return;
            Hud.color=new Color(1f,.28f,.22f);
            CancelInvoke(nameof(ResetHudColor));Invoke(nameof(ResetHudColor),.18f);
        }
        void ResetHudColor(){if(Hud!=null)Hud.color=Color.white;}
        void SpawnEnemyTracer(Vector3 start,Vector3 end)
        {
            var go=new GameObject("DZX Enemy Tracer");
            var line=go.AddComponent<LineRenderer>();
            line.positionCount=2;line.useWorldSpace=true;line.SetPosition(0,start);line.SetPosition(1,end);
            line.startWidth=.045f;line.endWidth=.012f;line.numCapVertices=2;
            line.material=new Material(Shader.Find("Sprites/Default"));
            line.startColor=new Color(1f,.12f,.08f,.8f);line.endColor=new Color(1f,.08f,.04f,.02f);
            Destroy(go,.075f);
        }
        void SpawnTracer(Vector3 start,Vector3 end)
        {
            var go=new GameObject("DZX Bullet Tracer");
            var line=go.AddComponent<LineRenderer>();
            line.positionCount=2;line.useWorldSpace=true;line.SetPosition(0,start);line.SetPosition(1,end);
            line.startWidth=.035f;line.endWidth=.008f;line.numCapVertices=2;
            line.material=new Material(Shader.Find("Sprites/Default"));
            line.startColor=new Color(1f,.72f,.32f,.9f);line.endColor=new Color(1f,.32f,.08f,.05f);
            Destroy(go,.055f);
        }
        void SpawnImpact(Vector3 position,Vector3 normal)
        {
            var fx=new GameObject("DZX Impact Sparks");
            fx.transform.position=position;fx.transform.rotation=Quaternion.LookRotation(normal);
            var ps=fx.AddComponent<ParticleSystem>();
            var main=ps.main;main.duration=.12f;main.loop=false;main.startLifetime=.22f;
            main.startSpeed=3.2f;main.startSize=.075f;main.startColor=new Color(1f,.58f,.18f);
            main.maxParticles=12;main.stopAction=ParticleSystemStopAction.Destroy;
            var emission=ps.emission;emission.rateOverTime=0;
            emission.SetBursts(new ParticleSystem.Burst[]{new ParticleSystem.Burst(0,8,12)});
            var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=.035f;
            var velocity=ps.velocityOverLifetime;velocity.enabled=true;
            velocity.space=ParticleSystemSimulationSpace.Local;
            velocity.y=new ParticleSystem.MinMaxCurve(.6f,2.4f);
            ps.Play();
        }
        AudioClip CreateSound(string clipName,float duration,float lowHz,float highHz,float volume)
        {
            const int rate=22050;
            int count=Mathf.CeilToInt(rate*duration);
            var data=new float[count];
            for(int i=0;i<count;i++)
            {
                float t=(float)i/rate;
                float envelope=Mathf.Exp(-t*(clipName.Contains("Gunshot")?24f:34f));
                float noise=(Random.value*2f-1f);
                float low=Mathf.Sin(2f*Mathf.PI*lowHz*t);
                float high=Mathf.Sin(2f*Mathf.PI*highHz*t);
                data[i]=Mathf.Clamp((noise*.62f+low*.28f+high*.1f)*envelope*volume,-1f,1f);
            }
            var clip=AudioClip.Create(clipName,count,1,rate,false);clip.SetData(data,0);return clip;
        }
        void StopMuzzleFlash(){if(muzzleFlash!=null)muzzleFlash.intensity=0;}
        public void Reload()
        {
            if(reloading||ammo>=30||reserve<=0)return;
            StartCoroutine(ReloadRoutine());
        }
        System.Collections.IEnumerator ReloadRoutine()
        {
            reloading=true;
            if(weaponAudio!=null&&reloadClip!=null)weaponAudio.PlayOneShot(reloadClip);
            Quaternion start=weaponRoot.localRotation;
            Vector3 startPos=weaponRoot.localPosition;
            float t=0f;
            while(t<.22f)
            {
                t+=Time.deltaTime;
                float k=Mathf.Clamp01(t/.22f);
                weaponRoot.localRotation=Quaternion.Slerp(start,Quaternion.Euler(28,0,-7),k);
                weaponRoot.localPosition=Vector3.Lerp(startPos,startPos+new Vector3(0,-.2f,-.08f),k);
                yield return null;
            }
            yield return new WaitForSeconds(.38f);
            int amount=Mathf.Min(30-ammo,reserve);
            ammo+=amount;reserve-=amount;UpdateHud();
            t=0f;
            while(t<.2f)
            {
                t+=Time.deltaTime;
                float k=Mathf.Clamp01(t/.2f);
                weaponRoot.localRotation=Quaternion.Slerp(weaponRoot.localRotation,start,k);
                weaponRoot.localPosition=Vector3.Lerp(weaponRoot.localPosition,startPos,k);
                yield return null;
            }
            weaponRoot.localRotation=start;weaponRoot.localPosition=startPos;
            reloading=false;
        }
        public void BotKilled(DZXBot bot){bots.Remove(bot);kills++;UpdateHud();StartCoroutine(RespawnBot());}
        System.Collections.IEnumerator RespawnBot(){yield return new WaitForSeconds(2.5f);if(bots.Count<5)SpawnBot(Random.Range(0,1000));}
        public void UpdateHud(){if(Hud!=null)Hud.text="DEAD ZONE X  |  "+(survivalMode?"SURVIVAL":"TRAINING")+"\nHP  "+(Player!=null?Mathf.CeilToInt(Player.Health):100)+"       KILLS  "+kills+"       AMMO  "+ammo+" / "+reserve+"\nTOUCH: LEFT JOYSTICK MOVE  •  RIGHT SIDE AIM  •  FIRE";}
    }

}
