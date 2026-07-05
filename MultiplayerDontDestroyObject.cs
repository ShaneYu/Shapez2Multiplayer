using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
using UnityEngine;

namespace Shapez2Multiplayer
{
    public class MultiplayerDontDestroyObject : MonoBehaviour
    {
        public void Update()
        {
            MultiplayerCore.Update();
        }
    }
}
