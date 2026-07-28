using System.Collections.Generic;
using ExitGames.Client.Photon;
using HarmonyLib;
using Photon.Pun;
using Photon.Realtime;

namespace Morphine_Menu.Core.Modules.Safety;

[HarmonyPatch(typeof(Player), "SetCustomProperties")]
internal class PropertyShieldPatch
{
	private static bool Prefix(Player __instance, Hashtable propertiesToSet)
	{
		if (!PropertyShield.bool_0)
		{
			return true;
		}
		if (__instance != PhotonNetwork.LocalPlayer)
		{
			return true;
		}
		if (propertiesToSet != null)
		{
			Dictionary<object, object> dictionary = propertiesToSet;
			if (dictionary.Count == 1)
			{
				dictionary = propertiesToSet;
				if (dictionary.ContainsKey("didTutorial"))
				{
					return true;
				}
			}
		}
		return false;
	}
}
