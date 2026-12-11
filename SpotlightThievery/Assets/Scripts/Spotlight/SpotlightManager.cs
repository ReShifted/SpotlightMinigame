using System.Collections.Generic;
using UnityEngine;

public class SpotlightManager : MonoBehaviour
{

    [SerializeField] private GameObject spotlightPrefab;
    [SerializeField] private GameObject floor;
    [SerializeField] private float minDistanceBetweenSpotlights;
    [SerializeField] private List<Spotlight> activeSpotlights = new List<Spotlight>(); 
    private Collider floorCollider;
    private PlayerEliminationManager eliminationManager;
    private void Awake()
    {
        if(floor != null)
        {
            floorCollider = floor.GetComponent<Collider>();
        }

        
    }
    private void Start()
    {
        GameObject[] initialPlayers = GameObject.FindGameObjectsWithTag("Player");
        
        eliminationManager = FindAnyObjectByType<PlayerEliminationManager>();
        SpawnSpotlights(initialPlayers.Length);
        Debug.Log(initialPlayers.Length);
        eliminationManager.RefreshLists();
        
    }
    private void Update()
    {
        
    }
    public void SpawnSpotlights(int activePlayerCount)
    {

        if (spotlightPrefab == null || floor == null) return;
        activeSpotlights.Clear();
        for (int i = 1; i < activePlayerCount; i++)
        {
            Vector3 spawnPos = GetValidTargetPosition(null);
            GameObject obj = Instantiate(
                spotlightPrefab,
                spawnPos,
                Quaternion.Euler(90, 0, 0)
            );
            Spotlight spotlight = obj.GetComponent<Spotlight>();
            if (spotlight != null)
            {
                spotlight.Initialize(this);
                activeSpotlights.Add(spotlight);
            }
        }
    }
    public Vector3 GetValidTargetPosition(Spotlight reqester)
    {
        if (floorCollider == null) return Vector3.zero;
        Bounds bounds = floorCollider.bounds;
        float padding = minDistanceBetweenSpotlights * 0.5f;
        Vector3 canidate = Vector3.zero;
        int maxAttempts = 50;

        for(int attempt = 0; attempt < maxAttempts; attempt++)
        {
            canidate = new Vector3(Random.Range(bounds.min.x + padding, bounds.max.x - padding),
                bounds.max.y + 8f,
                Random.Range(bounds.min.z + padding, bounds.max.z - padding)
                );
            bool tooCLose = false;
            foreach(Spotlight other in activeSpotlights)
            {
                if (other == null || other == reqester) continue;

                float distToTarget = Vector3.Distance(canidate, other.TargetPosition);
                float distToCurrent = Vector3.Distance(canidate, other.transform.position);

                if(distToTarget < minDistanceBetweenSpotlights || distToCurrent < minDistanceBetweenSpotlights)
                {
                    tooCLose=true;
                    break;
                }
            }
            if(!tooCLose)
            {
                return canidate;
            }
        }
        return canidate;
    }
}
