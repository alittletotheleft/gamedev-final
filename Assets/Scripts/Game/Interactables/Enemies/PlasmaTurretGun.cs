using System.Collections;
using UnityEngine;

public class PlasmaTurretGun : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    [SerializeField] private EnemyBulletOption bulletOption = new() {
        moveSpeed = 50f,
        lifetime = 5f,
        slowIntensity = 0.5f,
        slowDuration = 1.25f,
        mask = new LayerMask(),
    };
    [SerializeField] private Transform[] barrels;
    [SerializeField] private float fireCooldownTime = 2f;
    [SerializeField] private float rotateIdleSpeed = 50f;
    private Transform target;
    private WaitForSeconds fireCooldown;
    private Coroutine fireCoroutine;

    private void Awake()
    {
        fireCooldown = new(fireCooldownTime);
        fireCoroutine = null;
    }

    private void Update()
    {
        if (GameManager.IsPaused) return;
        if (target == null)
            Idle();
        else
            TrackTarget();
    }

    private void TrackTarget()
    {
        transform.LookAt(target);
    }

    private void Idle()
    {
        transform.eulerAngles += Vector3.up * rotateIdleSpeed * Time.deltaTime;
    }

    private IEnumerator Fire()
    {
        while (true)
        {
            // Debug.Log($"[{gameObject.name}]: Gun on cooldown...");
            yield return fireCooldown;
            // Debug.Log($"[{gameObject.name}]: Firing gun!!!");
            foreach (Transform barrel in barrels)
            {
                GameObject go = Instantiate(bullet, barrel.position, transform.rotation);
                EnemyBullet b = go.GetComponent<EnemyBullet>();
                b.Initialize(bulletOption);
            }
        }
    }

    public void OnPlayerEnter(Collider player)
    {
        if (!player.CompareTag("Player")) return;
        target = player.transform;
        if (fireCoroutine != null)
        {
            StopCoroutine(fireCoroutine);
            fireCoroutine = null;
        }
        fireCoroutine = StartCoroutine(Fire());
    }

    public void OnPlayerExit(Collider player)
    {
        if (!player.CompareTag("Player")) return;
        target = null;
        transform.rotation = Quaternion.identity;
        if (fireCoroutine == null) return;
        StopCoroutine(fireCoroutine);
        fireCoroutine = null;
    }
}