using HarmonyLib;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(GorillaTelemetry), "EnqueueTelemetryEvent")]
public class DisableTelemetryEnqueuePatch
{
	private static bool Prefix()
	{
		return false;
	}
}
