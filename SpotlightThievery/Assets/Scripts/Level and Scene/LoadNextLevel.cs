using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class LoadNextLevel : MonoBehaviour
{
    [SerializeField] private int loadLevel;
    [SerializeField] private GameObject LevelOne;
    [SerializeField] private GameObject LevelTwo;
    [SerializeField] private GameObject LevelThree;
    [SerializeField] private GameObject LevelFour;
    [SerializeField] private TMP_Text levelNameText;

    private string LevelName;
    public int currentLevel;
    [SerializeField] private bool randomLevelLoad;
    [SerializeField] private bool LoadFixedLevel;

    private void Start()
    {
        LevelOne.SetActive(true);
        LevelTwo.SetActive(false);
        LevelThree.SetActive(false);
        LevelFour.SetActive(false); 
    }

    public void LoadRandomLevel()
    {
        if (randomLevelLoad)
        {
            loadLevel = Random.Range(0, 4);
        }
        if (LoadFixedLevel)
        {
            loadLevel++;
        }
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
    private void Update()
    {
        UpdateLevelName();
    }
    public void Level(int level)
    {
        currentLevel += level;
        UpdateLevelName();
    }

    public void UpdateLevelName()
    {
        LevelName = currentLevel.ToString();
        levelNameText.text = $"Round: {LevelName}";
    }
}