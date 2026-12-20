using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class deplacementEnnemi : MonoBehaviour
{
    [SerializeField] GameObject joueur;
    [SerializeField] bool estMort= false;
    [SerializeField] float distancePoursuite = 5f;
    [SerializeField] float vitessePoursuite = 2f;  
    [SerializeField] float vitesseRetour = 4f; 

    NavMeshAgent agent;
     Vector3 positionInitiale;

    Animator animator;

    AudioSource audiosource;

    void Start()
    {
        animator = GetComponent<Animator>();
        audiosource = GetComponent<AudioSource>();
        positionInitiale = transform.position;
        agent = GetComponent<NavMeshAgent>();
    }    
    
    void Update()
    {
        GererDeplacement();
        
    }

    void GererDeplacement()
    {
        Vector3 direction = joueur.transform.position - transform.position;
        float distance = direction.magnitude;
        

        if (distance < distancePoursuite)
        {
            agent.SetDestination(joueur.transform.position);
        }

        else
        {
            agent.SetDestination(positionInitiale);
        }
        animator.SetFloat("Vitesse", agent.velocity.magnitude);
    }
    // Update is called once per frame

}
