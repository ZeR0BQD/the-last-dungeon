using UnityEngine;

public class PlayerInputReader : MonoBehaviour, IPlayerInput
{
    private Camera mainCamera;
    [SerializeField] private bool isActive = true;

    public Vector2 Movement { get; private set; }
    public Vector3 MouseWorldPosition { get; private set; }
    public bool IsAttackPressed { get; private set; }

    public bool IsActive
    {
        get => isActive;
        set
        {
            isActive = value;
            if (!isActive)
            {
                Movement = Vector2.zero;
                IsAttackPressed = false;
            }
        }
    }

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (!isActive)
        {
            Movement = Vector2.zero;
            IsAttackPressed = false;
            return;
        }

        Movement = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera != null)
        {
            MouseWorldPosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        }

        IsAttackPressed = Input.GetMouseButtonDown(0);
    }

    public bool IsSkillKeyDown(KeyCode key)
    {
        if (!isActive) return false;
        return Input.GetKeyDown(key);
    }
}
