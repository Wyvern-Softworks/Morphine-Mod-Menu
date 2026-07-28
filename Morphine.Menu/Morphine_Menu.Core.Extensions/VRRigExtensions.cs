namespace Morphine_Menu.Core.Extensions;

internal static class VRRigExtensions
{
	public static bool HasModdedCosmetic(this VRRig vrrig_0)
	{
		return vrrig_0._playerOwnedCosmetics.Contains("LBADE");
	}
}
