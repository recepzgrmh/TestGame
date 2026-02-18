#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class SetupUI : MonoBehaviour
{
    [MenuItem("KumarTanrisi/TUM UI DUZELT (Gorsel Fix)")]
    public static void FixEverything()
    {
        // 1. TEMEL UI ELEMANLARI
        GameObject canvasObj = CreateCanvasIfNeeded();
        CreateEventSystemIfNeeded();

        // 2. YAZILAR (Daha içeri alındı - Kesilme sorunu çözüldü)
        SetupText(canvasObj, "DebtText",  "BORÇ: $10M", Color.red,   -50); // -50 yaptık
        SetupText(canvasObj, "PaidText",  "ÖDENEN: $0", Color.white, -110);
        SetupText(canvasObj, "MoneyText", "PARA: $0",   Color.green, -170);

        // 3. SLIDER (XP Barı - Görseli düzeltildi)
        GameObject sliderObj = SetupSlider(canvasObj);

        // 4. SLOT PANEL
        GameObject panelObj = SetupSlotPanel(canvasObj);

        // 5. BAĞLANTILAR
        AutoConnectReferences(sliderObj, panelObj);

        Debug.Log("✅ UI Görselleri Düzeltildi! Slider artık bar gibi görünüyor!");
    }

    static GameObject SetupSlider(GameObject canvas)
    {
        // Varsa sil, sıfırdan temiz kuralım ki görseli bozulmasın
        GameObject oldSlider = GameObject.Find("TokenSlider");
        if (oldSlider != null) DestroyImmediate(oldSlider);

        // 1. Ana Slider Objesi
        GameObject sliderObj = new GameObject("TokenSlider");
        sliderObj.transform.SetParent(canvas.transform, false);
        Slider s = sliderObj.AddComponent<Slider>();

        // Konum (Üst Orta)
        RectTransform r = sliderObj.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0.5f, 1); 
        r.anchorMax = new Vector2(0.5f, 1); 
        r.pivot = new Vector2(0.5f, 1);
        r.sizeDelta = new Vector2(800, 40); // Biraz kalınlaştırdık
        r.anchoredPosition = new Vector2(0, -50);

        // 2. Arkaplan (Koyu Gri)
        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(sliderObj.transform, false);
        Image bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0.1f, 0.1f, 0.1f); // Koyu Gri
        // Arkaplanı tam yay
        RectTransform bgRect = bg.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero; bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;

        // 3. Fill Area (Dolum Alanı)
        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderObj.transform, false);
        RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = Vector2.zero; fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.sizeDelta = new Vector2(-10, -10); // Biraz içten başlasın (Çerçeve etkisi)
        fillAreaRect.anchoredPosition = Vector2.zero;

        // 4. Fill (Sarı Dolgu)
        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        Image fillImg = fill.AddComponent<Image>();
        fillImg.color = Color.yellow; // XP Sarısı

        RectTransform fillRect = fill.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero; fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;

        // 5. Slider Ayarları
        s.targetGraphic = bgImg;
        s.fillRect = fillRect;
        s.direction = Slider.Direction.LeftToRight;
        s.minValue = 0;
        s.maxValue = 100;
        s.value = 0; // Başta boş

        return sliderObj;
    }

    static void AutoConnectReferences(GameObject sliderObj, GameObject panelObj)
    {
        GameObject gm = GameObject.Find("GameManager");
        if (gm == null) return;

        // LevelManager'ı bul (Script adı farklı olabilir diye garanti yöntem)
        LevelManager lm = gm.GetComponent<LevelManager>();
        if (lm == null) lm = gm.GetComponentInChildren<LevelManager>();
        
        if (lm != null)
        {
            lm.tokenSlider = sliderObj.GetComponent<Slider>();
            lm.slotPanel = panelObj;
            Transform pTrans = panelObj.transform;
            lm.option1Text = pTrans.Find("Button1").GetComponentInChildren<TextMeshProUGUI>();
            lm.option2Text = pTrans.Find("Button2").GetComponentInChildren<TextMeshProUGUI>();
            lm.option3Text = pTrans.Find("Button3").GetComponentInChildren<TextMeshProUGUI>();
            EditorUtility.SetDirty(lm);
        }
    }

    // --- STANDART FONKSİYONLAR ---
    static GameObject CreateCanvasIfNeeded() {
        GameObject c = GameObject.Find("Canvas");
        if (c == null) {
            c = new GameObject("Canvas");
            c.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            c.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            c.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
            c.GetComponent<CanvasScaler>().matchWidthOrHeight = 0.5f;
            c.AddComponent<GraphicRaycaster>();
        }
        return c;
    }
    static void CreateEventSystemIfNeeded() {
        if (GameObject.Find("EventSystem") == null) {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }
    }
    static GameObject SetupSlotPanel(GameObject canvas) {
        GameObject panel = GameObject.Find("SlotPanel");
        if (panel == null) { panel = new GameObject("SlotPanel"); panel.AddComponent<Image>().color = new Color(0, 0, 0, 0.95f); }
        panel.transform.SetParent(canvas.transform, false);
        panel.GetComponent<RectTransform>().anchorMin = Vector2.zero; 
        panel.GetComponent<RectTransform>().anchorMax = Vector2.one; 
        panel.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
        SetupButton(panel, "Button1", -350, "HASAR");
        SetupButton(panel, "Button2", 0,    "HIZ");
        SetupButton(panel, "Button3", 350,  "CAN");
        return panel;
    }
    static void SetupButton(GameObject panel, string name, float posX, string label) {
        GameObject btn = GameObject.Find(name);
        if (btn == null) { btn = new GameObject(name); btn.AddComponent<Image>(); btn.AddComponent<Button>(); }
        btn.transform.SetParent(panel.transform, false);
        btn.GetComponent<RectTransform>().anchoredPosition = new Vector2(posX, 0);
        btn.GetComponent<RectTransform>().sizeDelta = new Vector2(300, 400);
        TextMeshProUGUI tmp = btn.GetComponentInChildren<TextMeshProUGUI>();
        if (tmp == null) { GameObject t = new GameObject("Text"); t.transform.SetParent(btn.transform, false); tmp = t.AddComponent<TextMeshProUGUI>(); }
        tmp.text = label; tmp.fontSize = 40; tmp.color = Color.black; tmp.alignment = TextAlignmentOptions.Center;
        tmp.GetComponent<RectTransform>().anchorMin = Vector2.zero; tmp.GetComponent<RectTransform>().anchorMax = Vector2.one; tmp.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
    }
    static void SetupText(GameObject canvas, string name, string txt, Color col, float y) {
        GameObject obj = GameObject.Find(name);
        if (obj == null) { obj = new GameObject(name); obj.transform.SetParent(canvas.transform, false); obj.AddComponent<TextMeshProUGUI>(); }
        TextMeshProUGUI t = obj.GetComponent<TextMeshProUGUI>();
        t.text = txt; t.color = col; t.fontSize = 40; t.alignment = TextAlignmentOptions.Right; t.fontStyle = FontStyles.Bold;
        // PosX'i -50 yaptık ki ekranın içinde kalsın
        RectTransform r = obj.GetComponent<RectTransform>();
        r.anchorMin = Vector2.one; r.anchorMax = Vector2.one; r.pivot = Vector2.one;
        r.sizeDelta = new Vector2(600, 50); r.anchoredPosition = new Vector2(-50, y);
    }
}
#endif