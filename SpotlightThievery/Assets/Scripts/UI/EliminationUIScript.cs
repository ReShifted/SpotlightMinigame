using UnityEngine;
using UnityEngine.UI;

public class EliminationUIScript : MonoBehaviour
{
    public TempBenPlayerboolcheck player;
    public GameObject EliminationCross;
    public Image uiImage;

    public Color eliminatedColor = new Color(150f / 255f, 150f / 255f, 150f / 255f);
    public Color normalColor = Color.white;

    private bool lastState = false;

    private void Start()
    {
        if (uiImage == null) uiImage = GetComponent<Image>();
        ApplyState(false);
    }

    private void Update()
    {
        bool eliminated = false;
        if (player == null) eliminated = true;
        else if (player.isEliminated) eliminated = true;
        else if (!player.gameObject.activeInHierarchy) eliminated = true;
        if (eliminated != lastState)
        {
            lastState = eliminated;
            ApplyState(eliminated);
        }
    }

    private void ApplyState(bool eliminated)
    {
        if (EliminationCross != null)
        {
            EliminationCross.SetActive(eliminated);
        }

        if (uiImage != null)
        {
            uiImage.color = eliminated ? eliminatedColor : normalColor;
        }
    }
}