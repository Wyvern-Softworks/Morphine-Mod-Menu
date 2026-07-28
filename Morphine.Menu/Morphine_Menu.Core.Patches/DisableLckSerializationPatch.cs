using HarmonyLib;
using Liv.Lck.Telemetry;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(LckTelemetryClient), "SerializeAndSend")]
internal static class DisableLckSerializationPatch
{
	private static bool Prefix()
	{
		return false;
	}
}
