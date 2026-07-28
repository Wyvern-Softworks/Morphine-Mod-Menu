using Morphine_Menu.Core.Attributes;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Safety;

[Mod("Property Shield", "Safety", "Blocks custom property injection on you.", false, 13, ModType.Toggle, false)]
internal class PropertyShield : MonoBehaviour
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
