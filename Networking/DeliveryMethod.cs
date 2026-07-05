using Shapez2Multiplayer.UI;
using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Networking.Handlers;

using Shapez2Multiplayer.Utilities;
using Shapez2Multiplayer.Core.Models;
namespace Shapez2Multiplayer.Networking
{
  public enum DeliveryMethod
  {
    /// <summary> Fast, fire-and-forget. Used for cursor updates, hover previews. Drops are fine. </summary>
    Unreliable,

    /// <summary> Must arrive, and must arrive in order. Used for building placement, deletion, chat. </summary>
    ReliableOrdered,

    /// <summary> Must arrive, but order doesn't matter. Good for large initial state/chunk loading. </summary>
    ReliableUnordered
  }
}