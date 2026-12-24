using UnityEngine;
namespace DZX
{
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
            if(delta.magnitude<2.4f&&attackTimer<=0){attackTimer=1.25f;var pc=player.GetComponent<DZXPlayerController>();pc.Damage(7);}
        }
        public void TakeDamage(float amount){health-=amount;if(health<=0){Manager.BotKilled(this);Destroy(gameObject);}}
    }
}