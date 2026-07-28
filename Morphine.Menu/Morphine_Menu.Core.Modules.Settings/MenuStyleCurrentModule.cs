using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Interface;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Settings;

[Mod("Menu Style: Current", "Settings", "Cycle menu appearance.", false, 17, ModType.Action, false)]
internal class MenuStyleCurrentModule : MonoBehaviour
{
	private static int currentStyle;

	private static readonly string[] styleNames = new string[2] { "Current", "Classic" };

	public static int CurrentStyle
	{
		get => currentStyle;
		set => currentStyle = Mathf.Clamp(value, 0, styleNames.Length - 1);
	}

	private void OnEnable()
	{
		currentStyle = (currentStyle + 1) % styleNames.Length;
		ApplyCurrentStyle();
		Object.Destroy(this);
	}

	public static void ApplyCurrentStyle()
	{
		BundleManager.SetMenuStyleLabel("Menu Style: " + styleNames[currentStyle]);
		BundleManager.SetMenuStyle(currentStyle);
	}
}
