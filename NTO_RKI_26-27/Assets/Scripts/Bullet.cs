using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class Bullet : MonoBehaviour
{
    public int Damage;
    public float Fire;
    public Vector3 dir;
    public Rigidbody rb;
    public string _tag;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        GetComponent<Collider>().isTrigger = true;
    }

    private void Update()
    {
        rb.linearVelocity = dir;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag(_tag) && other.isTrigger == false && other.TryGetComponent<IDamage>(out var target))
        {
            target.TakeDamage(Damage,Fire);
            Destroy(gameObject);
        }
    }
}