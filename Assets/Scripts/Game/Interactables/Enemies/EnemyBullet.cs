using System;
using System.Collections;
using UnityEngine;

[Serializable]
public struct EnemyBulletOption
{
    public float moveSpeed;
    public float lifetime;
    public float slowIntensity;
    public float slowDuration;
    public LayerMask mask;
}

public class EnemyBullet : MonoBehaviour
{
    private EnemyBulletOption enemyBulletOption;
    
    public void Initialize(EnemyBulletOption option)
    {
        enemyBulletOption = option;
        StartCoroutine(Lifetime());
    }

    private void Update()
    {
        transform.Translate(Vector3.forward * enemyBulletOption.moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if ((enemyBulletOption.mask & (1 << other.gameObject.layer)) != 0)
        {
            Rigidbody rigidbody = other.attachedRigidbody;
            if (rigidbody == null) return;
            // if (rigidbody.CompareTag("Player"))
            if (rigidbody.TryGetComponent(out ISpeedModifiable speedModifiable))
            {
                speedModifiable.ModifySpeed(enemyBulletOption.slowIntensity, enemyBulletOption.slowDuration);
            }
            Die();
        }
    }

    private IEnumerator Lifetime()
    {
        yield return new WaitForSeconds(enemyBulletOption.lifetime);
        Die();
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}