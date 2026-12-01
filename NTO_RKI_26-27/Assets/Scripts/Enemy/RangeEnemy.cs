using System.Collections;
using UnityEngine;

public class RangeEnemy : Enemy
{
    public float BulletSpeed;
    public float AttackRange;
    public GameObject bullet;
    public bool isRecharge = true;
    private string[] strings = new string[2];
    
    public override void Update()
    {
        base.Update();
        if (Player == null) return;
        Vector3 dir = (Player.position - transform.position).normalized;
        float Magnitude = (Player.position - transform.position).magnitude;

        if (Magnitude - StopRange >= 0.2f)
        {
            rb.linearVelocity = dir * Speed;
        }
        else if(Magnitude - StopRange < 0f)
        {
            if (isRecharge) StartCoroutine(Attack(dir));
            rb.linearVelocity = -dir * Speed;
        }
        else
        {
            if(isRecharge)StartCoroutine(Attack(dir));
            rb.linearVelocity = Vector3.zero;
        }
    }
    public override void DataUpdate(EnemyData data)
    {
        if (data == null) return;
        strings[0] = "Ïèó";
        strings[1] = "Ïàó";
        base.DataUpdate(data);
        attackCD = data.AttackCD;
        AttackRange = data.AttackRange;
        BulletSpeed = data.BulletSpeed;
        bullet = data.Bullet;
        Loot = data.LootPref;
    }
    IEnumerator Attack(Vector3 dir)
    {
        isRecharge = false;
        if (bullet == null) yield break;
        AudioManager.Instance?.PlaySFX(strings[Random.Range(0, 2)]);
        Bullet _bullet = Instantiate(bullet, transform.position + dir , Quaternion.LookRotation(dir)).GetComponent<Bullet>();
        _bullet.Damage = Damage;
        _bullet.dir = dir * BulletSpeed;
        _bullet._tag = "Player";
        _bullet.Fire = fire;
        Destroy(_bullet.gameObject, AttackRange);
        yield return new WaitForSeconds(attackCD);
        isRecharge = true;
    }

}
