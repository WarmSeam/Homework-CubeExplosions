using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coloriser : MonoBehaviour
{
    public Color ApplyRandomColor()
    {
        Renderer renderer = GetComponent<Renderer>();

        return renderer.material.color = Random.ColorHSV();
    }
}
