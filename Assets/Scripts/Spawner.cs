using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public List<Cube> Spawn(Cube prefab, int count, Vector3 position, Vector3 scale)
    {
        List<Cube> cubes = new List<Cube>();

        for (int i = 0; i < count; i++)
        {
            Cube cube = Instantiate(prefab, position, Quaternion.identity);
            cube.transform.localScale = scale;

            cubes.Add(cube);
        }

        return cubes;
    }
}
