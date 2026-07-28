using GorillaLocomotion;
using Morphine_Menu.Core.Attributes;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Rig;

[Mod("Steam Long Arms", "Rig", "Adjustable long arms.", false, 7, ModType.Toggle, false)]
internal class SteamLongArmsModule : MonoBehaviour
{
	public static float float_0 = 1.5f;

	private static Vector3 vector3_0 = Vector3.zero;

	private static bool bool_0 = false;

	private void OnEnable()
	{
		if (!bool_0)
		{
			vector3_0 = ((Component)GTPlayer.Instance).transform.localScale;
			bool_0 = true;
		}
	}

	private void Update()
	{
		GTPlayer.Instance.maxArmLength = 100f;
		((Component)GTPlayer.Instance).transform.localScale = vector3_0 * float_0;
	}

	private void OnDisable()
	{
		if (bool_0)
		{
			((Component)GTPlayer.Instance).transform.localScale = vector3_0;
		}
	}

	public static void RestoreOriginalScale()
	{
		if (bool_0)
		{
			((Component)GTPlayer.Instance).transform.localScale = vector3_0;
			bool_0 = false;
			vector3_0 = Vector3.zero;
		}
	}
}
