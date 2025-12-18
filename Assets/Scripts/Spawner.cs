using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Coloriser))]

public class Spawner : MonoBehaviour
{
    [SerializeField] private Cube _cube;
    [SerializeField] private Vector2Int _countCubes = new Vector2Int(2, 6);
    [SerializeField] private float _reductionParameter = 0.5f;

    private Coloriser _coloriser;

    private void Awake()
    {
        _coloriser = GetComponent<Coloriser>();
    }

    public List<Rigidbody> Spawn()
    {
        List<Rigidbody> newCubes = new List<Rigidbody>();

        int count = Random.Range(_countCubes.x, _countCubes.y);

        for (int i = 0; i < count; i++)
        {
            Cube cube = Instantiate(_cube, transform.position, Quaternion.identity);

            cube.transform.localScale *= _reductionParameter;

            if (cube.TryGetComponent(out Renderer renderer))
                renderer.material.color = _coloriser.ApplyRandomColor();

            if (cube.TryGetComponent(out Rigidbody rigidbody))
                newCubes.Add(rigidbody);
        }

        return newCubes;
    }
}
