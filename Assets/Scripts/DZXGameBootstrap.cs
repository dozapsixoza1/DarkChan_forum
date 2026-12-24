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
            var light=new GameObject("Sun"); var l=light.AddComponent<Light>(); l.type=LightType.Directional; l.intensity=1.1f; light.transform.rotation=Quaternion.Euler(48,-32,0);
        }
        void BuildPlayer()
        {
            var go=new GameObject("DZX Player");
            go.transform.position=new Vector3(0,1,0);
            var cc=go.AddComponent<CharacterController>(); cc.height=1.8f; cc.radius=.38f; cc.center=new Vector3(0,0,0);
            Player=go.AddComponent<DZXPlayerController>();
            var cam=new GameObject("FPS Camera"); cam.transform.SetParent(go.transform,false); cam.transform.localPosition=new Vector3(0,.65f,0);
            var c=cam.AddComponent<Camera>(); c.fieldOfView=78; c.nearClipPlane=.05f; c.farClipPlane=150; c.tag="MainCamera";
            cam.AddComponent<AudioListener>();
            Player.CameraTransform=cam.transform;
        }
        void BuildUI()
        {
            var canvasGo=new GameObject("DZX HUD");
            var canvas=canvasGo.AddComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=canvasGo.AddComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1920,1080);
            canvasGo.AddComponent<GraphicRaycaster>();
            var es=new GameObject("EventSystem"); es.AddComponent<EventSystem>(); es.AddComponent<StandaloneInputModule>();
            Hud=MakeText(canvas.transform,"",26,new Vector2(0,1),new Vector2(0,1),new Vector2(28,-25),new Vector2(520,100),TextAnchor.UpperLeft,Color.white);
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
            bot.GetComponent<Renderer>().sharedMaterial=Mat(new Color(.55f,.12f,.09f));
            var ai=bot.AddComponent<DZXBot>();ai.Manager=this;bots.Add(ai);
        }
        public void Fire()
        {
            if(Time.time<nextShot)return;
            nextShot=Time.time+.105f;
            if(ammo<=0){UpdateHud();return;}
            ammo--;
            Ray ray=new Ray(Player.CameraTransform.position,Player.CameraTransform.forward);
            if(Physics.Raycast(ray,out RaycastHit hit,110f))
            {
                var bot=hit.collider.GetComponentInParent<DZXBot>();
                if(bot!=null)bot.TakeDamage(34);
                var mark=GameObject.CreatePrimitive(PrimitiveType.Sphere);mark.transform.position=hit.point;mark.transform.localScale=Vector3.one*.07f;mark.GetComponent<Renderer>().material=Mat(Color.black);Destroy(mark,2f);
            }
            UpdateHud();
        }
        public void Reload()
        {
            if(ammo>=30||reserve<=0)return;
            int n=Mathf.Min(30-ammo,reserve);ammo+=n;reserve-=n;UpdateHud();
        }
        public void BotKilled(DZXBot bot){bots.Remove(bot);kills++;UpdateHud();StartCoroutine(RespawnBot());}
        System.Collections.IEnumerator RespawnBot(){yield return new WaitForSeconds(2.5f);if(bots.Count<5)SpawnBot(Random.Range(0,1000));}
        public void UpdateHud(){if(Hud!=null)Hud.text="DEAD ZONE X  |  TRAINING\nKILLS  "+kills+"       AMMO  "+ammo+" / "+reserve+"\nWASD / TOUCH TO MOVE  •  DRAG TO AIM";}
    }

    public class DZXPlayerController : MonoBehaviour
    {
        public Transform CameraTransform;
        public Vector2 MoveInput;
        public bool FireHeld;
        public float Health=100;
        float pitch;
        CharacterController cc;
        void Start(){cc=GetComponent<CharacterController>();}
        void Update()
        {
            Vector2 keyboard=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
            Vector2 move=MoveInput.sqrMagnitude>.01f?MoveInput:keyboard;
            Vector3 dir=transform.right*move.x+transform.forward*move.y;
            cc.SimpleMove(dir*5.2f);
            if(FireHeld||Input.GetMouseButton(0))DZXGameBootstrap.Instance.Fire();
            if(Input.GetKeyDown(KeyCode.R))DZXGameBootstrap.Instance.Reload();
            if(Health<=0){Health=100;transform.position=new Vector3(0,1,0);}
        }
        public void Look(Vector2 delta)
        {
            transform.Rotate(Vector3.up*delta.x*.12f);
            pitch=Mathf.Clamp(pitch-delta.y*.12f,-78,78);
            CameraTransform.localRotation=Quaternion.Euler(pitch,0,0);
        }
        public void Damage(float amount){Health-=amount;}
    }

    public class DZXBot : MonoBehaviour
    {
        public DZXGameBootstrap Manager;
        float health=100,attackTimer;
        Transform player;
        void Start(){player=GameObject.Find("DZX Player").transform;}
        void Update()
        {
            if(player==null)return;
            Vector3 delta=player.position-transform.position;delta.y=0;
            if(delta.magnitude>2.4f){transform.position+=delta.normalized*1.65f*Time.deltaTime;transform.rotation=Quaternion.LookRotation(delta);}
            attackTimer-=Time.deltaTime;
            if(delta.magnitude<18&&attackTimer<=0){attackTimer=1.25f;var pc=player.GetComponent<DZXPlayerController>();pc.Damage(7);}
        }
        public void TakeDamage(float amount){health-=amount;if(health<=0){Manager.BotKilled(this);Destroy(gameObject);}}
    }

    public class DZXJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform Knob; public DZXPlayerController Controller;
        RectTransform rect;
        void Awake(){rect=GetComponent<RectTransform>();}
        public void OnPointerDown(PointerEventData e){OnDrag(e);}
        public void OnDrag(PointerEventData e)
        {
            if(RectTransformUtility.ScreenPointToLocalPointInRectangle(rect,e.position,e.pressEventCamera,out Vector2 p))
            {
                Vector2 half=rect.sizeDelta*.5f;Vector2 v=new Vector2(p.x/half.x,p.y/half.y);v=Vector2.ClampMagnitude(v,1);
                Knob.anchoredPosition=new Vector2(v.x*half.x*.55f,v.y*half.y*.55f);Controller.MoveInput=v;
            }
        }
        public void OnPointerUp(PointerEventData e){Knob.anchoredPosition=Vector2.zero;Controller.MoveInput=Vector2.zero;}
    }
    public class DZXLookPad : MonoBehaviour, IPointerDownHandler, IDragHandler
    {
        public DZXPlayerController Controller; Vector2 last;
        public void OnPointerDown(PointerEventData e){last=e.position;}
        public void OnDrag(PointerEventData e){Vector2 d=e.position-last;last=e.position;Controller.Look(d);}
    }
    public class DZXFireButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public void OnPointerDown(PointerEventData e){DZXGameBootstrap.Instance.Player.FireHeld=true;}
        public void OnPointerUp(PointerEventData e){DZXGameBootstrap.Instance.Player.FireHeld=false;}
    }
    public class DZXReloadButton : MonoBehaviour, IPointerClickHandler
    {
        public void OnPointerClick(PointerEventData e){DZXGameBootstrap.Instance.Reload();}
    }
}