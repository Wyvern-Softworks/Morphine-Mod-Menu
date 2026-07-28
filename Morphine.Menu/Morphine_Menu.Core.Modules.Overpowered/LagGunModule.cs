using ExitGames.Client.Photon;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Settings;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Overpowered;

[Mod("Lag Gun", "Overpowered", "Lags players you select.", false, 9, ModType.Toggle, false)]
internal class LagGunModule : MonoBehaviour
{
	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			GunUtilities.ReleaseGun("LagGun");
			return;
		}
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("LagGun", bool_7: true, 2.5f, bool_8: false, bool_9: true);
		GunUtilities.GunResult gunResult2 = gunResult;
		if (!gunResult2.IsActive)
		{
			gunResult2 = gunResult;
			if (gunResult2.LockedTargets.Length == 0)
			{
				return;
			}
		}
		gunResult2 = gunResult;
		if (gunResult2.CanFire)
		{
			gunResult2 = gunResult;
			if (gunResult2.LockedTargets.Length != 0)
			{
				GunUtilities.RecordShot("LagGun");
				gunResult2 = gunResult;
				method_0(gunResult2.LockedTargets);
			}
		}
	}

	private void method_0(Player[] player_0)
	{
		try
		{
			int[] array = new int[player_0.Length];
			for (int i = 0; i < player_0.Length; i++)
			{
				array[i] = player_0[i].ActorNumber;
			}
			for (int j = 0; j < LagPowerModule.int_0; j++)
			{
				PhotonNetwork.NetworkingClient.OpRaiseEvent(186, new object[1] { float.NaN }, new RaiseEventOptions
				{
					TargetActors = array
				}, SendOptions.SendUnreliable);
			}
			GameUtilities.FlushOutgoingCommands();
		}
		catch
		{
		}
	}

	private void OnDisable()
	{
		GunUtilities.ReleaseGun("LagGun");
	}

	private void OnDestroy()
	{
		GunUtilities.ReleaseGun("LagGun");
	}
}
