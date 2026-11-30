using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class TriggerWin : MonoBehaviour
{

    ScoreBoardManager scoreBoardManager;

    [SerializeField]
    TMP_Text texto;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        scoreBoardManager = FindAnyObjectByType<ScoreBoardManager>();
        texto.gameObject.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            texto.text = "Felicidades!! Puntuación: " + scoreBoardManager.GetScore();
            texto.gameObject.SetActive(true);

        }
    }
}
