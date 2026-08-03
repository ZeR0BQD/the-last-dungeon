using UnityEngine;

public class crazyState : MonoBehaviour
{
    private CircleCollider2D circleCollider2D;
    private float crazyRange;
    private float defaultRange;
    private float timer = 0f;

    private void Awake()
    {
        circleCollider2D = GetComponent<CircleCollider2D>();
        if (circleCollider2D != null)
        {
            defaultRange = circleCollider2D.radius;
            crazyRange = defaultRange * 3f;
        }
    }

    private void Update()
    {
        if (circleCollider2D == null) return;

        if (timer > 0f)
        {
            timer -= Time.deltaTime;
        }
        else
        {
            circleCollider2D.radius = defaultRange;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        if (collision2D.gameObject.CompareTag("AttackFromPlayer"))
        {
            timer = 5f;
            if (circleCollider2D != null)
            {
                circleCollider2D.radius = crazyRange;
            }
        }
    }
}
