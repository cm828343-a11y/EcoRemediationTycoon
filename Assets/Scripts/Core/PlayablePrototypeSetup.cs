using UnityEngine;
using UnityEngine.UI;
using EcoRemediationTycoon.Core;
using EcoRemediationTycoon.Economy;
using EcoRemediationTycoon.Pollution;
using EcoRemediationTycoon.Remediation;
using EcoRemediationTycoon.UI;

namespace EcoRemediationTycoon.Core
{
    /// <summary>
    /// Drop this on any GameObject (or an empty scene) and press Play.
    /// It creates ground, camera, full UI, and wires the core loop so the game is immediately playable.
    /// </summary>
    public class PlayablePrototypeSetup : MonoBehaviour
    {
        private void Awake()
        {
            CreateGround();
            EnsureCamera();
            CreateFullUI();
            EnsureAllManagers();
            GenerateContent();
        }

        private void CreateGround()
        {
            if (GameObject.Find("Ground") != null) return;

            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(10, 1, 10);
            ground.GetComponent<Renderer>().material.color = new Color(0.3f, 0.5f, 0.3f);
        }

        private void EnsureCamera()
        {
            if (Camera.main != null) return;

            var camGo = new GameObject("Main Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.tag = "MainCamera";
            camGo.transform.position = new Vector3(0, 15, -10);
            camGo.transform.LookAt(Vector3.zero);
        }

        private void EnsureAllManagers()
        {
            Ensure<GameManager>();
            Ensure<TimeManager>();
            Ensure<PollutionManager>();
            Ensure<EconomyManager>();
            Ensure<UnlockManager>();
            Ensure<EquipmentCatalog>();
            Ensure<SaveManager>();
            Ensure<CleanupRewardSystem>();
            Ensure<WorldVisualsManager>();
            Ensure<LevelManager>();
            Ensure<PlacementSystem>();
            Ensure<EquipmentRunner>();
            Ensure<ContaminationTester>();
        }

        private void Ensure<T>() where T : Component
        {
            if (FindObjectOfType<T>() == null)
            {
                var go = new GameObject(typeof(T).Name);
                go.AddComponent<T>();
            }
        }

        private void GenerateContent()
        {
            var factory = FindObjectOfType<EquipmentDataFactory>() ?? gameObject.AddComponent<EquipmentDataFactory>();
            factory.GenerateStarterSet();

            var levels = FindObjectOfType<SampleLevelConfigs>() ?? gameObject.AddComponent<SampleLevelConfigs>();
            levels.GenerateSampleLevels();

            // Start tutorial if available
            var tutorial = FindObjectOfType<TutorialManager>() ?? gameObject.AddComponent<TutorialManager>();
            if (!tutorial.HasCompletedTutorial())
                tutorial.StartTutorial();
        }

        private void CreateFullUI()
        {
            var canvasGo = new GameObject("PrototypeCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGo.AddComponent<GraphicRaycaster>();

            // Top bar - Date, Money, Contamination
            CreateText(canvasGo.transform, "DateText", new Vector2(0, 1), new Vector2(0.3f, 1), new Vector2(10, -30), "Date: 01/2026", 20);
            CreateText(canvasGo.transform, "MoneyText", new Vector2(0.35f, 1), new Vector2(0.65f, 1), new Vector2(0, -30), "$500", 20);
            CreateText(canvasGo.transform, "ContaminationText", new Vector2(0.7f, 1), new Vector2(1, 1), new Vector2(-10, -30), "100%", 20);

            // Time speed buttons
            CreateButton(canvasGo.transform, "Speed1x", new Vector2(0, 0.85f), new Vector2(0.15f, 0.95f), "1x", () => TimeManager.Instance?.SetTimeScale(1f));
            CreateButton(canvasGo.transform, "Speed4x", new Vector2(0.16f, 0.85f), new Vector2(0.31f, 0.95f), "4x", () => TimeManager.Instance?.SetTimeScale(4f));
            CreateButton(canvasGo.transform, "Speed8x", new Vector2(0.32f, 0.85f), new Vector2(0.47f, 0.95f), "8x", () => TimeManager.Instance?.SetTimeScale(8f));

            // Test button
            CreateButton(canvasGo.transform, "TestButton", new Vector2(0.5f, 0.85f), new Vector2(0.7f, 0.95f), "Test Pollution", () =>
            {
                var tester = FindObjectOfType<ContaminationTester>();
                tester?.StartTest();
            });

            // Equipment shop buttons (will be populated later by a simple runner)
            var shopContainer = new GameObject("ShopContainer");
            shopContainer.transform.SetParent(canvasGo.transform, false);
            var shopRect = shopContainer.AddComponent<RectTransform>();
            shopRect.anchorMin = new Vector2(0, 0);
            shopRect.anchorMax = new Vector2(1, 0.2f);
            shopRect.offsetMin = Vector2.zero;
            shopRect.offsetMax = Vector2.zero;

            // Simple shop populator
            var populator = shopContainer.AddComponent<SimpleShopPopulator>();
            populator.container = shopContainer.transform;

            // Wire HUD
            var hud = canvasGo.AddComponent<DateAndMoneyHUD>();
            hud.dateText = canvasGo.transform.Find("DateText")?.GetComponent<Text>();
            hud.moneyText = canvasGo.transform.Find("MoneyText")?.GetComponent<Text>();
            hud.contaminationText = canvasGo.transform.Find("ContaminationText")?.GetComponent<Text>();
        }

        private Text CreateText(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, string text, int fontSize)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.text = text;
            t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.fontSize = fontSize;
            t.color = Color.white;
            t.alignment = TextAnchor.MiddleCenter;

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = pos;
            rect.sizeDelta = new Vector2(200, 40);
            return t;
        }

        private void CreateButton(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, string label, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.2f, 0.4f, 0.8f);
            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(action);

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var textGo = new GameObject("Text");
            textGo.transform.SetParent(go.transform, false);
            var t = textGo.AddComponent<Text>();
            t.text = label;
            t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.fontSize = 16;
            t.color = Color.white;
            t.alignment = TextAnchor.MiddleCenter;
            var tRect = textGo.GetComponent<RectTransform>();
            tRect.anchorMin = Vector2.zero;
            tRect.anchorMax = Vector2.one;
            tRect.offsetMin = Vector2.zero;
            tRect.offsetMax = Vector2.zero;
        }
    }

    /// <summary>
    /// Populates bottom bar with buy buttons for current pollution type.
    /// </summary>
    public class SimpleShopPopulator : MonoBehaviour
    {
        public Transform container;
        private float lastRefresh;

        private void Update()
        {
            if (Time.time - lastRefresh < 2f) return;
            lastRefresh = Time.time;
            Refresh();
        }

        private void Refresh()
        {
            if (container == null || EquipmentCatalog.Instance == null || GameManager.Instance == null) return;

            // Clear
            foreach (Transform child in container)
                if (child.name.StartsWith("EquipBtn"))
                    Destroy(child.gameObject);

            var type = GameManager.Instance.currentPollutionType;
            bool advanced = EconomyManager.Instance != null && UnlockManager.Instance != null &&
                            EconomyManager.Instance.currentMoney >= UnlockManager.Instance.advancedTechThreshold;

            var items = EquipmentCatalog.Instance.GetAvailableFor(type, advanced);
            float x = 0.05f;
            foreach (var data in items)
            {
                var btnGo = new GameObject("EquipBtn_" + data.displayName);
                btnGo.transform.SetParent(container, false);
                var img = btnGo.AddComponent<Image>();
                img.color = data.isAdvanced ? new Color(0.6f, 0.3f, 0.8f) : new Color(0.3f, 0.6f, 0.3f);
                var btn = btnGo.AddComponent<Button>();

                var rect = btnGo.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(x, 0.1f);
                rect.anchorMax = new Vector2(x + 0.18f, 0.9f);
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;

                var textGo = new GameObject("Label");
                textGo.transform.SetParent(btnGo.transform, false);
                var t = textGo.AddComponent<Text>();
                t.text = data.displayName + "\n$" + data.cost;
                t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
                t.fontSize = 12;
                t.color = Color.white;
                t.alignment = TextAnchor.MiddleCenter;
                var tRect = textGo.GetComponent<RectTransform>();
                tRect.anchorMin = Vector2.zero;
                tRect.anchorMax = Vector2.one;
                tRect.offsetMin = Vector2.zero;
                tRect.offsetMax = Vector2.zero;

                var captured = data;
                btn.onClick.AddListener(() =>
                {
                    // Create a temporary prefab-like object for placement
                    var temp = new GameObject(captured.displayName);
                    var equip = temp.AddComponent<BasicWaterFilter>(); // fallback visual
                    equip.equipmentName = captured.displayName;
                    equip.cost = captured.cost;
                    equip.supportedPollutionType = captured.pollutionType;
                    equip.treatmentPerGameMonth = captured.treatmentRate;
                    equip.isAdvanced = captured.isAdvanced;

                    var placement = FindObjectOfType<PlacementSystem>();
                    if (placement)
                        placement.StartPlacement(equip);
                    else
                        Destroy(temp);
                });

                x += 0.2f;
                if (x > 0.9f) break;
            }
        }
    }
}
