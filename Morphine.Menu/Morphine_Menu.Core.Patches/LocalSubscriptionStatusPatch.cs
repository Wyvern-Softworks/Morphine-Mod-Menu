using GorillaTagScripts;
using HarmonyLib;
using Morphine_Menu.Core.Modules.Overpowered;
using Morphine_Menu.Core.Utilities;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(SubscriptionManager), "LocalSubscriptionStatus")]
public class LocalSubscriptionStatusPatch
{
	public static bool Prefix(ref SubscriptionManager.SubscriptionStatus __result)
	{
		if (!GameUtilities.IsModEnabled(typeof(UpsideDownRigModule)))
		{
			return true;
		}
		__result = SubscriptionManager.SubscriptionStatus.Active;
		return false;
	}
}
