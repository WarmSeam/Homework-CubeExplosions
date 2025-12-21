using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Scatter), typeof(Spawner), typeof(ClickDetector))]

public class ExplosionController : MonoBehaviour
{
    [SerializeField] private Cube _cubePrefab;
    [SerializeField] private int _chanceReduser = 2;
    [SerializeField, Range(0, 100)] private int _splitChance = 100;

    [SerializeField] private Vector2Int _countCubes = new Vector2Int(2, 6);

    [SerializeField] private float _reductionParameter = 0.5f;

    private Scatter _scatter;
    private Spawner _spawner;
    private ClickDetector _clickDetector;

    private int _maxChance = 100;

    private void Awake()
    {
        _scatter = GetComponent<Scatter>();
        _spawner = GetComponent<Spawner>();
        _clickDetector = GetComponent<ClickDetector>();

        if(_countCubes.y < _countCubes.x)
            _countCubes.y = _countCubes.x;
    }

    private void OnEnable()
    {
        _clickDetector.OnObjectClicked += HandleClick;
    }

    private void OnDisable()
    {
        _clickDetector.OnObjectClicked -= HandleClick;
    }

    private void HandleClick(GameObject clickedObject)
    {
        if (clickedObject == this.gameObject)
            SplitCube();
    }

    private void SplitCube()
    {
        if (Random.Range(0, _maxChance) < _splitChance)
        {
            _splitChance /= _chanceReduser;

            int count = Random.Range(_countCubes.x, _countCubes.y);
            Vector3 newScale = transform.localScale * _reductionParameter;

            List<Rigidbody> cubes = _spawner.Spawn(_cubePrefab, count, transform.position, newScale);

            _scatter.Scatt(cubes, transform.position);
        }

        Destroy(gameObject);
    }
}

