using UnityEngine;
using EcoRemediationTycoon.Economy;

namespace EcoRemediationTycoon.Remediation
{
    public class PlacementSystem : MonoBehaviour
    {
        [Header("Placement")]
        public LayerMask placementLayer = ~0; // Default to everything
        public GameObject placementPreviewPrefab;

        private RemediationEquipment selectedEquipmentPrefab;
        private GameObject currentPreview;
        private bool isPlacing;

        public void StartPlacement(RemediationEquipment equipmentPrefab)
        {
            if (EconomyManager.Instance == null || !EconomyManager.Instance.CanAfford(equipmentPrefab.cost))
            {
                Debug.Log("Not enough money");
                return;
            }

            selectedEquipmentPrefab = equipmentPrefab;
            isPlacing = true;

            if (currentPreview) Destroy(currentPreview);

            // Simple cube preview if no prefab assigned
            currentPreview = GameObject.CreatePrimitive(PrimitiveType.Cube);
            currentPreview.name = "PlacementPreview";
            currentPreview.transform.localScale = Vector3.one * 1.5f;
            currentPreview.GetComponent<Renderer>().material.color = new Color(0, 1, 0, 0.5f);
            Destroy(currentPreview.GetComponent<Collider>());
        }

        private void Update()
        {
            if (!isPlacing || selectedEquipmentPrefab == null || Camera.main == null) return;

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 200f, placementLayer))
            {
                if (currentPreview)
                    currentPreview.transform.position = hit.point + Vector3.up * 0.75f;

                if (Input.GetMouseButtonDown(0))
                {
                    PlaceEquipment(hit.point);
                }
            }

            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
            {
                CancelPlacement();
            }
        }

        private void PlaceEquipment(Vector3 position)
        {
            if (EconomyManager.Instance.Spend(selectedEquipmentPrefab.cost))
            {
                var placed = Instantiate(selectedEquipmentPrefab, position + Vector3.up * 0.75f, Quaternion.identity);
                placed.Place();

                // Give it a simple visual
                if (placed.GetComponent<Renderer>() == null)
                {
                    var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    cube.transform.SetParent(placed.transform);
                    cube.transform.localPosition = Vector3.zero;
                    cube.transform.localScale = Vector3.one * 1.2f;
                    cube.GetComponent<Renderer>().material.color = Color.cyan;
                }

                Debug.Log($"Placed {placed.equipmentName} at {position}");
            }

            CancelPlacement();
        }

        public void CancelPlacement()
        {
            isPlacing = false;
            selectedEquipmentPrefab = null;
            if (currentPreview) Destroy(currentPreview);
        }
    }
}
