
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float turnSpeed = 12f;

    [Header("Combat")]
    public float attackRange = 2f;
    public int damage = 25;
    public float attackCooldown = 0.4f;
    public KeyCode attackKey = KeyCode.Space;

    [Header("New Features")]
    public PlayerBlock playerBlock;
    public BagUI bagUI;

    float nextAttackTime;
    Transform cam;

    void Start()
    {
        if (Camera.main != null)
            cam = Camera.main.transform;

        if (playerBlock == null)
            playerBlock = GetComponent<PlayerBlock>();
    }

    void Update()
    {
        if (bagUI != null && bagUI.IsOpen)
            return;

        Move();

        bool mouseAttack = Input.GetMouseButtonDown(0);

        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
        {
            mouseAttack = false;
        }

        if (Input.GetKeyDown(attackKey) || mouseAttack)
        {
            AttackButton();
        }
    }

    void Move()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 input = new Vector3(x, 0, z).normalized;

        if (input == Vector3.zero)
            return;

        Vector3 fwd = cam != null
            ? cam.forward : Vector3.forward;

        Vector3 right = cam != null
            ? cam.right : Vector3.right;

        fwd.y = 0;
        right.y = 0;

        fwd.Normalize();
        right.Normalize();

        Vector3 dir = fwd * input.z + right * input.x;

        float currentSpeed = speed;

        if (playerBlock != null && playerBlock.IsBlocking)
        {
            currentSpeed *= playerBlock.blockMoveMultiplier;
        }

        transform.position +=
            dir * currentSpeed * Time.deltaTime;

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            Quaternion.LookRotation(dir),
            turnSpeed * Time.deltaTime
        );
    }

    public void AttackButton()
    {
        if (bagUI != null && bagUI.IsOpen)
            return;

        if (playerBlock != null && playerBlock.IsBlocking)
            return;

        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;

        Attack();
    }

    void Attack()
    {
        HashSet<Enemy> hitEnemies = new HashSet<Enemy>();

        foreach (var hit in Physics.OverlapSphere(
            transform.position, attackRange))
        {
            var enemy = hit.GetComponentInParent<Enemy>();

            if (enemy != null && hitEnemies.Add(enemy))
            {
                enemy.TakeDamage(damage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position, attackRange
        );
    }
}
