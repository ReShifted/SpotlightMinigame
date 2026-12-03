using System;
using UnityEngine.InputSystem;

public static class PlayerSelectionData
{
    public const int SlotCount = 4;
    public static readonly InputDevice[] Devices = new InputDevice[SlotCount];

    public static bool IsTaken(int slot) => Devices[slot] != null;
    public static int SlotOf(InputDevice device) => Array.IndexOf(Devices, device);

    public static bool HasAnySelection()
    {
        foreach (var d in Devices) if (d != null) return true;
        return false;
    }
    public static bool TryClaim(int slot, InputDevice device)
    {
        if (IsTaken(slot) || SlotOf(device) >= 0) return false;
        Devices[slot] = device;
        return true;
    }

    public static void Release(InputDevice device)
    {
        int i = SlotOf(device);
        if (i >= 0) Devices[i] = null;
    }

    public static void Clear() => Array.Clear(Devices, 0, Devices.Length);
}