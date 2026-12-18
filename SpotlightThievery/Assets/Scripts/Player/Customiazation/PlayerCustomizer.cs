using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerCustomizer : MonoBehaviour
{
    [System.Serializable] public class Row { public Button left, right; public TMP_Text label; }

    static readonly string[] types = { "Hat", "Neck", "Body" };
    static readonly string[] pointNames = { "HatPoint", "NeckPoint", "SuitPoint" };

    static readonly GameObject[,] chosen = new GameObject[4, 3];

    public int playerIndex;
    public Row[] rows;
    public Transform characterRoot;
    public Color selectedArrowColor = new Color(0.55f, 0.55f, 0.55f, 1f);

    readonly Transform[] points = new Transform[3];
    readonly GameObject[] spawned = new GameObject[3];

    int row;
    bool wasTaken;

    public static GameObject GetChosen(int player, int slot) => chosen[player, slot];

    void Start()
    {
        for (int i = 0; i < rows.Length; i++)
        {
            int s = i;
            rows[s].left.onClick.AddListener(() => Cycle(s, -1));
            rows[s].right.onClick.AddListener(() => Cycle(s, 1));
        }

        FindPoints();
        for (int s = 0; s < types.Length; s++) ApplyAccessory(s);
        Refresh();
    }

    void FindPoints()
    {
        var root = characterRoot ? characterRoot : transform;
        for (int s = 0; s < points.Length; s++) points[s] = null;

        foreach (var t in root.GetComponentsInChildren<Transform>(true))
            for (int s = 0; s < pointNames.Length; s++)
                if (t.name.Equals(pointNames[s], System.StringComparison.OrdinalIgnoreCase))
                    points[s] = t;

        for (int s = 0; s < pointNames.Length; s++)
            if (!points[s])
                Debug.LogWarning($"[{name}] No '{pointNames[s]}' found under '{root.name}'", root);
    }

    void ApplyAccessory(int s)
    {
        if (spawned[s]) Destroy(spawned[s]);
        spawned[s] = null;

        var prefab = chosen[playerIndex, s];
        if (!prefab || !points[s]) return;

        spawned[s] = Instantiate(prefab, points[s]);
        spawned[s].transform.localPosition = Vector3.zero;
        spawned[s].transform.localRotation = Quaternion.identity;
        Debug.Log($"[{name}] Spawned {prefab.name} on {points[s].name}", spawned[s]);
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
        ApplyAccessory(s);
        Refresh();
    }

    void Refresh()
    {
        bool taken = PlayerSelectionData.IsTaken(playerIndex);
        for (int s = 0; s < rows.Length; s++)
        {
            bool active = taken && s == row;

            string text = chosen[playerIndex, s] ? chosen[playerIndex, s].name : "None";
            rows[s].label.text = active ? "> " + text + " <" : text;

            SetArrow(rows[s].left, active);
            SetArrow(rows[s].right, active);
        }
    }

    void SetArrow(Button b, bool active)
    {
        if (b && b.targetGraphic)
            b.targetGraphic.color = active ? selectedArrowColor : Color.white;
    }
}