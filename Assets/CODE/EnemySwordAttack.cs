
using System.Collections;
using UnityEngine;

public class EnemySwordAttack : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Enemy Movement")]
    public float detectionRange = 10f;
    public float moveSpeed = 2.5f;
    public float turnSpeed = 8f;

    [Header("Sword Combat")]
    public int attackDamage = 20;
    public float attackRange = 2f;
    public float attackCooldown = 1.2f;

    [Header("Sword Animation")]
    public Transform swordPivot;
    public float windupTime = 0.4f;
    public float swingDuration = 0.25f;
    public float returnDuration = 0.3f;

    public Vector3 windupRotation =
        new Vector3(0, -100, 0);

    public Vector3 swingRotation =
        new Vector3(0, 100, 0);

    [Header("Attack Direction")]
    [Range(0f, 180f)]
    public float attackAngle = 120f;

    PlayerHealth playerHealth;

    bool isAttacking;
    float nextAttackTime;

    Quaternion swordRestRotation;

    void Start()
    {
        if (player == null)
        {
            GameObject foundPlayer =
                GameObject.FindGameObjectWithTag("Player");

            if (foundPlayer != null)
                player = foundPlayer.transform;
        }

        if (player != null)
        {
            playerHealth =
                player.GetComponent<PlayerHealth>();
        }

        if (swordPivot != null)
        {
            swordRestRotation =
                swordPivot.localRotation;
        }
    }

    void Update()
    {
        if (player == null ||
            playerHealth == null ||
            playerHealth.IsDead)
            return;

        if (isAttacking)
            return;

        Vector3 direction =
            player.position - transform.position;

        direction.y = 0;

        float distance = direction.magnitude;

        if (distance > detectionRange)
            return;

        FacePlayer(direction);

        if (distance > attackRange)
        {
            float moveAmount = Mathf.Min(
                moveSpeed * Time.deltaTime,
                distance - attackRange
            );

            transform.position +=
                direction.normalized * moveAmount;
        }
        else if (Time.time >= nextAttackTime)
        {
            StartCoroutine(SwordAttack());
        }
    }

    void FacePlayer(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            turnSpeed * Time.deltaTime
        );
    }

    IEnumerator SwordAttack()
    {
        isAttacking = true;

        Quaternion windup =
            swordRestRotation *
            Quaternion.Euler(windupRotation);

        Quaternion swing =
            swordRestRotation *
            Quaternion.Euler(swingRotation);

        // Pull the sword back.
        yield return RotateSword(
            windup, windupTime
        );

        // Begin swinging toward the player.
        Quaternion startRotation = windup;

        float elapsed = 0f;
        bool damageChecked = false;

        while (elapsed < swingDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / swingDuration
            );

            if (swordPivot != null)
            {
                swordPivot.localRotation =
                    Quaternion.Slerp(
                        startRotation,
                        swing,
                        progress
                    );
            }

            // Check damage halfway through the swing.
            if (!damageChecked && progress >= 0.5f)
            {
                damageChecked = true;
                DamagePlayer();
            }

            yield return null;
        }

        if (!damageChecked)
            DamagePlayer();

        // Return sword to resting position.
        yield return RotateSword(
            swordRestRotation,
            returnDuration
        );

        nextAttackTime =
            Time.time + attackCooldown;

        isAttacking = false;
    }

    IEnumerator RotateSword(
        Quaternion targetRotation,
        float duration)
    {
        Quaternion startRotation =
            swordPivot != null
            ? swordPivot.localRotation
            : Quaternion.identity;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            if (swordPivot != null)
            {
                swordPivot.localRotation =
                    Quaternion.Slerp(
                        startRotation,
                        targetRotation,
                        Mathf.Clamp01(elapsed / duration)
                    );
            }

            yield return null;
        }

        if (swordPivot != null)
        {
            swordPivot.localRotation =
                targetRotation;
        }
    }

    void DamagePlayer()
    {
        if (player == null ||
            playerHealth == null ||
            playerHealth.IsDead)
            return;

        Vector3 direction =
            player.position - transform.position;

        direction.y = 0;

        float distance = direction.magnitude;

        if (distance > attackRange)
            return;

        float angle = Vector3.Angle(
            transform.forward,
            direction
        );

        if (angle > attackAngle / 2f)
            return;

        playerHealth.TakeDamage(attackDamage);

        Debug.Log("Enemy sword hit the player!");
    }

    void OnDisable()
    {
        StopAllCoroutines();
        isAttacking = false;

        if (swordPivot != null)
        {
            swordPivot.localRotation =
                swordRestRotation;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            attackRange
        );
    }
}

