using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlataformaController : MonoBehaviour
{
    private Rigidbody2D plataformaRB;
    public float speed = 1f;
    public float partealta;
    public float partebaja;
    private bool sube = true;
    // Start is called before the first frame update
    void Start()
    {
        plataformaRB = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (plataformaRB.position.y >= partealta)
        {
            sube = false;
        }
        if (plataformaRB.position.y <= partebaja)
        {
            sube = true;
        }
        if (sube == true)
        {
            plataformaRB.velocity = Vector2.up * speed;
        }
        else
        {
            plataformaRB.velocity = Vector2.down * speed;
        }
    }
}
