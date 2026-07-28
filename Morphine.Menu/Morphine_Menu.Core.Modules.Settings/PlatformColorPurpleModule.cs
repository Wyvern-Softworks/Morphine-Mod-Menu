using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Interface;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Settings;

[Mod("Platform Color: Purple", "Settings", "Cycle platform colors", false, 2, ModType.Action, false)]
internal class PlatformColorPurpleModule : MonoBehaviour
{
	private readonly struct ColorOption(string name, Color value)
	{
		public readonly string Name = name;

		public readonly Color Color = value;
	}

	private static int currentIndex;

	private static Color currentColor = new Color(0.32f, 0.02f, 0.72f, 1f);

	private static bool isRainbow;

	private static readonly ColorOption[] colorOptions = new ColorOption[11]
	{
		new ColorOption("Purple", new Color(0.32f, 0.02f, 0.72f, 1f)),
		new ColorOption("Red", new Color(0.8f, 0.1f, 0.1f, 1f)),
		new ColorOption("Blue", new Color(0.1f, 0.2f, 0.8f, 1f)),
		new ColorOption("Green", new Color(0.1f, 0.6f, 0.1f, 1f)),
		new ColorOption("Orange", new Color(0.9f, 0.4f, 0f, 1f)),
		new ColorOption("Cyan", new Color(0f, 0.7f, 0.8f, 1f)),
		new ColorOption("Pink", new Color(0.9f, 0.3f, 0.6f, 1f)),
		new ColorOption("Yellow", new Color(0.9f, 0.9f, 0.1f, 1f)),
		new ColorOption("White", new Color(1f, 1f, 1f, 1f)),
		new ColorOption("Black", new Color(0.1f, 0.1f, 0.1f, 1f)),
		new ColorOption("Rainbow", Color.white)
	};

	public static Color CurrentColor
	{
		get => currentColor;
		set => currentColor = value;
	}

	public static bool IsRainbow
	{
		get => isRainbow;
		private set => isRainbow = value;
	}

	public static int CurrentIndex
	{
		get => currentIndex;
		set => currentIndex = Mathf.Clamp(value, 0, colorOptions.Length - 1);
	}

	private void OnEnable()
	{
		currentIndex = (currentIndex + 1) % colorOptions.Length;
		ApplyCurrentColor();
	}

	public static void ApplyCurrentColor()
	{
		ColorOption option = colorOptions[currentIndex];
		if (option.Name == "Rainbow")
		{
			isRainbow = true;
		}
		else
		{
			isRainbow = false;
			currentColor = option.Color;
		}
		BundleManager.SetPlatformColorLabel("Platform Color: " + option.Name);
	}
}
