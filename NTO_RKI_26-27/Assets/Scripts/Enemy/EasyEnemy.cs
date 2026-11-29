using UnityEngine;
public class EasyEnemy : Enemy
{
    private float slow;
    public override void Update()
    {
        base.Update();
        if(Player == null) return;
        float Magnitude = (Player.position - transform.position).magnitude;
        if ( Magnitude > SlowRange)
        {
            Vector3 dir = (Player.position - transform.position).normalized;
            rb.linearVelocity = dir * Speed;
        }
        else if(Magnitude > StopRange)
        {
            if(SlowRange == 0) return;
            slow = Mathf.Max(Magnitude  / SlowRange,0.6f);
            Vector3 dir = (Player.position - transform.position).normalized;
            rb.linearVelocity = dir * Speed * slow;
        }
        else
        {
            rb.linearVelocity = Vector3.zero;
        }
    }
    public override void DataUpdate(EnemyData data)
    {
        if (data == null) return;
        base.DataUpdate(data);
        SlowRange = data.SlowRange;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && collision.gameObject.TryGetComponent<IDamage>(out var target))
        {
            target.TakeDamage(Damage,fire);
        }
        
    }
    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && collision.gameObject.TryGetComponent<IDamage>(out var target))
        {
            
            attackCD += Time.fixedDeltaTime;
            if (attackCD > 0.4f) 
            {   
                target.TakeDamage(Damage, fire);
                attackCD = 0f;
            }
        }

    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            attackCD = 0;
        }
    }
}
