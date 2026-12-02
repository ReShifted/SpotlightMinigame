using UnityEngine;

public class HammerActiveUI : MonoBehaviour
{
    public PickItemUp player;
    public GameObject HammerActive;
    private bool lastState = false;

    private void Start()
    {
        if (HammerActive != null)
        {
            HammerActive.SetActive(false);
        }
    }

    private void Update()
    {
        bool isHammer = false;
        if (player != null)
        {
            isHammer = player.isHammer;
        }
        if (isHammer != lastState)
        {
            lastState = isHammer;
            ApplyState(isHammer);
        }
    }

    private void ApplyState(bool state)
    {
        if (HammerActive != null)
        {
            HammerActive.SetActive(state);
        }
    }
}