using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GardenHud : MonoBehaviour
{
    public Texture2D icons;
    readonly string[] names = { "Яблоня", "Томаты", "Картофель" };
    readonly string[] hints = {
        "Посади яблоню в дальнем ряду. Она сама приносит по 10 монет.",
        "Нажми на куст для сбора. Зелёный плод стоит 1, красный 5. Упавший пропадает!",
        "Выбери ближнюю грядку. Через 5 секунд нажми на неё ещё раз, чтобы получить 4 монеты."
    };
    readonly Text[] tags = new Text[11];
    readonly Image[] cards = new Image[3];
    readonly Color ink = new Color(.075f,.17f,.15f,.96f);
    readonly Color gold = new Color(1,.79f,.31f);
    Font font;
    Text wallet, goal, hint;
    float messageUntil;

    static void Place(RectTransform rect, Vector2 anchor, float x, float y, float w, float h)
    {
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = Vector2.one * .5f;
        rect.sizeDelta = new Vector2(w,h);
        rect.anchoredPosition = new Vector2(x,y);
    }

    T Add<T>(Transform parent, string title) where T : Graphic
    {
        var obj = new GameObject(title, typeof(RectTransform), typeof(CanvasRenderer));
        obj.transform.SetParent(parent,false);
        var graphic = obj.AddComponent<T>();
        graphic.raycastTarget = false;
        return graphic;
    }

    Text Label(string title, Vector2 anchor, float x, float y, float w, float h, int size)
    {
        var plate = Add<Image>(transform,title);
        plate.color = ink;
        Place(plate.rectTransform,anchor,x,y,w,h);
        var label = Add<Text>(plate.transform,"Text");
        Place(label.rectTransform,Vector2.one*.5f,0,0,w-8,h);
        label.font = font;
        label.fontSize = size;
        label.fontStyle = FontStyle.Bold;
        label.alignment = TextAnchor.MiddleCenter;
        return label;
    }

    public void Build(int[] prices)
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var top = new Vector2(.5f,1);
        var bottom = new Vector2(.5f,0);
        wallet = Label("Coins",top,-245,-39,230,54,26);
        wallet.color = gold;
        goal = Label("Orchard goal",top,119,-39,470,54,24);
        hint = Label("Hint",bottom,0,123,1080,38,19);
        for (int i=0; i<3; i++)
        {
            var button = transform.Find(new[]{"Apple Button","Tomato Button","Potato Button"}[i]);
            button.Find("Label").gameObject.SetActive(false);
            cards[i] = button.GetComponent<Image>();
            Place(cards[i].rectTransform,bottom,(1-i)*315,54,304,86);
            var icon = Add<RawImage>(button,"Crop");
            icon.texture = icons;
            icon.uvRect = new Rect((2-i)/3f,0,1f/3,1);
            Place(icon.rectTransform,Vector2.one*.5f,-106,0,78,78);
            var caption = Add<Text>(button,"Price");
            Place(caption.rectTransform,Vector2.one*.5f,38,0,218,78);
            caption.font = font;
            caption.fontStyle = FontStyle.Bold;
            caption.fontSize = 23;
            caption.alignment = TextAnchor.MiddleCenter;
            caption.color = ink;
            caption.text = names[i] + "\n" + prices[i] + (i == 2 ? " монеты" : " монет");
        }
        for (int i=0; i<tags.Length; i++)
            tags[i] = Label("Yield",Vector2.zero,0,0,144,34,18);
    }

    public void Plot(int index, Camera cam, GardenPlot plot)
    {
        var tag = tags[index];
        Vector3 screen = cam.WorldToScreenPoint(plot.transform.position - Vector3.forward * 1.22f);
        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform,screen,null,out var p);
        tag.transform.parent.localPosition = p;
        var crop = plot.crop;
        tag.color = Color.white;
        if (!crop) tag.text = plot.tree ? "Яблоня" : "Посадить";
        else if (!crop.Ready) tag.text = "Растёт…";
        else
        {
            tag.color = gold;
            tag.text = plot.tree ? "+10 за цикл" : crop.Value == 0 ? "Убрать" : "Сбор  +" + crop.Value;
        }
    }

    public void Status(int money, int trees, int selected)
    {
        wallet.text = "Монеты   " + money;
        goal.text = "Вырасти пять яблонь     " + trees + " / 5";
        for (int i=0; i<cards.Length; i++)
            cards[i].color = i == selected ? gold : new Color(1,.96f,.83f);
        if (Time.time >= messageUntil) hint.text = hints[selected];
    }

    public void Message(string text)
    {
        hint.text = text;
        messageUntil = Time.time + 1.3f;
    }

    public void Win()
    {
        var win = Label("Victory",Vector2.one*.5f,0,0,620,180,30);
        win.text = "Сад вырос! Все пять яблонь на месте.\n\nНажми, чтобы сыграть ещё раз";
        var panel = win.transform.parent.gameObject;
        panel.GetComponent<Image>().raycastTarget = true;
        panel.AddComponent<Button>().onClick.AddListener(() =>
            SceneManager.LoadScene(SceneManager.GetActiveScene().name));
    }
}
