using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exploder : MonoBehaviour
{
    [SerializeField] private float _force = 100f;
    [SerializeField] private float _radius = 10f;

    public void Explode(List<Rigidbody> cubes, Vector3 position)
    {
        foreach (var cube in cubes)
            cube.AddExplosionForce(_force, position, _radius);
    }
}
