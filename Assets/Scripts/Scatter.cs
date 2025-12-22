using System.Collections.Generic;
using UnityEngine;

public class Scatter : MonoBehaviour
{
    [SerializeField] private float _force = 100f;
    [SerializeField] private float _radius = 10f;

    public void Scatt(List<Cube> cubes, Vector3 position)
    {
        foreach (var cube in cubes)
        {
            float size = cube.transform.localScale.x;

            float maxForce = _force * 5f;
            float explosionForce = _force / size;

            if(explosionForce > maxForce)
                explosionForce = maxForce;

            Rigidbody rb = cube.GetComponent<Rigidbody>();
            rb.AddExplosionForce(explosionForce, position, _radius / size);
        }
    }

}
