using System;
using BepInEx;
using BepInEx.Configuration;
using EFT.UI;
using HarmonyLib;
using UnityEngine;

namespace RememberQuestSort
{
    [BepInPlugin("local.spt.rememberquestsort", "Remember Quest Sort", "1.0.1")]
    public sealed class Plugin : BaseUnityPlugin
    {
        private static ConfigEntry<string> lastSort;
        private static string cachedSetting;
        private static EQuestsSortType? cachedColumn;
        private static bool cachedDescending;

        private void Awake()
        {
            if (Application.isBatchMode)
                return;

            lastSort = Config.Bind("Tasks", "LastSort", "",
                "Last selected quest column and arrow direction. An empty value uses the game's default.");
            new Harmony("local.spt.rememberquestsort").PatchAll(typeof(Plugin).Assembly);
        }

        [HarmonyPatch(typeof(TasksPanel), "ShowQuests")]
        private static class RestoreSort
        {
            // Show sets context-specific defaults. ShowQuests then uses these fields
            // to initialize both the header arrow and the native quest comparer.
            private static void Prefix(ref EQuestsSortType ____sortType, ref bool ____sortAscend)
            {
                string setting = lastSort.Value;
                if (!ReferenceEquals(setting, cachedSetting))
                    ReadSetting(setting);

                if (!cachedColumn.HasValue)
                    return;

                ____sortType = cachedColumn.Value;
                ____sortAscend = cachedDescending;
            }

            private static void ReadSetting(string setting)
            {
                cachedSetting = setting;
                cachedColumn = null;
                if (string.IsNullOrEmpty(setting))
                    return;

                bool descending = setting.EndsWith("/Descending", StringComparison.Ordinal);
                if (!descending && !setting.EndsWith("/Ascending", StringComparison.Ordinal))
                    return;

                int separator = setting.Length - (descending ? "/Descending".Length : "/Ascending".Length);
                if (!Enum.TryParse(setting.Substring(0, separator), out EQuestsSortType column) ||
                    !Enum.IsDefined(typeof(EQuestsSortType), column))
                    return;
                cachedColumn = column;
                cachedDescending = descending;
            }
        }

        [HarmonyPatch(typeof(TasksPanel), "Sort")]
        private static class RememberSort
        {
            private static void Prefix(EQuestsSortType __0, bool __1,
                EQuestsSortType ____sortType, bool ____sortAscend)
            {
                // The panel also invokes Sort while opening. Only a changed column
                // or direction represents a new selection.
                if (__0 == ____sortType && __1 == ____sortAscend)
                    return;

                // EFT calls ApplyDescend on the header when this flag is true.
                lastSort.Value = __0 + (__1 ? "/Descending" : "/Ascending");
            }
        }
    }
}
