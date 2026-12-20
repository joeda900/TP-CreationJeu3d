using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
using System.Linq; // ToList
public enum EtatJeu

{
    JEU,
    FIN
}
public class GestionJeu : MonoBehaviour
{
    public static GestionJeu instance;
    [SerializeField] List<GameObject> listeEnnemis;
    [SerializeField] TMP_Text texteEnnemi;
    public GameObject texteFin;
    public EtatJeu etatJeu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance == null)
        {
            instance = this;
        }

        else
        {
            Destroy(this.gameObject);
        }
         listeEnnemis = GameObject.FindGameObjectsWithTag("Ennemi").ToList();
    }

    // Update is called once per frame
    void Update()
    {
        texteEnnemi.text = "Ennemis restant: " + listeEnnemis.Count;
    }

    public void TuerEnnemi(GameObject Ennemi)
    {
        if (listeEnnemis.Contains(Ennemi))
        {
            listeEnnemis.Remove(Ennemi);
        }

        texteEnnemi.text = "Ennemis restant: " + listeEnnemis.Count;

        if (listeEnnemis.Count <= 0)
        {
            StartCoroutine(FinJeu());
        }
    }

        IEnumerator FinJeu()
    {
        etatJeu = EtatJeu.FIN;
        texteFin.SetActive(true);
        yield return new WaitForSeconds(1.5f);
          SceneManager.LoadScene("ecranDebut");
    }
    
    }
