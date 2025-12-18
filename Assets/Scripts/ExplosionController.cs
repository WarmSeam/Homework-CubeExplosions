using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Exploder), typeof(Spawner))]

public class ExplosionController : MonoBehaviour
{
    [SerializeField, Range(0, 100)] private int _splitChance = 100;
    [SerializeField]private int _chanceReduser = 2;

    
    private Exploder _exploder;
    private Spawner _spawner;

    private int _maxChance = 100;

    private void Awake()
    {
        _exploder = GetComponent<Exploder>();
        _spawner = GetComponent<Spawner>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
            TrySplit();
    }

    private bool IsClickedOnCube()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider.gameObject == gameObject)
            return true;
        else
            return false;
    }

    private void TrySplit()
    {
        if (IsClickedOnCube())
        {
            if (Random.Range(0, _maxChance) < _splitChance)
            {
                _splitChance /= _chanceReduser;
                _exploder.Explode(_spawner.Spawn(), transform.position);
            }

            Destroy(gameObject);
        }
    }
}
