using UnityEngine;
namespace DZX
{
    public class DZXPlayerController : MonoBehaviour
    {
        public Transform CameraTransform;
        public Vector2 MoveInput;
        public bool FireHeld;
        public float Health=100;
        public float LookSensitivity=0.12f;
        float pitch;
        float recoil;
        CharacterController cc;
        void Start(){cc=GetComponent<CharacterController>();}
        void Update()
        {
            Vector2 keyboard=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
            Vector2 move=MoveInput.sqrMagnitude>.01f?MoveInput:keyboard;
            Vector3 dir=transform.right*move.x+transform.forward*move.y;
            cc.SimpleMove(dir*5.2f);
            recoil=Mathf.Lerp(recoil,0f,Time.deltaTime*11f);
            CameraTransform.localRotation=Quaternion.Euler(pitch+recoil,0,0);
            if(FireHeld||Input.GetMouseButton(0))DZXGameBootstrap.Instance.Fire();
            if(Input.GetKeyDown(KeyCode.R))DZXGameBootstrap.Instance.Reload();
            if(Health<=0){Health=100;transform.position=new Vector3(0,1,0);}
        }
        public void Look(Vector2 delta)
        {
            transform.Rotate(Vector3.up*delta.x*LookSensitivity);
            pitch=Mathf.Clamp(pitch-delta.y*LookSensitivity,-78,78);
            CameraTransform.localRotation=Quaternion.Euler(pitch+recoil,0,0);
        }
        public void ApplyRecoil(){recoil=Mathf.Min(recoil+1.35f,7f);CameraTransform.localRotation=Quaternion.Euler(pitch+recoil,0,0);}
        public void Damage(float amount){Health-=amount;}
    }
}