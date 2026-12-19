using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float attackRange = 2f;
    public int damage = 25;

    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        transform.Translate(new Vector3(x, 0, z) * speed * Time.deltaTime, Space.World);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            foreach (var hit in Physics.OverlapSphere(transform.position, attackRange))
            {
                var enemy = hit.GetComponent<Enemy>();
                if (enemy != null) enemy.TakeDamage(damage);
            }
        }
    }
}
