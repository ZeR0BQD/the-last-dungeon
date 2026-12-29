using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Selects an eligible room from the pool using weighted random, avoiding repeats when possible.
/// Falls back cleanly if the non-repeat pool is exhausted and fallback is enabled.
/// </summary>
public sealed class WeightedNoRepeatStrategy : IRoomSelectionStrategy
{
    private readonly List<RoomData> candidates = new List<RoomData>();

    public RoomData SelectNext(in RoomSelectionContext context)
    {
        if (context.Pool == null || context.Pool.Count == 0)
        {
            return null;
        }

        CollectCandidates(context, ignoreVisited: false);

        if (candidates.Count == 0 && context.AllowRepeatWhenExhausted)
        {
            CollectCandidates(context, ignoreVisited: true);
        }

        if (candidates.Count == 0)
        {
            return null;
        }

        return PickWeighted();
    }

    private void CollectCandidates(in RoomSelectionContext context, bool ignoreVisited)
    {
        candidates.Clear();

        for (int i = 0; i < context.Pool.Count; i++)
        {
            RoomData room = context.Pool[i];
            if (room == null || string.IsNullOrEmpty(room.SceneName)) continue;
            if (room.Weight <= 0) continue;
            if (room.RoomType != context.TargetType) continue;
            if (!room.HasAllTags(context.RequiredTags)) continue;
            if (!room.IsValidAtDepth(context.Depth)) continue;

            if (!ignoreVisited && !room.AllowRepeat && context.VisitedRooms != null && context.VisitedRooms.Contains(room))
            {
                continue;
            }

            if (ignoreVisited && context.CurrentRoom != null && ReferenceEquals(room, context.CurrentRoom) && context.Pool.Count > 1)
            {
                continue;
            }

            candidates.Add(room);
        }

        // If avoiding immediate self-repeat filtered out the only matching room, allow it.
        if (ignoreVisited && candidates.Count == 0)
        {
            for (int i = 0; i < context.Pool.Count; i++)
            {
                RoomData room = context.Pool[i];
                if (room == null || string.IsNullOrEmpty(room.SceneName) || room.Weight <= 0) continue;
                if (room.RoomType != context.TargetType) continue;
                if (!room.HasAllTags(context.RequiredTags)) continue;
                if (!room.IsValidAtDepth(context.Depth)) continue;

                candidates.Add(room);
            }
        }
    }

    private RoomData PickWeighted()
    {
        int totalWeight = 0;
        for (int i = 0; i < candidates.Count; i++)
        {
            totalWeight += candidates[i].Weight;
        }

        if (totalWeight <= 0) return candidates[0];

        int roll = Random.Range(0, totalWeight);
        int sum = 0;
        for (int i = 0; i < candidates.Count; i++)
        {
            sum += candidates[i].Weight;
            if (roll < sum)
            {
                return candidates[i];
            }
        }

        return candidates[0];
    }
}
