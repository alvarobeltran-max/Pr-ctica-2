using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using System.Collections;

public class EnemyNavigator : MonoBehaviour
{


    //Para crear el enemigo y que siga al jugador
    NavMeshAgent navmeshagent;
    PlayerImputController player;


    //Para que dispare automáticamente
    public GameObject rocket; //Referencia al prefab rocket
    public Transform RocketSpawnPoint; //Referencia al objeto RocketSpawnPoint
    [SerializeField]
    public float fireRate = 2f; //Velocidad de bala


    [SerializeField]
    Animator animator;

    bool walking;



    void Awake()
    {
        navmeshagent = GetComponent<NavMeshAgent>();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = FindAnyObjectByType<PlayerImputController>();
        if (player)
        {
            navmeshagent.SetDestination(player.transform.position);

            StartCoroutine(FireRoutine());
        }

        animator = GetComponentInChildren<Animator>();

    }


    //El transform. position indica la posición del jugador, y el setDestination hace que el enemigo te siga

    // Update is called once per frame
    void Update()
    {

        if (player)
        {
            navmeshagent.SetDestination(player.transform.position);
            transform.LookAt(player.transform.position);
            //Para que me sigan y me miren continuamente
        }
    }



    IEnumerator FireRoutine()
    {

        //Mientras que player no sea null, disparará rockets cada cierto tiempo

        while (player)
        {

            if (player != null)
            {
                yield return new WaitForSeconds(fireRate); //Para que lo haga cada cierto tiempo

                RocketMover newRocket = Instantiate(rocket, RocketSpawnPoint.position, this.transform.rotation).GetComponent<RocketMover>();

                newRocket.transform.LookAt(new Vector3(player.transform.position.x, this.transform.position.y + 1, player.transform.position.z));

                animator.SetTrigger("Shoot");


            }


        }



    }






    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {

            //Debug.Log("Me han dado ");
            Destroy(this.gameObject);
        }
    }


}
