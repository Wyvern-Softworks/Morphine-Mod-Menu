using GorillaTagScripts;
using HarmonyLib;
using Morphine_Menu.Core.Modules.Overpowered;
using Morphine_Menu.Core.Utilities;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(SubscriptionManager), "IsLocalSubscribed")]
public class LocalSubscribedPatch
{
	public static bool Prefix(ref bool __result)
	{
		if (!GameUtilities.IsModEnabled(typeof(UpsideDownRigModule)))
		{
			return true;
		}
		__result = true;
		return false;
	}
}
