using System.Collections.Generic;
using UnityEngine;

public class AccessoryLibrary : MonoBehaviour
{
    public static List<GameObject> all = new List<GameObject>();

    public List<GameObject> accessories;   // press + and drag prefabs in (tag each one Hat / Neck / Body)

    void Awake() => all = accessories;
}
