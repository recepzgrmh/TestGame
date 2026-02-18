#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class SetupUI : MonoBehaviour
{
    [MenuItem("DebtRunner/Tek Tikla UI Kur 🛠️")]
    public static void FixEverything()
    {
        // 1. TEMEL UI ELEMANLARI
        GameObject canvasObj = CreateCanvasIfNeeded();
        CreateEventSystemIfNeeded();

        // 2. YAZILAR
        GameObject debtObj = SetupText(canvasObj, "DebtText",  "BORÇ: $10M", Color.red,   -50);
        GameObject paidObj = SetupText(canvasObj, "PaidText",  "ÖDENEN: $0", Color.white, -110);
        GameObject moneyObj = SetupText(canvasObj, "MoneyText", "PARA: $0",   Color.green, -170);

        // 3. SLIDER (XP Barı)
        GameObject sliderObj = SetupSlider(canvasObj);

        // 4. SLOT PANEL (Ve Gambling Butonları)
        GameObject panelObj = SetupSlotPanel(canvasObj);
        
        // 5. REVIVE PANEL
        GameObject reviveObj = SetupRevivePanel(canvasObj);

        // 6. BAĞLANTILAR
        AutoConnectReferences(sliderObj, panelObj, moneyObj, debtObj, paidObj, reviveObj);

        Debug.Log("✅ UI Kurulumu Tamamlandı! GameManager ve SlotMachineUI bağlandı.");
    }

    static GameObject SetupSlider(GameObject canvas)
    {
        GameObject oldSlider = GameObject.Find("TokenSlider");
        if (oldSlider != null) DestroyImmediate(oldSlider);

        GameObject sliderObj = new GameObject("TokenSlider");
        sliderObj.transform.SetParent(canvas.transform, false);
        Slider s = sliderObj.AddComponent<Slider>();

        RectTransform r = sliderObj.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0.5f, 1); 
        r.anchorMax = new Vector2(0.5f, 1); 
        r.pivot = new Vector2(0.5f, 1);
        r.sizeDelta = new Vector2(800, 40);
        r.anchoredPosition = new Vector2(0, -50);

        // Arkaplan
        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(sliderObj.transform, false);
        Image bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0.1f, 0.1f, 0.1f);
        RectTransform bgRect = bg.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero; bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;

        // Fill Area
        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderObj.transform, false);
        RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = Vector2.zero; fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.sizeDelta = new Vector2(-10, -10);
        fillAreaRect.anchoredPosition = Vector2.zero;

        // Fill
        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        Image fillImg = fill.AddComponent<Image>();
        fillImg.color = Color.yellow;

        RectTransform fillRect = fill.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero; fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;

        s.targetGraphic = bgImg;
        s.fillRect = fillRect;
        s.direction = Slider.Direction.LeftToRight;
        s.minValue = 0; s.maxValue = 100; s.value = 0;

        return sliderObj;
    }

    static void AutoConnectReferences(GameObject sliderObj, GameObject panelObj, GameObject moneyObj, GameObject debtObj, GameObject paidObj, GameObject reviveObj)
    {
        // 1. GAME MANAGER BAĞLANTILARI
        GameManager gm = FindFirstObjectByType<GameManager>();
        if (gm != null)
        {
            gm.moneyText = moneyObj.GetComponent<TextMeshProUGUI>();
            gm.debtText = debtObj.GetComponent<TextMeshProUGUI>();
            gm.paidText = paidObj.GetComponent<TextMeshProUGUI>();
            gm.revivePanel = reviveObj;
            if(reviveObj != null)
                gm.reviveCostText = reviveObj.transform.Find("CostText").GetComponent<TextMeshProUGUI>();
            
            EditorUtility.SetDirty(gm);
            Debug.Log("GameManager UI Bağlandı.");
        }

        // 2. SLOT MACHINE UI BAĞLANTILARI
        SlotMachineUI smUI = FindFirstObjectByType<SlotMachineUI>();
        if (smUI != null)
        {
            smUI.slotPanel = panelObj;
            
            // Slot Textlerini Bul
            smUI.slotTexts = new TextMeshProUGUI[3];
            smUI.slotTexts[0] = panelObj.transform.Find("Button1").GetComponentInChildren<TextMeshProUGUI>();
            smUI.slotTexts[1] = panelObj.transform.Find("Button2").GetComponentInChildren<TextMeshProUGUI>();
            smUI.slotTexts[2] = panelObj.transform.Find("Button3").GetComponentInChildren<TextMeshProUGUI>();

            // Gambling Textlerini Bul
            Transform rerollBtn = panelObj.transform.Find("RerollButton");
            if (rerollBtn) smUI.rerollButtonText = rerollBtn.GetComponentInChildren<TextMeshProUGUI>();

            Transform devilBtn = panelObj.transform.Find("DevilButton");
            if (devilBtn) smUI.devilsDealButtonText = devilBtn.GetComponentInChildren<TextMeshProUGUI>();

            EditorUtility.SetDirty(smUI);
            Debug.Log("SlotMachineUI Bağlandı.");
        }

        // 3. LEVEL MANAGER (Eski Sistem - Yedek)
        LevelManager lm = FindFirstObjectByType<LevelManager>();
        if (lm != null)
        {
            lm.tokenSlider = sliderObj.GetComponent<Slider>();
            lm.slotPanel = panelObj;
            lm.option1Text = panelObj.transform.Find("Button1").GetComponentInChildren<TextMeshProUGUI>();
            lm.option2Text = panelObj.transform.Find("Button2").GetComponentInChildren<TextMeshProUGUI>();
            lm.option3Text = panelObj.transform.Find("Button3").GetComponentInChildren<TextMeshProUGUI>();
            EditorUtility.SetDirty(lm);
        }
    }

    // --- YARDIMCI METODLAR ---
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
        if (FindFirstObjectByType<EventSystem>() == null) {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }
    }

    static GameObject SetupSlotPanel(GameObject canvas) {
        GameObject panel = GameObject.Find("SlotPanel");
        if (panel == null) { panel = new GameObject("SlotPanel"); panel.AddComponent<Image>().color = new Color(0, 0, 0, 0.95f); }
        panel.transform.SetParent(canvas.transform, false);
        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.sizeDelta = Vector2.zero;
        
        SetupButton(panel, "Button1", -400, "SEÇENEK 1");
        SetupButton(panel, "Button2", 0,    "SEÇENEK 2");
        SetupButton(panel, "Button3", 400,  "SEÇENEK 3");
        
        // Gambling Butonları
        SetupButton(panel, "RerollButton", -400, "REROLL [R]", -300, 200, 80);
        SetupButton(panel, "DevilButton",  400, "DEVIL'S DEAL [F]", -300, 300, 80);
        
        return panel;
    }

    static GameObject SetupRevivePanel(GameObject canvas) {
        GameObject panel = GameObject.Find("RevivePanel");
        if (panel == null) { panel = new GameObject("RevivePanel"); panel.AddComponent<Image>().color = new Color(0.5f, 0, 0, 0.9f); }
        panel.transform.SetParent(canvas.transform, false);
        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.sizeDelta = Vector2.zero;
        
        // Text
        GameObject txtObj = new GameObject("CostText");
        txtObj.transform.SetParent(panel.transform, false);
        TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
        tmp.text = "REVIVE COST: $1,000,000";
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontSize = 60;
        
        panel.SetActive(false); // Başta gizli
        return panel;
    }

    static GameObject SetupButton(GameObject panel, string name, float posX, string label, float posY = 0, float w = 300, float h = 400) {
        GameObject btn = GameObject.Find(name);
        if (btn == null) { 
            btn = new GameObject(name); 
            btn.AddComponent<Image>().color = Color.white;
            btn.AddComponent<Button>(); 
        }
        btn.transform.SetParent(panel.transform, false);
        btn.GetComponent<RectTransform>().anchoredPosition = new Vector2(posX, posY);
        btn.GetComponent<RectTransform>().sizeDelta = new Vector2(w, h);
        
        TextMeshProUGUI tmp = btn.GetComponentInChildren<TextMeshProUGUI>();
        if (tmp == null) { 
            GameObject t = new GameObject("Text"); 
            t.transform.SetParent(btn.transform, false); 
            tmp = t.AddComponent<TextMeshProUGUI>(); 
        }
        tmp.text = label; tmp.fontSize = 32; tmp.color = Color.black; 
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.transform.GetComponent<RectTransform>().anchorMin = Vector2.zero;
        tmp.transform.GetComponent<RectTransform>().anchorMax = Vector2.one;
        tmp.transform.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
        
        return btn;
    }

    static GameObject SetupText(GameObject canvas, string name, string txt, Color col, float y) {
        GameObject obj = GameObject.Find(name);
        if (obj == null) { obj = new GameObject(name); obj.transform.SetParent(canvas.transform, false); obj.AddComponent<TextMeshProUGUI>(); }
        TextMeshProUGUI t = obj.GetComponent<TextMeshProUGUI>();
        t.text = txt; t.color = col; t.fontSize = 40; t.alignment = TextAlignmentOptions.Right; t.fontStyle = FontStyles.Bold;
        RectTransform r = obj.GetComponent<RectTransform>();
        r.anchorMin = Vector2.one; r.anchorMax = Vector2.one; r.pivot = Vector2.one;
        r.sizeDelta = new Vector2(600, 50); r.anchoredPosition = new Vector2(-50, y);
        return obj;
    }
}
#endif