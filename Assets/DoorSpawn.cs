using Unity.VisualScripting;
using UnityEngine;

public class DoorSpawn : MonoBehaviour
{

    LevelController levelcontroller;
    ScoreBoardManager scoreBoardManager;
    public GameObject door;

    [SerializeField]
    int axes;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreBoardManager = FindAnyObjectByType<ScoreBoardManager>();
        door.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

        Spawn();

    }

    private void Spawn()
    {
        if (scoreBoardManager.GetScore() == axes)
        {
            Debug.Log("Puerta abierta!!");
            door.gameObject.SetActive(true);

        }
    }



    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Siguiente Nivel!!");
            levelcontroller = FindAnyObjectByType<LevelController>();

            if (levelcontroller)
            {
                levelcontroller.LoadNextLevel();
            }
        }
    }
}
