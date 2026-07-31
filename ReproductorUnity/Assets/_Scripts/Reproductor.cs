using System.Collections.Generic;
using UnityEngine;

public class Reproductor : MonoBehaviour
{
    public AudioSource audioSource;
    public List<Cancion> canciones = new List<Cancion>();
    private int indiceActual = 0;

    public AudioClip clip1;
    public AudioClip clip2;
    public AudioClip clip3;

    void Start()
    {
        canciones.Add(new Cancion("a","a",clip1));//llenar los espacios
        canciones.Add(new Cancion("b","b",clip2));//llenar los espacios
        canciones.Add(new Cancion("c","c",clip3));//llenar los espacios

        audioSource = GetComponent<AudioSource>();
        CargarCancion(0);
    
    }
    void CargarCancion(int index)
    {
        indiceActual = index;
        audioSource.clip = canciones[indiceActual].clip; //buscamos la cancion y la mandamos a reproducir
        //canciones[indiceActual].info();
        Reproducir();
    }

    public void Reproducir()
    {
        audioSource.Play();
    }

    public void Pausar()
    {
        audioSource.Pause();
    }

    public void Siguiente()
    {
        if(indiceActual < canciones.Count - 1)
        {
            CargarCancion (indiceActual + 1);
            Reproducir();
            indiceActual -= 1;
        }
        else
        {
            CargarCancion(0);
            Reproducir();
            indiceActual = 0;
        }
    }

    public void Anterior()
    {
        if(indiceActual > 0)
        {
            CargarCancion (indiceActual - 1);
            Reproducir();
            indiceActual += 1;
        }
        else
        {
            CargarCancion(canciones.Count - 1);
            Reproducir();
            indiceActual = canciones.Count - 1;
        }
    }
}
