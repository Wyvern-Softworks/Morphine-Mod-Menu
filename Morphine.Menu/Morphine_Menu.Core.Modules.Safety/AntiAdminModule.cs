using System;
using System.Collections;
using System.Collections.Generic;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Safety;

[Mod("Anti Admin", "Safety", "Auto-disconnects if an admin/dev is in the room.", false, 8, ModType.Toggle, false)]
internal class AntiAdminModule : MonoBehaviour
{
	private static readonly string[] string_0 = new string[6] { "LBAAD.", "LBAAK.", "LBADE.", "LBAGS.", "LMAPY.", "LBANI." };

	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			return;
		}
		object enumerator = ((IEnumerable<VRRig>)VRRigCache.ActiveRigs).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				VRRig current = ((IEnumerator<VRRig>)enumerator).Current;
				if (current.isLocal || current._playerOwnedCosmetics == null)
				{
					continue;
				}
				string[] array = string_0;
				foreach (string item in array)
				{
					if (current._playerOwnedCosmetics.Contains(item))
					{
						NotificationManager.ShowError("Admin detected! Disconnecting...");
						PhotonNetwork.Disconnect();
						return;
					}
				}
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
	}
}
