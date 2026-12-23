using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float turnSpeed = 12f;

    [Header("Combat")]
    public float attackRange = 2f;
    public int damage = 25;
    public float attackCooldown = 0.4f;
    public KeyCode attackKey = KeyCode.Space;

    float nextAttackTime;
    Transform cam;

    void Start()
    {
        if (Camera.main != null) cam = Camera.main.transform;
    }

    void Update()
    {
        Move();

        if ((Input.GetKeyDown(attackKey) || Input.GetMouseButtonDown(0)) && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;
            Attack();
        }
    }

    void Move()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        Vector3 input = new Vector3(x, 0, z).normalized;
        if (input == Vector3.zero) return;

        Vector3 fwd = cam != null ? cam.forward : Vector3.forward;
        Vector3 right = cam != null ? cam.right : Vector3.right;
        fwd.y = 0; right.y = 0;
        fwd.Normalize(); right.Normalize();

        Vector3 dir = fwd * input.z + right * input.x;
        transform.position += dir * speed * Time.deltaTime;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), turnSpeed * Time.deltaTime);
    }

    void Attack()
    {
        foreach (var hit in Physics.OverlapSphere(transform.position, attackRange))
        {
            var enemy = hit.GetComponentInParent<Enemy>();
            if (enemy != null) enemy.TakeDamage(damage);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}