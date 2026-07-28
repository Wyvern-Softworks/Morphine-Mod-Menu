using GorillaTagScripts;
using HarmonyLib;
using Morphine_Menu.Core.Modules.Overpowered;
using Morphine_Menu.Core.Utilities;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(SubscriptionManager), "GetSubscriptionSettingValue")]
public class SubscriptionSettingPatch
{
	public static bool Prefix(ref int __result)
	{
		if (!GameUtilities.IsModEnabled(typeof(UpsideDownRigModule)))
		{
			return true;
		}
		__result = int.MaxValue;
		return false;
	}
}
