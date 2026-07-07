using Shapez2Multiplayer.Networking;
using Shapez2Multiplayer.Networking.Packets;
using Shapez2Multiplayer.Networking.Handlers;
using Shapez2Multiplayer.Utilities;
using Core.Dependency;
using Shapez2UILib;
using Shapez2Multiplayer.Core.Models;
using System.Collections.Generic;
using UnityEngine;

namespace Shapez2Multiplayer.UI
{
    public class HUDMultiplayerCursors : HUDPart
    {
        public static HUDMultiplayerCursors Instance { get; private set; }
        public readonly List<HUDCursor> Cursors = new List<HUDCursor>();
        public HUDCursor? HostCursor = null;
        public RectTransform RectTransform { get; private set; }
        public Canvas Canvas { get; private set; }
        public override bool NeedsGraphicsRaycaster => false;
        [Construct]
        private void Construct()
        {
            Instance = this;
            RectTransform = GetComponent<RectTransform>();
            Canvas = GetComponent<Canvas>();
        }
        public void AddCursor(PlayerIdentity identity)
        {
            GameObject CursorObject = new GameObject(identity.Name ?? $"Player {identity.UniversalId}");
            HUDCursor cursorEntry = CursorObject.AddComponent<HUDCursor>();
            cursorEntry.Identity = identity;
            CursorObject.transform.SetParent(transform);
            CursorObject.transform.localScale = Vector3.one;
            CursorObject.layer = LayerMask.NameToLayer("UI");
            RectTransform cursorRectTransform = CursorObject.AddComponent<RectTransform>();
            cursorRectTransform.sizeDelta = new Vector2(25, 25);
            UnityEngine.UI.Image cursorImage = CursorObject.AddComponent<UnityEngine.UI.Image>();
            cursorEntry.CursorImage = cursorImage;
            cursorEntry.uiRectTransform = RectTransform;
            cursorEntry.uiCamera = Canvas.worldCamera;
            cursorEntry.RectTransform = cursorRectTransform;
            this.GetDependencyResolver().Inject(cursorEntry);
            Cursors.Add(cursorEntry);
        }
        public void AddHostCursor()
        {
            GameObject CursorObject = new GameObject("Host");
            HUDCursor cursorEntry = CursorObject.AddComponent<HUDCursor>();
            CursorObject.transform.SetParent(transform);
            CursorObject.transform.localScale = Vector3.one;
            CursorObject.layer = LayerMask.NameToLayer("UI");
            RectTransform cursorRectTransform = CursorObject.AddComponent<RectTransform>();
            cursorRectTransform.sizeDelta = new Vector2(25, 25);
            UnityEngine.UI.Image cursorImage = CursorObject.AddComponent<UnityEngine.UI.Image>();
            cursorEntry.CursorImage = cursorImage;
            cursorEntry.uiRectTransform = RectTransform;
            cursorEntry.uiCamera = Canvas.worldCamera;
            cursorEntry.RectTransform = cursorRectTransform;
            this.GetDependencyResolver().Inject(cursorEntry);
            HostCursor = cursorEntry;
        }
        public bool TryGetCursor(PlayerIdentity identity, out HUDCursor cursor)
        {
            if (identity.UniversalId == 0 ||
                (MultiplayerCore.connectionManager != null &&
                 MultiplayerCore.connectionManager.ConnectionManager != null &&
                 MultiplayerCore.connectionManager.ConnectionManager.Connection != null &&
                 identity.UniversalId == MultiplayerCore.connectionManager.ConnectionManager.Connection.UniversalId))
            {
                cursor = GetOrAddHostCursor();
                return true;
            }

            foreach (var c in Cursors)
            {
                if (c.Identity != null && c.Identity.UniversalId == identity.UniversalId)
                {
                    cursor = c;
                    return true;
                }
            }

            cursor = null;
            return false;
        }
        public HUDCursor GetOrAddCursor(PlayerIdentity identity)
        {
            if (TryGetCursor(identity, out var cursor)) return cursor;
            AddCursor(identity);
            return Cursors[^1];
        }
        public HUDCursor GetOrAddHostCursor()
        {
            if (HostCursor == null) AddHostCursor();
            return HostCursor;
        }
        public void RemoveCursor(PlayerIdentity identity)
        {
            for (int i = 0; i < Cursors.Count; i++)
            {
                var cursor = Cursors[i];
                if (cursor.Identity.UniversalId == identity.UniversalId)
                {
                    cursor.Dispose();
                    GameObject.Destroy(cursor.gameObject);
                    Cursors.RemoveAt(i);
                    return;
                }
            }
        }
        public override void OnUpdate(InputDownstreamContext context)
        {
            HostCursor?.DoUpdate(context);
            foreach (var cursor in Cursors) cursor.DoUpdate(context);
        }
        public override void OnDispose()
        {
            Instance = null;
        }
    }
}
