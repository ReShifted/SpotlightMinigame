using UnityEngine;

public class PlayerClaimedSpotlightCheck : MonoBehaviour
{
    public TempBenPlayerboolcheck player;
    public GameObject Checkmark;
    private bool lastState = false;
    //if safeForNextRound is true then show the checkmark, if false then hide it

    private void Start()
    {
        if (Checkmark != null)
        {
            Checkmark.SetActive(false);
        }
    }

    private void Update()
    {
        if (player != null)
        {
            bool isSafe = player.safeForNextRound;
            if (isSafe != lastState)
            {
                lastState = isSafe;
                ApplyState(isSafe);
            }
        }
    }

    private void ApplyState(bool state)
    {
        if (Checkmark != null)
        {
            Checkmark.SetActive(state);
        }
    }
}