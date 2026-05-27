using UnityEngine;

/// <summary>
/// Componente de combate del NPC (tierra). Implementa Attack (melee) y Fire (disparo).
/// Adjunta este script al mismo GameObject que tiene el BehaviorTree.
/// </summary>
public class AICharacterCombatLand : AICharacterActions
{
    [Header("Melee")]
    [Tooltip("Daño por golpe melee")]
    public float meleeDamage = 10f;
    [Tooltip("Cooldown entre ataques melee (segundos)")]
    public float meleeRate = 1f;

    [Header("Fuego")]
    [Tooltip("Prefab de proyectil a instanciar")]
    public GameObject projectilePrefab;
    [Tooltip("Punto de salida del proyectil")]
    public Transform firePoint;
    [Tooltip("Velocidad del proyectil")]
    public float projectileSpeed = 20f;
    [Tooltip("Cooldown entre disparos (segundos)")]
    public float fireRate = 0.5f;

    private float lastMeleeTime = -Mathf.Infinity;
    private float lastFireTime = -Mathf.Infinity;

    private AIEyeNPC eye;

    private void Awake()
    {
        eye = GetComponent<AIEyeNPC>();
    }

    /// <summary>
    /// Ataque cuerpo a cuerpo — llamado por el nodo Attack.
    /// </summary>
    public virtual void Attack()
    {
        if (Time.time - lastMeleeTime < meleeRate) return;
        lastMeleeTime = Time.time;

        // Aplica daño directo al enemigo si tiene IDamageable
        if (eye != null && eye.Enemy != null)
        {
            IDamageable target = eye.Enemy.GetComponent<IDamageable>();
            target?.TakeDamage(meleeDamage);
        }

        Debug.Log($"[{name}] MELEE ATTACK");
    }

    /// <summary>
    /// Disparo a distancia — llamado por el nodo Fire.
    /// </summary>
    public virtual void Fire()
    {
        if (Time.time - lastFireTime < fireRate) return;
        lastFireTime = Time.time;

        if (projectilePrefab == null)
        {
            Debug.LogWarning($"[{name}] No hay prefab de proyectil asignado.");
            return;
        }

        Transform origin = firePoint != null ? firePoint : transform;
        GameObject proj = Instantiate(projectilePrefab, origin.position, origin.rotation);

        // Dirección hacia el enemigo
        if (eye != null && eye.Enemy != null)
        {
            Vector3 dir = (eye.Enemy.position - origin.position).normalized;
            proj.transform.rotation = Quaternion.LookRotation(dir);
            Rigidbody rb = proj.GetComponent<Rigidbody>();
            if (rb != null)
                rb.linearVelocity = dir * projectileSpeed;
        }

        Debug.Log($"[{name}] FIRE");
    }
}

/// <summary>
/// Interfaz genérica de daño. Impleméntala en los scripts de salud de tus NPCs/Player.
/// </summary>
public interface IDamageable
{
    void TakeDamage(float amount);
}