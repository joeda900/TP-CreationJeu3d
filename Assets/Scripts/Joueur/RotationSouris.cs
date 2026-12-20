using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class RotationSouris : MonoBehaviour
{
    [SerializeField] InputAction positionSourisAction;
    [SerializeField] LayerMask coucheSol;
    [SerializeField] float distance;
    void OnEnable()
    {
        positionSourisAction.Enable();
    }
    void OnDisable()
    {
        positionSourisAction.Disable();
    }
    // Update is called once per frame
    void Update()
    {
        //Permet de detecter la souris sur le terrain afin de tourner notre personnage
        Vector2 positionSouris = positionSourisAction.ReadValue<Vector2>();
        Ray rayon = Camera.main.ScreenPointToRay(positionSouris);
        if (Physics.Raycast(rayon, out RaycastHit hit, distance, coucheSol))
        {
            Vector3 pointAuSol = hit.point;
            Vector3 direction = pointAuSol - transform.position;
            direction.y = 0;

            Quaternion rotation = Quaternion.LookRotation(direction);
            transform.rotation = rotation;
        }
    }

}
