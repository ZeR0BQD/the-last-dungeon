using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-200)]
public class RoomDirector : MonoBehaviour, IRoomDirector
{
    [SerializeField] private RunConfig runConfig;
    [SerializeField] private bool logTransitions = true;

    private readonly HashSet<RoomData> visitedRooms = new HashSet<RoomData>();
    private IRoomSelectionStrategy selectionStrategy = new WeightedNoRepeatStrategy();
    private RoomData currentRoom;
    private int combatRoomsCleared;
    private bool isTransitioning;

    public RoomData CurrentRoom => currentRoom;
    public int CombatRoomsCleared => combatRoomsCleared;
    public int TargetCombatRooms => runConfig != null ? runConfig.CombatRoomsBeforeBoss : 0;
    public bool IsBossRoom => currentRoom != null && currentRoom.RoomType == RoomType.Boss;
    public RunConfig ActiveConfig => runConfig;

    public event Action<RoomData> OnRoomChanged;

    private void Awake()
    {
        if (ServiceLocator.TryGet<IRoomDirector>(out IRoomDirector existing) && !ReferenceEquals(existing, this))
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
        ServiceLocator.Register<IRoomDirector>(this);
        SyncCurrentRoom(SceneManager.GetActiveScene().name);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private void OnDestroy()
    {
        ServiceLocator.Unregister<IRoomDirector>(this);
    }

    public void SetSelectionStrategy(IRoomSelectionStrategy strategy)
    {
        if (strategy != null)
        {
            selectionStrategy = strategy;
        }
    }

    public RoomData ResolveNextRoom()
    {
        if (runConfig == null || runConfig.RoomPool == null)
        {
            Debug.LogError("[RoomDirector] Thieu RunConfig hoac RoomPool trong Inspector.");
            return null;
        }

        int projectedCleared = combatRoomsCleared;
        if (currentRoom != null && currentRoom.RoomType == RoomType.Combat)
        {
            projectedCleared++;
        }

        bool shouldGoToBoss = projectedCleared >= runConfig.CombatRoomsBeforeBoss;
        RoomType targetType = shouldGoToBoss ? RoomType.Boss : RoomType.Combat;
        RoomTag requiredTags = shouldGoToBoss ? runConfig.RequiredBossTags : runConfig.RequiredCombatTags;

        RoomSelectionContext context = new RoomSelectionContext(
            runConfig.RoomPool.Rooms,
            visitedRooms,
            currentRoom,
            targetType,
            requiredTags,
            projectedCleared,
            runConfig.AllowRepeatWhenExhausted
        );

        RoomData selected = selectionStrategy.SelectNext(in context);

        if (selected == null)
        {
            Debug.LogWarning($"[RoomDirector] Khong tim thay phong phu hop cho loai '{targetType}' (tags: {requiredTags}, depth: {projectedCleared}).");
        }

        return selected;
    }

    public void TransitionTo(RoomData destination)
    {
        if (isTransitioning || destination == null || string.IsNullOrEmpty(destination.SceneName))
        {
            return;
        }

        if (currentRoom != null && currentRoom.RoomType == RoomType.Combat)
        {
            combatRoomsCleared++;
        }

        isTransitioning = true;

        if (logTransitions)
        {
            Debug.Log($"[RoomDirector] Chuyen phong -> {destination.SceneName} ({destination.RoomType}), combatCleared={combatRoomsCleared}/{TargetCombatRooms}");
        }

        SceneManager.LoadScene(destination.SceneName);
    }

    public void RestartRun()
    {
        ResetRunState();
        Time.timeScale = 1f;

        if (runConfig != null && runConfig.StartRoom != null && !string.IsNullOrEmpty(runConfig.StartRoom.SceneName))
        {
            isTransitioning = true;
            SceneManager.LoadScene(runConfig.StartRoom.SceneName);
        }
        else
        {
            isTransitioning = true;
            SceneManager.LoadScene(0);
        }
    }

    private void ResetRunState()
    {
        visitedRooms.Clear();
        combatRoomsCleared = 0;
        isTransitioning = false;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isTransitioning = false;
        SyncCurrentRoom(scene.name);
    }

    private void SyncCurrentRoom(string sceneName)
    {
        RoomData matched = null;

        if (runConfig != null)
        {
            if (runConfig.StartRoom != null && runConfig.StartRoom.SceneName == sceneName)
            {
                matched = runConfig.StartRoom;
            }
            else if (runConfig.RoomPool != null)
            {
                matched = runConfig.RoomPool.FindBySceneName(sceneName);
            }
        }

        currentRoom = matched;

        if (currentRoom != null)
        {
            if (currentRoom.RoomType == RoomType.Start)
            {
                visitedRooms.Clear();
                combatRoomsCleared = 0;
            }

            visitedRooms.Add(currentRoom);
        }

        OnRoomChanged?.Invoke(currentRoom);
    }
}
