using UnityEngine;

public class LoadNextLevel : MonoBehaviour
{
    [SerializeField] private int loadLevel;
    [SerializeField] private GameObject LevelOne;
    [SerializeField] private GameObject LevelTwo;
    [SerializeField] private GameObject LevelThree;
    [SerializeField] private GameObject LevelFour;

    public int currentLevel;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LevelOne.SetActive(true);
        LevelTwo.SetActive(false);
        LevelThree.SetActive(false);
        LevelFour.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LoadRandomLevel()
    {
        loadLevel = Random.Range(0, 4);

        LevelOne.SetActive(false);
        LevelTwo.SetActive(false);
        LevelThree.SetActive(false);
        LevelFour.SetActive(false);

        switch (loadLevel)
        {
            case 0:
                LevelOne.SetActive(true);
                break;

            case 1:
                LevelTwo.SetActive(true);
                break;

            case 2:
                LevelThree.SetActive(true);
                break;

            case 3:
                LevelFour.SetActive(true);
                break;
        }
    }
    public void Level(int level)
    {
        currentLevel += level; 
    }
}
