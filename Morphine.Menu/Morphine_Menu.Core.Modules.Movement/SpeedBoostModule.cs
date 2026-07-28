using GorillaLocomotion;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Settings;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Movement;

[Mod("Speed Boost", "Movement", "Increases movement speed.", false, 6, ModType.Toggle, false)]
internal class SpeedBoostModule : MonoBehaviour
{
	private float float_0;

	private float float_1;

	private void OnEnable()
	{
		float_0 = GTPlayer.Instance.maxJumpSpeed;
		float_1 = GTPlayer.Instance.jumpMultiplier;
	}

	private void LateUpdate()
	{
		if (!(GTPlayer.Instance == null))
		{
			GTPlayer.Instance.maxJumpSpeed = SpeedBoostAmount.float_0;
			GTPlayer.Instance.jumpMultiplier = SpeedBoostAmount.float_0;
		}
	}

	private void OnDisable()
	{
		if (GTPlayer.Instance != null)
		{
			GTPlayer.Instance.maxJumpSpeed = float_0;
			GTPlayer.Instance.jumpMultiplier = float_1;
		}
	}

	private void OnDestroy()
	{
		if (GTPlayer.Instance != null)
		{
			GTPlayer.Instance.maxJumpSpeed = float_0;
			GTPlayer.Instance.jumpMultiplier = float_1;
		}
	}
}
