using UnityEngine;
namespace DZX
{
    public class DZXBot : MonoBehaviour
    {
        public DZXGameBootstrap Manager;
        float health=100,attackTimer,walkPhase;
        public float MoveSpeed=1.65f;
        public float AttackDamage=7f;
        Transform player;
        Transform[] arms=new Transform[2];
        Transform[] legs=new Transform[2];
        void Start()
        {
            var p=GameObject.Find("DZX Player");
            if(p!=null)player=p.transform;
            int arm=0,leg=0;
            foreach(Transform part in GetComponentsInChildren<Transform>())
            {
                if(part.name=="Operator arm"&&arm<2)arms[arm++]=part;
                if(part.name=="Operator leg"&&leg<2)legs[leg++]=part;
            }
        }
        void Update()
        {
            if(player==null)return;
            Vector3 delta=player.position-transform.position;delta.y=0;
            float distance=delta.magnitude;
            bool inFireRange=distance<19f;
            bool walking=distance>18f;
            if(walking)
            {
                transform.position+=delta.normalized*MoveSpeed*Time.deltaTime;
            }
            if(delta.sqrMagnitude>.001f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(delta),Time.deltaTime*8f);
            walkPhase+=Time.deltaTime*(walking?8f:2f);
            float swing=walking?Mathf.Sin(walkPhase)*32f:0f;
            for(int i=0;i<2;i++)
            {
                if(arms[i]!=null)arms[i].localRotation=Quaternion.Euler(swing*(i==0?1:-1)*.35f,0,0);
                if(legs[i]!=null)legs[i].localRotation=Quaternion.Euler(swing*(i==0?-1:1),0,0);
            }
            attackTimer-=Time.deltaTime;
            if(inFireRange&&attackTimer<=0)
            {
                attackTimer=1.45f+Random.Range(0f,.45f);
                Vector3 muzzle=transform.position+Vector3.up*.95f+transform.forward*.35f;
                Vector3 target=player.position+Vector3.up*.45f;
                if(Manager!=null)Manager.EnemyFire(muzzle,target,AttackDamage);
                else
                {
                    var pc=player.GetComponent<DZXPlayerController>();
                    if(pc!=null)pc.Damage(AttackDamage);
                }
            }
        }
        public void TakeDamage(float amount)
        {
            health-=amount;
            if(health<=0)
            {
                if(Manager!=null)Manager.BotKilled(this);
                Destroy(gameObject);
            }
        }
    }
}