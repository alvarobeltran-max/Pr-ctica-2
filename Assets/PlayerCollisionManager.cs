using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCollisionManager : MonoBehaviour
{

    LevelController levelcontroller;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter(Collision collision)
    {

    }

    internal void ProcessHit()
    {
        levelcontroller = FindAnyObjectByType<LevelController>();
        levelcontroller.ReloadLevel();
    }


}
