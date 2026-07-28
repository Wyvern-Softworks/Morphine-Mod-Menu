using Morphine_Menu.Core.Attributes;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Safety;

[Mod("Show Reports", "Safety", "Shows report notifications when reports are sent.", false, 10, ModType.Toggle, false)]
internal class ShowReports : MonoBehaviour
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
