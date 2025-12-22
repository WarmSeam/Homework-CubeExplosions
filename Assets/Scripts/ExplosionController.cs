using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Splitter), typeof(Scatter), typeof(ClickDetector))]

public class ExplosionController : MonoBehaviour
{
    private Splitter _splitter;
    private Scatter _scatter;
    private ClickDetector _clickDetector;


    private void Awake()
    {
        _splitter = GetComponent<Splitter>();
        _scatter = GetComponent<Scatter>();
        _clickDetector = GetComponent<ClickDetector>();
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
        List<Cube> scattedCubes = new List<Cube>();

        if (clickedObject == gameObject)
        {
            scattedCubes = _splitter.TrySplit();

            _scatter.Scatt(scattedCubes, transform.position);
            Destroy(gameObject);
        }
    }

}

