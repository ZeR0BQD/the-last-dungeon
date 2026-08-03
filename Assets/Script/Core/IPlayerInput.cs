using UnityEngine;

public interface IPlayerInput
{
    Vector2 Movement { get; }
    Vector3 MouseWorldPosition { get; }
    bool IsAttackPressed { get; }
    bool IsSkillKeyDown(KeyCode key);
    bool IsActive { get; set; }
}
