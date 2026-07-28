using System;
using GorillaTagScripts;
using HarmonyLib;
using Morphine_Menu.Core.Modules.Overpowered;
using Morphine_Menu.Core.Utilities;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(SubscriptionManager), "GetSubscriptionDetails", new Type[] { typeof(VRRig) })]
public class SubscriptionDetailsPatch
{
	public static bool Prefix(ref SubscriptionManager.SubscriptionDetails __result)
	{
		if (!GameUtilities.IsModEnabled(typeof(UpsideDownRigModule)))
		{
			return true;
		}
		__result = new SubscriptionManager.SubscriptionDetails
		{
			active = true,
			daysAccrued = int.MaxValue,
			subscriptionFeatureSettings = new bool[2] { true, true },
			tier = int.MaxValue,
			subscriptionActiveUntilDate = DateTime.MaxValue,
			autoRenew = true,
			autoRenewMonths = int.MaxValue
		};
		return false;
	}
}
