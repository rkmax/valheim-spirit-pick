using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace SpiritPick;

// SpawnAbility picks m_spawnPrefab[Random.Range(...)] inside its Spawn coroutine on the caster's
// client. Each cast instantiates a fresh SpawnAbility, so narrowing this instance's array to one
// prefab before Setup starts the coroutine picks the animal without touching the shared prefab.
[HarmonyPatch(typeof(SpawnAbility), nameof(SpawnAbility.Setup))]
internal static class SpawnPatch
{
    private const string Suffix = "_spiritcaller";

    private static readonly Dictionary<string, string> Species = new Dictionary<string, string>
    {
        { "Bear", "Bjorn" + Suffix },
        { "Moose", "Moose" + Suffix },
        { "Wolf", "Wolf" + Suffix },
        { "Boar", "Boar" + Suffix },
    };

    private static void Prefix(SpawnAbility __instance, Character owner, ItemDrop.ItemData item)
    {
        if (owner == null || owner != Player.m_localPlayer)
            return;
        GameObject[] prefabs = __instance.m_spawnPrefab;
        if (prefabs == null || prefabs.Length < 2 || !IsSpiritCaller(prefabs))
            return;

        string mode = Plugin.Mode;
        if (mode == "Random")
            return;
        GameObject pick = mode == "Fill"
            ? Fill(__instance, prefabs, (Player)owner, item)
            : Named(prefabs, Species[mode]);
        if (pick == null)
            return;
        __instance.m_spawnPrefab = new[] { pick };
        Plugin.Log.LogInfo($"Summon mode {mode}: {pick.name}");
    }

    private static bool IsSpiritCaller(GameObject[] prefabs)
    {
        foreach (GameObject p in prefabs)
            if (p == null || !p.name.EndsWith(Suffix))
                return false;
        return true;
    }

    private static GameObject Named(GameObject[] prefabs, string name)
    {
        foreach (GameObject p in prefabs)
            if (p.name == name)
                return p;
        Plugin.Log.LogWarning($"{name} not in the staff's summons, leaving vanilla pick");
        return null;
    }

    // The species with the fewest followers of this player still under the cap the game enforces
    // (Tameable.UnsummonMaxInstances: item level per species), ties broken at random.
    // Null when every species is full, so the vanilla pick replaces the oldest of a random species.
    private static GameObject Fill(SpawnAbility ability, GameObject[] prefabs, Player player, ItemDrop.ItemData item)
    {
        int cap = item != null && item.m_quality > 0 ? item.m_quality : 1;
        Dictionary<string, int> following = Following(player.GetPlayerName());

        var best = new List<GameObject>();
        int fewest = int.MaxValue;
        foreach (GameObject p in prefabs)
        {
            following.TryGetValue(p.name, out int n);
            if (n >= cap)
                continue;
            if (ability.m_maxSpawned > 0
                && SpawnSystem.GetNrOfInstances(p, ability.transform.position, 0f) >= ability.m_maxSpawned)
                continue;
            if (n < fewest)
            {
                fewest = n;
                best.Clear();
            }
            if (n == fewest)
                best.Add(p);
        }
        return best.Count == 0 ? null : best[Random.Range(0, best.Count)];
    }

    private static Dictionary<string, int> Following(string playerName)
    {
        var counts = new Dictionary<string, int>();
        foreach (Character c in Character.GetAllCharacters())
        {
            ZNetView nview = c.GetComponent<ZNetView>();
            if (nview == null || !nview.IsValid() || c.IsDead())
                continue;
            if (nview.GetZDO().GetString(ZDOVars.s_follow) != playerName)
                continue;
            string prefab = Utils.GetPrefabName(c.gameObject);
            if (!prefab.EndsWith(Suffix))
                continue;
            counts.TryGetValue(prefab, out int n);
            counts[prefab] = n + 1;
        }
        return counts;
    }
}
