using GorillaLocomotion;
using Morphine_Menu.Core.Attributes;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Movement;

[Mod("Low Gravity", "Movement", "Reduced gravity for floaty jumps.", false, 8, ModType.Toggle, false)]
internal class LowGravityModule : MonoBehaviour
{
	private void LateUpdate()
	{
		if (!(GTPlayer.Instance == null))
		{
			GTPlayer.Instance.maxJumpSpeed = 3f;
			GTPlayer.Instance.jumpMultiplier = 3f;
		}
	}
}
