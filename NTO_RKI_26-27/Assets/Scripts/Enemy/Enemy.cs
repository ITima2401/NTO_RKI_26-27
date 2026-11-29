using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class Enemy : MonoBehaviour, IDamage
{
    public int HP;
    public int fire;
    public int MaxHP;
    public int Damage;
    public float Speed;
    public float attackCD;
    public float SlowRange;
    public float StopRange;
    public Transform Player;
    public GameObject Loot;
    protected Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        if(GameStats.Player != null) Player = GameStats.Player.transform;
    }
    public virtual void Update()
    {
        Vector3 dir = (Player.position - transform.position).normalized;
        if (dir.x <= -0.7071f) transform.eulerAngles = new Vector3(0, 0, 90); 
        else if (dir.x > 0.7071f ) transform.eulerAngles = new Vector3(0, 0, 270);
        if (dir.z <= -0.7071f) transform.eulerAngles = Vector3.zero;
        if (dir.z > 0.7071f) transform.eulerAngles = new Vector3(0, 0, 180);
    }
    public virtual void DataUpdate(EnemyData data)
    {
        if(data == null) return;
        fire = data.Fire;
        HP = data.HP;
        MaxHP = data.HP;
        Speed = data.Speed;
        Damage = data.Damage;
        StopRange = data.StopRange;
        Loot = data.LootPref;
    }
    public void TakeDamage(int damage, float fire)
    {
        ChangeHP(-damage);
        if (fire >= 1) StartCoroutine(Fire(damage, fire));
        AudioManager.Instance?.PlaySFX("Попадание");
    }
    IEnumerator Fire(int damage, float fire)
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            if (fire >= 1) { TakeDamage(damage, 0); fire--; }
            else yield break;
        }
    }
    public void ChangeHP(int hp)
    {
        HP += hp;
        if (HP > MaxHP ) HP = MaxHP;
        if ( HP <= 0 ) Death();
    }
    private void Death()
    {
        if(Loot != null) Instantiate( Loot,transform.position,Quaternion.identity );
        Destroy( this.gameObject );
    }
}
