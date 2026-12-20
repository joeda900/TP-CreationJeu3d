using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;
public enum EtatPerso
{
    VIE,
    MORT
}
public class Perso : MonoBehaviour
{
    [SerializeField] EtatPerso etatPerso;

    [Header("Scrpits")]

    [SerializeField] RotationSouris rotationSouris;


    [Header ("Inputs")]    
    [SerializeField] InputAction deplacementAction;
    [SerializeField] InputAction boutonRestart;
    [SerializeField] InputAction tirAction; 

    [Header ("Textes")]
    [SerializeField] TMP_Text munitionsTexte;
    [SerializeField] Transform positionTir;

    [Header("Audio")]
    [SerializeField] AudioClip sonFusil;
    [SerializeField] AudioClip sonRecharge;

    [Header ("Components")]
    [SerializeField] AudioSource audioSource;    
    [SerializeField] Animator animator;
    [SerializeField] CharacterController characterController;    
    [SerializeField] GameObject projectile;
    public  GameObject texteMort;

    [Header ("Nombres")]
    [SerializeField] float delaiTir;
    int munitions = 6;
    int score = 0;
    [SerializeField] float vitesseDeplacement = 80f;


    void OnEnable()
    {
        deplacementAction.Enable();
        tirAction.Enable();
        boutonRestart.Enable();
    }//Fin 
    void OnDisable()
    {
        deplacementAction.Disable();
        tirAction.Disable();
        boutonRestart.Disable();
        }
    void Awake()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        rotationSouris = GetComponent<RotationSouris>();
        etatPerso = EtatPerso.VIE;
    }

    void Update()
    {
        Vector2 deplacementInput = deplacementAction.ReadValue<Vector2>();
        Vector3 deplacementGeneral = (Vector3.forward * deplacementInput.y) + (Vector3.right * deplacementInput.x);

        MettreAJourDeplacementHorizontal(deplacementGeneral * vitesseDeplacement);

        //Gestion des animations idle/walking
        animator.SetFloat("vitesse", deplacementGeneral.magnitude); 

        if (tirAction.WasPressedThisFrame() && etatPerso == EtatPerso.VIE){
            GameObject clone= Instantiate(projectile, positionTir.position + Vector3.up + Vector3.forward, positionTir.rotation);
            clone.SetActive(true);
            /*Debug.Log("POW");*/
            munitions--;
            munitionsTexte.text = "Ammo:" + munitions + "/6";
            audioSource.PlayOneShot(sonFusil);
    }

        if (munitions==0)
        {
            tirAction.Disable();
        }

        else
        {
            tirAction.Enable();
        }

    if (boutonRestart.WasPressedThisFrame() && etatPerso == EtatPerso.MORT)
    {
        SceneManager.LoadScene("Jeu");
        Debug.Log("RESTART");
        
    }

    }

    public void MettreAJourDeplacementHorizontal(Vector3 direction)
    {
        characterController.Move(direction * Time.deltaTime);
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.tag == "Munition")
        {
            munitions +=3;
            munitionsTexte.text = "Ammo:" + munitions + "/6";
            Destroy(hit.gameObject);
            audioSource.PlayOneShot(sonRecharge);
        }

        if (hit.gameObject.tag == "Danger")
        {
        Mourir();
         Debug.Log("OOUUUAAAARGHHH");
        }
    }

    public void Mourir()
    {
        etatPerso = EtatPerso.MORT;
        animator.SetTrigger("mort");
        texteMort.SetActive(true);
        deplacementAction.Disable();
        tirAction.Disable();
        characterController.enabled = false;
        rotationSouris.enabled = false;


    }


}
