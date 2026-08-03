using UnityEngine;

public class RotatePoint : MonoBehaviour
{
    private IPlayerInput playerInput;

    private void Awake()
    {
        playerInput = GetComponent<IPlayerInput>();
        if (playerInput == null)
        {
            playerInput = GetComponentInParent<IPlayerInput>();
        }
        if (playerInput == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerInput = playerObj.GetComponent<IPlayerInput>();
        }
    }

    private void Update()
    {
        if (playerInput == null) return;

        Vector3 mousePos = playerInput.MouseWorldPosition;
        Vector3 aimDirection = mousePos - transform.position;
        float aimAngle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, aimAngle);
    }
}
