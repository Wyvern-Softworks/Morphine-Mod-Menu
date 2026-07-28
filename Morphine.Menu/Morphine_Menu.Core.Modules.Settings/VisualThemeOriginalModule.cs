using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Interface;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Settings;

[Mod("Visual Theme: Original", "Settings", "Theme for visual mods", false, 9, ModType.Action, false)]
internal class VisualThemeOriginalModule : MonoBehaviour
{
	private readonly struct VisualTheme(string name, Color color)
	{
		public readonly string Name = name;

		public readonly Color Color = color;
	}

	private static int currentIndex;

	private static readonly VisualTheme[] visualThemes = new VisualTheme[11]
	{
		new VisualTheme("Original", Color.white),
		new VisualTheme("Purple", new Color(0.6f, 0f, 1f, 0.9f)),
		new VisualTheme("Blue", new Color(0f, 0.5f, 1f, 0.9f)),
		new VisualTheme("Red", new Color(1f, 0.1f, 0.1f, 0.9f)),
		new VisualTheme("Green", new Color(0.1f, 1f, 0.1f, 0.9f)),
		new VisualTheme("Yellow", new Color(1f, 1f, 0f, 0.9f)),
		new VisualTheme("Cyan", new Color(0f, 1f, 1f, 0.9f)),
		new VisualTheme("Pink", new Color(1f, 0.4f, 0.7f, 0.9f)),
		new VisualTheme("Orange", new Color(1f, 0.5f, 0f, 0.9f)),
		new VisualTheme("White", new Color(1f, 1f, 1f, 0.9f)),
		new VisualTheme("Rainbow", Color.white)
	};

	public static int CurrentIndex
	{
		get => currentIndex;
		set => currentIndex = Mathf.Clamp(value, 0, visualThemes.Length - 1);
	}

	public static string CurrentTheme => visualThemes[currentIndex].Name;

	private void OnEnable()
	{
		currentIndex = (currentIndex + 1) % visualThemes.Length;
		BundleManager.RefreshMenu();
		RefreshLabel();
	}

	public static void RefreshLabel()
	{
		BundleManager.SetVisualThemeLabel("Visual Theme: " + visualThemes[currentIndex].Name);
	}

	public static Color GetCurrentColor()
	{
		if (visualThemes[currentIndex].Name == "Rainbow")
		{
			return Color.HSVToRGB(Time.time * 0.2f % 1f, 0.8f, 1f);
		}
		return visualThemes[currentIndex].Color;
	}
}
