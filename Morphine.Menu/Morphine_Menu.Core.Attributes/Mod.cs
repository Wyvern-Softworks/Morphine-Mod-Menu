using System;

namespace Morphine_Menu.Core.Attributes;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
internal class Mod : Attribute
{
	public string Name { get; }

	public string Category { get; }

	public string Description { get; }

	public bool DefaultEnabled { get; }

	public int Order { get; }

	public ModType Type { get; }

	public bool PCOnly { get; }

	public Mod(string name, string category, string description, bool defaultEnabled, int order, ModType type = ModType.Toggle, bool pcOnly = false)
	{
		Name = name;
		Category = category;
		Description = description;
		DefaultEnabled = defaultEnabled;
		Order = order;
		Type = type;
		PCOnly = pcOnly;
	}
}
