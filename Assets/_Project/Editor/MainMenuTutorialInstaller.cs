using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using BlockBlast.UI;
using BlockBlast.UI.FTUE;

public static class MainMenuTutorialInstaller
{
    internal const string HandSpritePath = "Assets/_Project/Art/Arm handle/arm handle.png";

    internal static void ConfigureHand(RectTransform hand, Sprite sprite)
    {
        hand.sizeDelta = new Vector2(176, 176);
        // This point is the center of the touch rings in arm handle.png.
        hand.pivot = new Vector2(.247f, .707f);
        var image = hand.GetComponent<Image>();
        if (image == null)
        {
            image = hand.gameObject.AddComponent<Image>();
        }

        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;
    }

    static RectTransform Rect(string name, Transform parent, Vector2 size, Vector2 position)
    {
        var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent, false); r.sizeDelta = size; r.anchoredPosition = position;
        return r;
    }
    static Image Box(string name, Transform parent, Vector2 size, Vector2 position, Color color)
    {
        var r = Rect(name, parent, size, position);
        var image = r.gameObject.AddComponent<Image>(); image.color = color;
        image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        image.type = Image.Type.Sliced; image.raycastTarget = false;
        return image;
    }
    static TMP_Text Text(string name, Transform parent, Vector2 size, Vector2 position, string value, float fontSize, Color color)
    {
        var t = Rect(name,parent,size,position).gameObject.AddComponent<TextMeshProUGUI>();
        t.text=value;t.fontSize=fontSize;t.color=color;t.alignment=TextAlignmentOptions.Center;
        t.enableAutoSizing=true;t.fontSizeMin=fontSize*.8f;t.fontSizeMax=fontSize;t.raycastTarget=false;
        return t;
    }
    static Button Button(string name,Transform parent,Vector2 size,Vector2 position,string label,Color color)
    {
        var image=Box(name,parent,size,position,color);image.raycastTarget=true;
        var b=image.gameObject.AddComponent<Button>();b.targetGraphic=image;
        Text("Label",b.transform,size-Vector2.one*12,Vector2.zero,label,30,new Color(.18f,.11f,.04f));return b;
    }
    public static string Install()
    {
        if(EditorApplication.isPlaying||EditorUtility.scriptCompilationFailed)throw new System.Exception("Edit Mode and successful compile required");
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(scene.path!="Assets/Scenes/MainMenu.unity")throw new System.Exception("Open MainMenu");
        if(Object.FindFirstObjectByType<MainMenuTutorial>()!=null)return "Already installed";
        var handSprite = AssetDatabase.LoadAssetAtPath<Sprite>(HandSpritePath);
        if (handSprite == null) throw new System.InvalidOperationException("Missing tutorial hand sprite: " + HandSpritePath);
        var settings=Object.FindFirstObjectByType<BlockBlast.Menu.MenuSettings>();
        var root=Rect("FirstTimeExperience",settings.transform,Vector2.zero,Vector2.zero);
        root.anchorMin=Vector2.zero;root.anchorMax=Vector2.one;root.offsetMin=root.offsetMax=Vector2.zero;
        var controller=root.gameObject.AddComponent<MainMenuTutorial>();
        var overlay=Rect("TutorialOverlay",root,Vector2.zero,Vector2.zero);
        overlay.anchorMin=Vector2.zero;overlay.anchorMax=Vector2.one;overlay.offsetMin=overlay.offsetMax=Vector2.zero;
        var canvas=overlay.gameObject.AddComponent<Canvas>();canvas.overrideSorting=true;canvas.sortingOrder=200;
        overlay.gameObject.AddComponent<GraphicRaycaster>();controller.overlay=overlay.gameObject.AddComponent<CanvasGroup>();
        var dim=Box("Dimmer",overlay,Vector2.zero,Vector2.zero,new Color(.025f,.07f,.15f,.75f));
        dim.rectTransform.anchorMin=Vector2.zero;dim.rectTransform.anchorMax=Vector2.one;dim.rectTransform.offsetMin=dim.rectTransform.offsetMax=Vector2.zero;dim.raycastTarget=true;
        var paper=Box("WelcomeLetter",overlay,new Vector2(700,930),Vector2.zero,new Color(1,.76f,.2f));
        controller.letter=paper.gameObject.AddComponent<CanvasGroup>();
        Box("CreamPaper",paper.transform,new Vector2(674,904),Vector2.zero,new Color(1,.95f,.78f));
        Text("Title",paper.transform,new Vector2(610,130),new Vector2(0,330),"Welcome to\nSky Block Puzzle!",46,new Color(.22f,.12f,.04f));
        Text("Body",paper.transform,new Vector2(600,470),new Vector2(0,20),"Hello, Explorer!\n\nA magical puzzle adventure awaits you above the clouds.\n\nPlace colorful blocks, clear rows and columns, and reach for a new high score!\n\nYour sky adventure starts here!\n\n— Your Little Dragon",31,new Color(.24f,.17f,.1f));
        controller.continueButton=Button("Continue",paper.transform,new Vector2(540,80),new Vector2(0,-340),"Tap to continue",new Color(1,.84f,.38f));
        controller.skipButton=Button("SkipTutorial",overlay,new Vector2(270,58),new Vector2(0,-540),"Skip Tutorial",new Color(.94f,.91f,.8f));
        controller.prompt=Text("PlayPrompt",overlay,new Vector2(650,70),Vector2.zero,"Tap Play to begin!",40,Color.white);
        controller.hand=Rect("TutorialHand",overlay,Vector2.zero,Vector2.zero);
        var handCanvas=controller.hand.gameObject.AddComponent<Canvas>();handCanvas.overrideSorting=true;handCanvas.sortingOrder=202;
        ConfigureHand(controller.hand, handSprite);
        controller.playButton=settings.play;controller.loader=settings.play.GetComponent<PlaySceneLoader>();
        controller.menuPresentation=Object.FindFirstObjectByType<BlockBlast.Menu.MenuPresentation>();
        controller.menuControls=new Selectable[]{settings.play,settings.open,settings.GetComponentInChildren<AdPrivacyButton>(true).GetComponent<Button>()};
        controller.playCanvas=settings.play.GetComponent<Canvas>();
        if(controller.playCanvas==null)controller.playCanvas=settings.play.gameObject.AddComponent<Canvas>();
        if(settings.play.GetComponent<GraphicRaycaster>()==null)settings.play.gameObject.AddComponent<GraphicRaycaster>();
        overlay.gameObject.SetActive(false);
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        return "FTUE installed with Inspector references";
    }
}
