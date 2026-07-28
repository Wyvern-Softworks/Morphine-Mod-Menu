using UnityEngine;

namespace Morphine_Menu.Core.Utilities;

public class ModManager : MonoBehaviour
{
	public static ModManager Instance;

	private void Awake()
	{
		Object obj = Instance;
		if (obj != null)
		{
			Component component = this;
			obj = component.gameObject;
			Object.Destroy(obj);
		}
		else
		{
			Instance = this;
			Component component = this;
			obj = component.gameObject;
			Object.DontDestroyOnLoad(obj);
		}
	}
}
