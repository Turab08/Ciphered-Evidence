using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInteractions : MonoBehaviour
{
    public float interactionDistance;
    public LayerMask interactableLayer;

    public Image pointer;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            PerformRaycast();
        }

        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactionDistance, interactableLayer))
        {
            pointer.color = Color.yellow;
        }
        else
        {
            pointer.color = Color.white;
        }
    }

    void PerformRaycast()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactionDistance, interactableLayer))
        {
            Interactable interactable = hit.collider.gameObject.GetComponent<Interactable>();

            if (interactable != null)
            {

                interactable.Interact();
            }
            else if (hit.collider.tag == "Door")
            {
                UIManager.Instance.ShowKeyPad();
            }
        }
    }
}
