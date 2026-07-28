using Morphine_Menu.Core.Attributes;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Safety;

[Mod("Anti Force", "Safety", "Blocks wind and force zones.", false, 12, ModType.Toggle, false)]
internal class AntiForce : MonoBehaviour
{
	public static bool bool_0;

	private void OnEnable()
	{
		bool_0 = true;
	}

	private void OnDisable()
	{
		bool_0 = false;
	}
}
