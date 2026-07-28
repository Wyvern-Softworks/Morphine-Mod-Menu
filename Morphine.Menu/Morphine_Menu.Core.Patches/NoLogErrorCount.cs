using HarmonyLib;
using UnityEngine;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(MonkeAgent), "LogErrorCount")]
public class NoLogErrorCount
{
	private static bool Prefix(string logString, string stackTrace, LogType type)
	{
		return false;
	}
}
