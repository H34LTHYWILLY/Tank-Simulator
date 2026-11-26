using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IAController : MonoBehaviour
{
    TankMovement myTankMovement;
    DisparadorDeArmas myReference;

    Vector3 posicionClickada;

    void Start()
    {
        myTankMovement = GetComponent<TankMovement>();
        myReference = GetComponent<DisparadorDeArmas>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            posicionClickada = new Vector3(Input.mousePosition.x / Screen.width,
                Input.mousePosition.y / Screen.height);

            posicionClickada += new Vector3(-0.5f, -0.5f);
            posicionClickada *= 2;
            posicionClickada *= 8.8f;
        }

        float dotProduct = Vector2.Dot(transform.right, (posicionClickada - transform.position).normalized);
        float sign = Mathf.Sign(dotProduct);

        dotProduct = 1 - Mathf.Pow(1 - Mathf.Abs(dotProduct), 5);
        dotProduct *= sign;
        Debug.Log(dotProduct);
        myTankMovement.Avanzar(dotProduct);

        //if (dotProduct > 0)
        //{
        //    myTankMovement.Avanzar(1);
        //}
        //else if (dotProduct < 0)
        //{
        //    myTankMovement.Avanzar(-1);
        //}
        //else if (dotProduct == 0)
        //{
        //    myTankMovement.Avanzar(0);
        //}
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Vector3 direccion = transform.right * 3;
        Gizmos.DrawLine(transform.position, transform.position + direccion);

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, posicionClickada);
    }
}