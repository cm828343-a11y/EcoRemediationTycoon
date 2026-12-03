using UnityEngine;
using EcoRemediationTycoon.Economy;
using EcoRemediationTycoon.Core;

namespace EcoRemediationTycoon.Remediation
{
    public class PlacementSystem : MonoBehaviour
    {
        [Header("Placement")]
        public LayerMask placementLayer = ~0;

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

            currentPreview = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            currentPreview.name = "PlacementPreview";
            currentPreview.transform.localScale = new Vector3(1.2f, 0.8f, 1.2f);
            var rend = currentPreview.GetComponent<Renderer>();
            rend.material.color = GetEquipmentColor(equipmentPrefab.supportedPollutionType, equipmentPrefab.isAdvanced);
            Destroy(currentPreview.GetComponent<Collider>());
        }

        private void Update()
        {
            if (!isPlacing || selectedEquipmentPrefab == null || Camera.main == null) return;

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 200f, placementLayer))
            {
                if (currentPreview)
                    currentPreview.transform.position = hit.point + Vector3.up * 0.8f;

                if (Input.GetMouseButtonDown(0))
                    PlaceEquipment(hit.point);
            }

            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
                CancelPlacement();
        }

        private void PlaceEquipment(Vector3 position)
        {
            if (EconomyManager.Instance.Spend(selectedEquipmentPrefab.cost))
            {
                var placed = Instantiate(selectedEquipmentPrefab, position + Vector3.up * 0.8f, Quaternion.identity);
                placed.Place();

                // Distinct visual
                var visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                visual.transform.SetParent(placed.transform);
                visual.transform.localPosition = Vector3.zero;
                visual.transform.localScale = new Vector3(1.4f, 1f, 1.4f);
                visual.GetComponent<Renderer>().material.color = GetEquipmentColor(placed.supportedPollutionType, placed.isAdvanced);
                Destroy(visual.GetComponent<Collider>());

                Debug.Log($"Placed {placed.equipmentName}");
            }

            CancelPlacement();
        }

        public void CancelPlacement()
        {
            isPlacing = false;
            selectedEquipmentPrefab = null;
            if (currentPreview) Destroy(currentPreview);
        }

        private Color GetEquipmentColor(PollutionType type, bool advanced)
        {
            Color c = type switch
            {
                PollutionType.Water => new Color(0.2f, 0.55f, 0.95f),
                PollutionType.Air => new Color(0.7f, 0.8f, 0.95f),
                PollutionType.OilSpill => new Color(0.15f, 0.15f, 0.15f),
                PollutionType.SolidWaste => new Color(0.55f, 0.4f, 0.25f),
                PollutionType.Groundwater => new Color(0.35f, 0.45f, 0.65f),
                PollutionType.Noise => new Color(0.9f, 0.7f, 0.2f),
                _ => Color.gray
            };
            if (advanced) c = Color.Lerp(c, Color.magenta, 0.35f);
            return c;
        }
    }
}
