using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public List<Rigidbody> Spawn(Cube prefab, int count, Vector3 position, Vector3 scale)
    {
        List<Rigidbody> cubes = new List<Rigidbody>();

        for (int i = 0; i < count; i++)
        {
            Cube cube = Instantiate(prefab, position, Quaternion.identity);
            cube.transform.localScale = scale;

            if (cube.TryGetComponent(out Rigidbody rb))
                cubes.Add(rb);
        }

        return cubes;
    }
}
