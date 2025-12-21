using System;
using UnityEngine;

public class ClickDetector : MonoBehaviour
{
    public event Action<GameObject> OnObjectClicked;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                OnObjectClicked?.Invoke(hit.collider.gameObject);
            }
        }
    }
}
