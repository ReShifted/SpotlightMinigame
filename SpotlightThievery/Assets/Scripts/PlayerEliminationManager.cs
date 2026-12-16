using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerEliminationManager : MonoBehaviour
{
    public List<TempBenPlayerboolcheck> players = new List<TempBenPlayerboolcheck>();
    public List<GameObject> spotlights = new List<GameObject>();
    private SpotlightManager spotlightManager;
    private LoadNextLevel LoadNextLevel;
    private RoundCountDown countDown;
    [SerializeField] private int claimed;
    public bool AllSpotlightsClaimed = false;
    [SerializeField] private GameObject RoundIntermissionUI;
    [SerializeField] private float StartRoundIntermissionTimer;
    [SerializeField] private float CurrentRoundIntermissionTimer;
    private bool RoundIntermissionBool = false;

    private void Awake()
    {
        CurrentRoundIntermissionTimer = StartRoundIntermissionTimer;
        spotlightManager = FindAnyObjectByType<SpotlightManager>();
        LoadNextLevel = FindAnyObjectByType<LoadNextLevel>();
        countDown = FindAnyObjectByType<RoundCountDown>();
    }
    private void Start()
    {
        countDown.StartRoundPaused();
        
    }
    public void RefreshLists()
    {
        players = new List<TempBenPlayerboolcheck>(
            FindObjectsByType<TempBenPlayerboolcheck>(FindObjectsSortMode.None));

        spotlights = new List<GameObject>(
            GameObject.FindGameObjectsWithTag("Spotlight"));
    }

    private void Update()
    {
        players.RemoveAll(p => p == null);
        spotlights.RemoveAll(s => s == null);

        if (spotlights.Count > 0 && claimed >= spotlights.Count && !AllSpotlightsClaimed)
        {
            AllSpotlightsClaimed = true;
            RoundIntermissionBool = true;

            StartCoroutine(RoundIntermission());
            EndRound();
            LoadNextLevel.UpdateLevelName();
        }
        Debug.Log(players.Count);
    }

    public void AddClaimed(int amount)
    {
        claimed += amount;
    }

    private void EndRound()
    {
        
        if (RoundIntermissionBool && players.Count > 2 )
        {
            RoundIntermissionUI.SetActive(true);
        }
        else
        {
            RoundIntermissionUI.SetActive(false);
            StartRoundIntermissionTimer = 0;
        }
        if (!RoundIntermissionBool)
        {
            RoundIntermissionUI.SetActive(false);

            for (int i = players.Count - 1; i >= 0; i--)
            {
                TempBenPlayerboolcheck player = players[i];

                if (player == null)
                {
                    players.RemoveAt(i);
                    continue;
                }

                if (!player.safeForNextRound)
                {
                    player.Eliminate();
                    players.RemoveAt(i);
                }
                else
                {
                    player.safeForNextRound = false;
                    player.insideSpotlight = false;
                }
            }

            foreach (GameObject spotlight in spotlights)
            {
                if (spotlight != null)
                {
                    spotlight.tag = "Untagged";
                    Destroy(spotlight);
                }
            }

            spotlights.Clear();
            claimed = 0;
            AllSpotlightsClaimed = false;

            if (players.Count > 1 && spotlightManager != null)
            {
                LoadNextLevel.currentLevel++;
                spotlightManager.SpawnSpotlights(players.Count);
                spotlights = new List<GameObject>(
                    GameObject.FindGameObjectsWithTag("Spotlight"));

                LoadNextLevel.LoadRandomLevel();
            }
            else if (players.Count == 1)
            {
                Debug.Log($"{players[0].name} wins the game!");
                SceneManager.LoadScene("Win scene");
            }
        }
    }

    public IEnumerator RoundIntermission()
    {
        yield return new WaitForSecondsRealtime(StartRoundIntermissionTimer);

            yield return null;

            RoundIntermissionBool = false;
        StartCoroutine(countDown.StartRoundPaused());
        EndRound();
        if (players.Count > 2)
        {
            StartRoundIntermissionTimer = 3;
        }
    }
}