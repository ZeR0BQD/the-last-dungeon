using UnityEngine;
using UnityEngine.Pool;

public class PrefabBullet : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    [SerializeField] private float cooldownFire = 0.7f;

    private Transform playerTransform;
    private IPlayerInput playerInput;
    private float timer = 0f;
    private ObjectPool<BulletFire> bulletPool;

    private void Awake()
    {
        playerTransform = transform.root;
        if (!TryGetComponent(out playerInput))
        {
            playerInput = GetComponentInParent<IPlayerInput>();
        }
        if (playerInput == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerInput = playerObj.GetComponent<IPlayerInput>();
        }
        InitializePool();
    }

    private void InitializePool()
    {
        bulletPool = new ObjectPool<BulletFire>(
            createFunc: CreateBullet,
            actionOnGet: bulletInstance => { },
            actionOnRelease: bulletInstance => bulletInstance.gameObject.SetActive(false),
            actionOnDestroy: bulletInstance =>
            {
                if (bulletInstance != null)
                {
                    Destroy(bulletInstance.gameObject);
                }
            },
            collectionCheck: false,
            defaultCapacity: 10,
            maxSize: 30
        );
    }

    private BulletFire CreateBullet()
    {
        GameObject bulletObj = Instantiate(bullet, new Vector3(9999f, 9999f, 0f), Quaternion.identity);
        bulletObj.SetActive(false);
        if (!bulletObj.TryGetComponent<BulletFire>(out var bulletComponent))
        {
            bulletComponent = bulletObj.AddComponent<BulletFire>();
        }
        return bulletComponent;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        bool canFire = timer > cooldownFire;

        if (canFire && playerInput != null && playerInput.IsAttackPressed)
        {
            timer = 0f;
            Fire();
        }
    }

    private void Fire()
    {
        if (bullet == null || bulletPool == null) return;

        Vector3 spawnPos = transform.position;
        Vector3 fireDirection = transform.right;

        if (playerTransform != null)
        {
            Vector3 diff = spawnPos - playerTransform.position;
            if (diff.sqrMagnitude > 0.001f)
            {
                fireDirection = diff.normalized;
            }
        }

        BulletFire bulletInstance = bulletPool.Get();
        bulletInstance.Initialize(spawnPos, fireDirection, ReturnBulletToPool);
    }

    private void ReturnBulletToPool(BulletFire bulletInstance)
    {
        if (bulletPool != null && bulletInstance != null && bulletInstance.gameObject.activeSelf)
        {
            bulletPool.Release(bulletInstance);
        }
    }
}
