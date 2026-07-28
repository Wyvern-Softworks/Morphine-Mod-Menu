using System.Collections.Generic;
using ExitGames.Client.Photon;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using Photon.Realtime;
using Photon.Voice;
using Photon.Voice.PUN;
using Photon.Voice.Unity;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Overpowered;

[Mod("SS Mute Others", "Overpowered", "Mutes other players.", false, 12, ModType.Toggle, false)]
internal class SSMuteOthersModule : MonoBehaviour
{
	private void Update()
	{
		SendOptions parallelForReplicatingTaskStreetAddress = default(SendOptions);
		if (!PhotonNetwork.InRoom)
		{
			return;
		}
		PhotonVoiceNetwork instance = PhotonVoiceNetwork.Instance;
		if ((object)instance == null)
		{
			return;
		}
		VoiceConnection voiceConnection = instance;
		if (voiceConnection.Client != null)
		{
			for (int i = 0; i < 2; i++)
			{
				voiceConnection = PhotonVoiceNetwork.Instance;
				LoadBalancingTransport client = voiceConnection.Client;
				object[] obj = new object[3]
				{
					(byte)0,
					(byte)1,
					new object[1]
					{
						new Dictionary<byte, object>
						{
							{ 1, 67 },
							{ 2, 0 },
							{ 3, 0 },
							{ 4, 0 },
							{ 5, 0 },
							{ 10, null },
							{
								11,
								(byte)0
							},
							{
								12,
								Codec.AudioOpus
							}
						}
					}
				};
				RaiseEventOptions obj2 = new RaiseEventOptions
				{
					Receivers = ReceiverGroup.Others
				};
				parallelForReplicatingTaskStreetAddress.Reliability = false;
				parallelForReplicatingTaskStreetAddress.Channel = 0;
				SendOptions sendOptions = parallelForReplicatingTaskStreetAddress;
				RaiseEventOptions raiseEventOptions = obj2;
				object customEventContent = obj;
				byte eventCode = 202;
				((LoadBalancingClient)client).OpRaiseEvent(eventCode, customEventContent, raiseEventOptions, sendOptions);
			}
			GameUtilities.FlushOutgoingCommands();
		}
	}
}
