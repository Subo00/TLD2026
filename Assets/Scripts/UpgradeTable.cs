using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Upgrade Table")]
public class UpgradeTable : ScriptableObject
{
    [Serializable]
    public struct Level
    {
        public float value;   // stat value at this level
        public int cost;      // points needed to REACH this level
    }

    [Serializable]
    public class StatTrack
    {
        public Stat stat;
        public Level[] levels = { new Level { value = 0, cost = 0 } };  // index 0 = base
    }

    [SerializeField] StatTrack[] tracks;

    public int StatCount => Enum.GetValues(typeof(Stat)).Length;

    StatTrack Get(Stat s)
    {
        foreach (var t in tracks)
            if (t.stat == s) return t;
        return null;
    }

    public int MaxLevel(Stat s)
    {
        var t = Get(s);
        return t == null ? 0 : t.levels.Length - 1;
    }

    public float GetValue(Stat s, int level)
    {
        var t = Get(s);
        if (t == null) return 0f;
        return t.levels[Mathf.Clamp(level, 0, t.levels.Length - 1)].value;
    }

    // Cost to go from `level` to `level + 1`; -1 if already at max
    public int GetNextCost(Stat s, int level)
    {
        var t = Get(s);
        if (t == null || level + 1 >= t.levels.Length) return -1;
        return t.levels[level + 1].cost;
    }
}