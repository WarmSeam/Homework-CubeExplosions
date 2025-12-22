using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Spawner))]

public class Splitter : MonoBehaviour
{
    [SerializeField] private Cube _cubePrefab;
    [SerializeField] private int _chanceReduser = 2;
    [SerializeField, Range(0, 100)] private int _splitChance = 100;
    [SerializeField] private float _distanceMultiplier = 2f;
    [SerializeField] private Vector2Int _countCubes = new Vector2Int(2, 6);

    [SerializeField] private float _reductionParameter = 0.5f;

    private Spawner _spawner;

    private int _maxChance = 100;

    private void Awake()
    {
        _spawner = GetComponent<Spawner>();

        if (_countCubes.y < _countCubes.x)
            _countCubes.y = _countCubes.x;
    }

    public List<Cube> TrySplit()
    {
        List<Cube> scattedCubes = new List<Cube>();

        if (Random.Range(0, _maxChance) < _splitChance)
            scattedCubes = SplitCube();
        else
            scattedCubes = AffectNeighbours();

        return scattedCubes;
    }

    private List<Cube> SplitCube()
    {
        _splitChance /= _chanceReduser;

        int count = Random.Range(_countCubes.x, _countCubes.y + 1);
        Vector3 newScale = transform.localScale * _reductionParameter;

        return _spawner.Spawn(_cubePrefab, count, transform.position, newScale);
    }

    private List<Cube> AffectNeighbours()
    {
        List<Cube> affectedCubes = new List<Cube>();

        float size = transform.localScale.x;
        float radius = _distanceMultiplier / size;

        Collider[] colliders = Physics.OverlapSphere(transform.position, radius);

        foreach (Collider collider in colliders)
        {
            Cube affectedCube = collider.GetComponent<Cube>();

            if (affectedCube != null)
                affectedCubes.Add(affectedCube);
        }

        return affectedCubes;
    }
}

