using HarmonyLib;
using Liv.Lck.Telemetry;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(LckTelemetryClient), "SendTelemetry")]
internal static class DisableLckTelemetryPatch
{
	private static bool Prefix()
	{
		return false;
	}
}
