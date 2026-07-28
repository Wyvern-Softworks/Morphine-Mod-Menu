using GorillaLocomotion;
using Morphine_Menu.Core.Attributes;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Movement;

[Mod("Super Jump", "Movement", "Higher jumps without speed boost.", false, 9, ModType.Toggle, false)]
internal class SuperJumpModule : MonoBehaviour
{
	private void LateUpdate()
	{
		if (!(GTPlayer.Instance == null))
		{
			GTPlayer.Instance.maxJumpSpeed = 20f;
			GTPlayer.Instance.jumpMultiplier = 20f;
		}
	}
}
