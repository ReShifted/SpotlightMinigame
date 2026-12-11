using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerCustomizer : MonoBehaviour
{
    [System.Serializable] public class Row { public Button left, right; public TMP_Text label; }

    static readonly string[] types = { "Hat", "Neck", "Body" };
    static readonly GameObject[,] chosen = new GameObject[4, 3];

    public int playerIndex;
    public Row[] rows;

    int row;
    bool wasTaken;

    void Start()
    {
        for (int i = 0; i < rows.Length; i++)
        {
            int s = i;
            rows[s].left.onClick.AddListener(() => Cycle(s, -1));
            rows[s].right.onClick.AddListener(() => Cycle(s, 1));
        }
        Refresh();

        for (int s = 0; s < types.Length; s++)
        {
            var prefab = chosen[playerIndex, s];
            if (!prefab) continue;

            foreach (var t in GetComponentsInChildren<Transform>(true))
                if (t.name.Equals(prefab.tag + "Point", System.StringComparison.OrdinalIgnoreCase))
                {
                    var acc = Instantiate(prefab, t);
                    acc.transform.localPosition = Vector3.zero;
                    acc.transform.localRotation = Quaternion.identity;
                    break;
                }
        }
    }

    void Update()
    {
        if (rows.Length == 0) return;

        bool taken = PlayerSelectionData.IsTaken(playerIndex);
        if (taken != wasTaken) { wasTaken = taken; Refresh(); }
        if (!taken) return;

        int dx = 0, dy = 0;
        var dev = PlayerSelectionData.Devices[playerIndex];
        if (dev is Gamepad p)
        {
            if (p.dpad.left.wasPressedThisFrame || p.leftStick.left.wasPressedThisFrame) dx = -1;
            if (p.dpad.right.wasPressedThisFrame || p.leftStick.right.wasPressedThisFrame) dx = 1;
            if (p.dpad.up.wasPressedThisFrame || p.leftStick.up.wasPressedThisFrame) dy = -1;
            if (p.dpad.down.wasPressedThisFrame || p.leftStick.down.wasPressedThisFrame) dy = 1;
        }
        else if (dev is Keyboard k)
        {
            if (k.aKey.wasPressedThisFrame || k.leftArrowKey.wasPressedThisFrame) dx = -1;
            if (k.dKey.wasPressedThisFrame || k.rightArrowKey.wasPressedThisFrame) dx = 1;
            if (k.wKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame) dy = -1;
            if (k.sKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame) dy = 1;
        }

        if (dy != 0) { row = (row + dy + rows.Length) % rows.Length; Refresh(); }
        if (dx != 0) Cycle(row, dx);
    }

    void Cycle(int s, int dir)
    {
        row = s;
        var list = AccessoryLibrary.all.FindAll(a => a && a.CompareTag(types[s]));
        int count = list.Count + 1;
        int now = chosen[playerIndex, s] ? list.IndexOf(chosen[playerIndex, s]) + 1 : 0;
        int next = (now + dir + count) % count;

        chosen[playerIndex, s] = next == 0 ? null : list[next - 1];
        Refresh();
    }

    void Refresh()
    {
        bool taken = PlayerSelectionData.IsTaken(playerIndex);
        for (int s = 0; s < rows.Length; s++)
        {
            string text = chosen[playerIndex, s] ? chosen[playerIndex, s].name : "None";
            rows[s].label.text = taken && s == row ? "> " + text + " <" : text;
        }
    }
}
