using HarmonyLib;
using Photon.Pun;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(GameEntityManager), "JoinWithItemsRPC")]
public class JoinWithItemsPayloadGuardPatch
{
	public static bool Prefix(byte[] stateData, int[] netIds, int joiningActorNum, PhotonMessageInfo info)
	{
		return stateData.Length <= 255;
	}
}
