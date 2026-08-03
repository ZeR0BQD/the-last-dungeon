using System;
using UnityEngine;

public class BulletFire : MonoBehaviour
{
    public float force = 10f;
    public float maxLifeTime = 3f;

    private Vector3 direction;
    private float lifeTimer;
    private Action<BulletFire> returnToPool;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(Vector3 spawnPosition, Vector3 fireDirection, Action<BulletFire> onReturnToPool)
    {
        transform.position = spawnPosition;
        direction = fireDirection;
        returnToPool = onReturnToPool;
        lifeTimer = 0f;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(Vector3.forward, direction * -1f);
            transform.rotation = targetRotation;
        }

        if (rb != null)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector2.zero;
#else
            rb.velocity = Vector2.zero;
#endif
            rb.angularVelocity = 0f;
        }

        gameObject.SetActive(true);
    }

    private void Update()
    {
        transform.position += direction * (force * Time.deltaTime);

        lifeTimer += Time.deltaTime;
        if (lifeTimer >= maxLifeTime)
        {
            Deactivate();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        if (!collision2D.gameObject.CompareTag("Player"))
        {
            Deactivate();
        }
    }

    private void Deactivate()
    {
        if (returnToPool != null)
        {
            Action<BulletFire> callback = returnToPool;
            returnToPool = null;
            callback.Invoke(this);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
