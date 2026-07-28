using Photon.Realtime;

namespace Morphine_Menu.Core.Extensions;

internal static class PlayerExtensions
{
	public static VRRig GetVRRig(this Player player_0)
	{
		return GorillaGameManager.instance.FindPlayerVRRig(player_0);
	}
}
