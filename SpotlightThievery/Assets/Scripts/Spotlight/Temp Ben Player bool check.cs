using UnityEngine;

public class TempBenPlayerboolcheck : MonoBehaviour
{
    public bool safeForNextRound;
    public bool insideSpotlight;
    public bool isEliminated;

    void Start()
    {
        safeForNextRound = false;
    }

    public void SetInsideSpotlight(bool value)
    {
        if (isEliminated) return;
        insideSpotlight = value;
        safeForNextRound = value;
    }

    public void Eliminate()
    {
        isEliminated = true;
        safeForNextRound = false;
        insideSpotlight = false;
        gameObject.SetActive(false);
    }
}