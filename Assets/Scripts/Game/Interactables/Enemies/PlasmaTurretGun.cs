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
    [SerializeField] private SoundEffectEvent ev_SoundEffectPlay;
    [SerializeField] private SoundEffectData sfx_Fire;
    [SerializeField] private SoundEffectData sfx_Enter;
    [SerializeField] private SoundEffectData sfx_Exit;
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
            ev_SoundEffectPlay.Invoke(new SoundEffectEventOption {
                data = sfx_Fire,
                position = transform.position,
                followTarget = transform
            });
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
        ev_SoundEffectPlay.Invoke(new SoundEffectEventOption {
            data = sfx_Enter,
            position = transform.position,
            followTarget = transform
        });
    }

    public void OnPlayerExit(Collider player)
    {
        if (!player.CompareTag("Player")) return;
        target = null;
        transform.rotation = Quaternion.identity;
        if (fireCoroutine == null) return;
        StopCoroutine(fireCoroutine);
        fireCoroutine = null;
        ev_SoundEffectPlay.Invoke(new SoundEffectEventOption {
            data = sfx_Exit,
            position = transform.position,
            followTarget = transform
        });
    }
}