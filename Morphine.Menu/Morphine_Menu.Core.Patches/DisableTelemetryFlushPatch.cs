using HarmonyLib;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(GorillaTelemetry), "FlushMothershipTelemetry")]
public static class DisableTelemetryFlushPatch
{
	private static bool Prefix()
	{
		return false;
	}
}
