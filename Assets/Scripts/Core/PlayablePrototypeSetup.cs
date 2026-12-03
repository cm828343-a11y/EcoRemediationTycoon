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
    /// Creates a more game-like prototype with ground, pollution visual, distinct equipment, and UI.
    /// </summary>
    public class PlayablePrototypeSetup : MonoBehaviour
    {
        private GameObject pollutionOverlay;

        private void Awake()
        {
            CreateGround();
            CreatePollutionOverlay();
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
            ground.transform.localScale = new Vector3(12, 1, 12);
            var rend = ground.GetComponent<Renderer>();
            rend.material.color = new Color(0.25f, 0.45f, 0.2f); // richer green
        }

        private void CreatePollutionOverlay()
        {
            pollutionOverlay = GameObject.CreatePrimitive(PrimitiveType.Plane);
            pollutionOverlay.name = "PollutionOverlay";
            pollutionOverlay.transform.localScale = new Vector3(12, 1, 12);
            pollutionOverlay.transform.position = new Vector3(0, 0.05f, 0);
            var rend = pollutionOverlay.GetComponent<Renderer>();
            rend.material.color = new Color(0.4f, 0.2f, 0.1f, 0.6f); // oily brown
            Destroy(pollutionOverlay.GetComponent<Collider>());

            var visual = pollutionOverlay.AddComponent<PollutionVisual>();
            visual.overlay = rend;
        }

        private void EnsureCamera()
        {
            if (Camera.main != null) return;

            var camGo = new GameObject("Main Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.tag = "MainCamera";
            camGo.transform.position = new Vector3(0, 18, -12);
            camGo.transform.LookAt(new Vector3(0, 0, 0));
            cam.backgroundColor = new Color(0.4f, 0.6f, 0.8f); // sky blue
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

            var tutorial = FindObjectOfType<TutorialManager>() ?? gameObject.AddComponent<TutorialManager>();
            if (!tutorial.HasCompletedTutorial())
                tutorial.StartTutorial();
        }

        private void CreateFullUI()
        {
            var canvasGo = new GameObject("PrototypeCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasGo.AddComponent<GraphicRaycaster>();

            // Semi-transparent top bar background
            var topBar = new GameObject("TopBar");
            topBar.transform.SetParent(canvasGo.transform, false);
            var topImg = topBar.AddComponent<Image>();
            topImg.color = new Color(0, 0, 0, 0.5f);
            var topRect = topBar.GetComponent<RectTransform>();
            topRect.anchorMin = new Vector2(0, 0.9f);
            topRect.anchorMax = new Vector2(1, 1);
            topRect.offsetMin = Vector2.zero;
            topRect.offsetMax = Vector2.zero;

            CreateText(canvasGo.transform, "DateText", new Vector2(0.02f, 0.92f), new Vector2(0.3f, 0.98f), Vector2.zero, "01/2026", 24);
            CreateText(canvasGo.transform, "MoneyText", new Vector2(0.35f, 0.92f), new Vector2(0.65f, 0.98f), Vector2.zero, "$500", 24);
            CreateText(canvasGo.transform, "ContaminationText", new Vector2(0.7f, 0.92f), new Vector2(0.98f, 0.98f), Vector2.zero, "100%", 24);

            CreateButton(canvasGo.transform, "Speed1x", new Vector2(0.02f, 0.82f), new Vector2(0.12f, 0.9f), "1x", () => TimeManager.Instance?.SetTimeScale(1f), new Color(0.2f, 0.5f, 0.8f));
            CreateButton(canvasGo.transform, "Speed4x", new Vector2(0.13f, 0.82f), new Vector2(0.23f, 0.9f), "4x", () => TimeManager.Instance?.SetTimeScale(4f), new Color(0.2f, 0.6f, 0.4f));
            CreateButton(canvasGo.transform, "Speed8x", new Vector2(0.24f, 0.82f), new Vector2(0.34f, 0.9f), "8x", () => TimeManager.Instance?.SetTimeScale(8f), new Color(0.6f, 0.4f, 0.2f));

            CreateButton(canvasGo.transform, "TestButton", new Vector2(0.4f, 0.82f), new Vector2(0.6f, 0.9f), "Test Pollution", () =>
            {
                FindObjectOfType<ContaminationTester>()?.StartTest();
            }, new Color(0.5f, 0.3f, 0.7f));

            var shopContainer = new GameObject("ShopContainer");
            shopContainer.transform.SetParent(canvasGo.transform, false);
            var shopRect = shopContainer.AddComponent<RectTransform>();
            shopRect.anchorMin = new Vector2(0, 0);
            shopRect.anchorMax = new Vector2(1, 0.18f);
            shopRect.offsetMin = Vector2.zero;
            shopRect.offsetMax = Vector2.zero;

            var shopBg = shopContainer.AddComponent<Image>();
            shopBg.color = new Color(0, 0, 0, 0.45f);

            var populator = shopContainer.AddComponent<SimpleShopPopulator>();
            populator.container = shopContainer.transform;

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
            t.fontStyle = FontStyle.Bold;

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = pos;
            rect.sizeDelta = Vector2.zero;
            return t;
        }

        private void CreateButton(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, string label, UnityEngine.Events.UnityAction action, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = color;
            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(action);

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = new Vector2(4, 4);
            rect.offsetMax = new Vector2(-4, -4);

            var textGo = new GameObject("Text");
            textGo.transform.SetParent(go.transform, false);
            var t = textGo.AddComponent<Text>();
            t.text = label;
            t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.fontSize = 18;
            t.color = Color.white;
            t.alignment = TextAnchor.MiddleCenter;
            t.fontStyle = FontStyle.Bold;
            var tRect = textGo.GetComponent<RectTransform>();
            tRect.anchorMin = Vector2.zero;
            tRect.anchorMax = Vector2.one;
            tRect.offsetMin = Vector2.zero;
            tRect.offsetMax = Vector2.zero;
        }
    }

    public class PollutionVisual : MonoBehaviour
    {
        public Renderer overlay;
        private PollutionManager pollution;

        private void Start()
        {
            pollution = FindObjectOfType<PollutionManager>();
        }

        private void Update()
        {
            if (overlay == null || pollution == null) return;
            float t = pollution.currentContamination / 100f;
            Color oily = new Color(0.35f, 0.18f, 0.08f, 0.65f);
            Color clean = new Color(0.2f, 0.5f, 0.3f, 0.15f);
            overlay.material.color = Color.Lerp(clean, oily, t);
        }
    }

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

            foreach (Transform child in container)
                if (child.name.StartsWith("EquipBtn"))
                    Destroy(child.gameObject);

            var type = GameManager.Instance.currentPollutionType;
            bool advanced = EconomyManager.Instance != null && UnlockManager.Instance != null &&
                            EconomyManager.Instance.currentMoney >= UnlockManager.Instance.advancedTechThreshold;

            var items = EquipmentCatalog.Instance.GetAvailableFor(type, advanced);
            float x = 0.02f;
            foreach (var data in items)
            {
                var btnGo = new GameObject("EquipBtn_" + data.displayName);
                btnGo.transform.SetParent(container, false);
                var img = btnGo.AddComponent<Image>();
                img.color = GetColorForType(data.pollutionType, data.isAdvanced);
                var btn = btnGo.AddComponent<Button>();

                var rect = btnGo.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(x, 0.15f);
                rect.anchorMax = new Vector2(x + 0.15f, 0.85f);
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;

                var textGo = new GameObject("Label");
                textGo.transform.SetParent(btnGo.transform, false);
                var t = textGo.AddComponent<Text>();
                t.text = data.displayName + "\n$" + data.cost;
                t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
                t.fontSize = 14;
                t.color = Color.white;
                t.alignment = TextAnchor.MiddleCenter;
                t.fontStyle = FontStyle.Bold;
                var tRect = textGo.GetComponent<RectTransform>();
                tRect.anchorMin = Vector2.zero;
                tRect.anchorMax = Vector2.one;
                tRect.offsetMin = Vector2.zero;
                tRect.offsetMax = Vector2.zero;

                var captured = data;
                btn.onClick.AddListener(() =>
                {
                    var temp = new GameObject(captured.displayName);
                    var equip = temp.AddComponent<BasicWaterFilter>();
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

                x += 0.16f;
                if (x > 0.85f) break;
            }
        }

        private Color GetColorForType(PollutionType type, bool advanced)
        {
            Color baseColor = type switch
            {
                PollutionType.Water => new Color(0.2f, 0.5f, 0.9f),
                PollutionType.Air => new Color(0.6f, 0.7f, 0.9f),
                PollutionType.OilSpill => new Color(0.2f, 0.2f, 0.2f),
                PollutionType.SolidWaste => new Color(0.5f, 0.4f, 0.2f),
                PollutionType.Groundwater => new Color(0.3f, 0.4f, 0.6f),
                PollutionType.Noise => new Color(0.8f, 0.6f, 0.2f),
                _ => Color.gray
            };
            return advanced ? Color.Lerp(baseColor, Color.magenta, 0.4f) : baseColor;
        }
    }
}
