using Morphine_Menu.Core.Attributes;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Rig;

[Mod("Silent Hand Taps", "Rig", "Others can't hear your hand taps.", false, 6, ModType.Toggle, false)]
internal class SilentHandTapsModule : MonoBehaviour
{
	private bool bool_0;

	private void Update()
	{
		GorillaTagger.Instance.lastLeftTap = 1E+10f;
		GorillaTagger.Instance.lastRightTap = 1E+10f;
		bool_0 = false;
	}

	private void OnDisable()
	{
		if (!bool_0)
		{
			bool_0 = true;
			GorillaTagger.Instance.lastLeftTap = 0f;
			GorillaTagger.Instance.lastRightTap = 0f;
		}
	}
}
