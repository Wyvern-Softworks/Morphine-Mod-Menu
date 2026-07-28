using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Interface;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Settings;

[Mod("Theme: Original", "Settings", "Click to cycle themes", false, 1, ModType.Action, false)]
internal class ThemeOriginalModule : MonoBehaviour
{
	private readonly struct ThemeData(string name, Color color)
	{
		public readonly string Name = name;

		public readonly Color Color = color;
	}

	private static int currentIndex;

	private static readonly ThemeData[] themes = new ThemeData[12]
	{
		new ThemeData("Original", new Color(0.033f, 0.033f, 0.034f, 1f)),
		new ThemeData("Dark", new Color(0.1f, 0.1f, 0.1f, 1f)),
		new ThemeData("Red", new Color(0.5f, 0.08f, 0.08f, 1f)),
		new ThemeData("Blue", new Color(0.08f, 0.15f, 0.5f, 1f)),
		new ThemeData("Green", new Color(0.08f, 0.35f, 0.08f, 1f)),
		new ThemeData("Purple", new Color(0.35f, 0.08f, 0.5f, 1f)),
		new ThemeData("Orange", new Color(0.5f, 0.25f, 0f, 1f)),
		new ThemeData("Cyan", new Color(0f, 0.35f, 0.45f, 1f)),
		new ThemeData("Pink", new Color(0.5f, 0.15f, 0.35f, 1f)),
		new ThemeData("Gold", new Color(0.5f, 0.4f, 0f, 1f)),
		new ThemeData("White", new Color(0.7f, 0.7f, 0.7f, 1f)),
		new ThemeData("Rainbow", Color.white)
	};

	public static int CurrentIndex
	{
		get => currentIndex;
		set => currentIndex = Mathf.Clamp(value, 0, themes.Length - 1);
	}

	private void OnEnable()
	{
		currentIndex = (currentIndex + 1) % themes.Length;
		ApplyCurrentTheme();
	}

	public static string GetCurrentThemeName()
	{
		return themes[currentIndex].Name;
	}

	public static void ApplyCurrentTheme()
	{
		ThemeData theme = themes[currentIndex];
		if (theme.Name == "Rainbow")
		{
			BundleManager.bool_2 = true;
		}
		else
		{
			BundleManager.bool_2 = false;
			BundleManager.SetThemeColor(theme.Color);
		}
		BundleManager.SetThemeLabel("Theme: " + theme.Name);
	}
}
