using UnityEngine;
using UnityEngine.UI;
namespace GestureFistGame {
 [DefaultExecutionOrder(300)]
 public sealed class FishPageCards:MonoBehaviour {
  Text resultTitle, advanceText, homeText;
  int resultSelection;
  bool resultWasVisible;
  FishGameUI ui;RectTransform tutorial,results;Text[] values=new Text[6];Text[] responses=new Text[2],perfects=new Text[2];bool gesture,teaching;
  RectTransform Card(string name,Transform parent,Vector2 min,Vector2 max,Color color){var go=new GameObject(name,typeof(RectTransform),typeof(Image));go.transform.SetParent(parent,false);var r=go.GetComponent<RectTransform>();r.anchorMin=min;r.anchorMax=max;r.offsetMin=r.offsetMax=Vector2.zero;FishUiTheme.Card(go.GetComponent<Image>(),color);return r;}
  Text Label(Transform parent,string text,Vector2 min,Vector2 max,int size){var go=new GameObject("Label",typeof(RectTransform),typeof(Text));go.transform.SetParent(parent,false);var r=go.GetComponent<RectTransform>();r.anchorMin=min;r.anchorMax=max;r.offsetMin=r.offsetMax=Vector2.zero;var t=go.GetComponent<Text>();t.font=ui.scoreText.font;t.text=text;t.fontSize=size;t.alignment=TextAnchor.MiddleCenter;t.color=new Color(.14f,.22f,.28f);t.raycastTarget=false;return t;}
  void Button(Transform parent, string text, Vector2 min, Vector2 max, UnityEngine.Events.UnityAction action)
  {
   var rect = Card(text, parent, min, max, new Color(.16f,.55f,.61f));
   var button = rect.gameObject.AddComponent<Button>();
   button.targetGraphic = rect.GetComponent<Image>();
   if (parent == results) button.transition = Selectable.Transition.None;
   button.onClick.AddListener(action);
   var label = Label(rect, text, Vector2.zero, Vector2.one, 34);
   label.color = Color.white;
   label.resizeTextForBestFit = true;
   label.resizeTextMinSize = 18;
   label.resizeTextMaxSize = 34;
  }
  void Awake(){ui=GetComponent<FishGameUI>();var safe=transform.Find("SafeArea");
   tutorial=Card("ActionTutorial",safe,new Vector2(.08f,.16f),new Vector2(.92f,.86f),new Color(.95f,.97f,.99f));
   Label(tutorial,"动作教学 · 三步",new Vector2(.05f,.85f),new Vector2(.95f,.98f),44);
   string[] steps={"第 1 步  观察鱼群\n等鱼游进渔网范围","第 2 步  双人举网\n每人双手腕过头顶，单手无效\n两人完成动作的时间差决定结果","第 3 步  合作判定\n完美：时间差 ≤0.5 秒，网内全收\n普通：时间差 >0.5 且 ≤1.5 秒\n保留靠近网中心的一半，连击归零\n失败：超过1.5秒或只有一人举网\n鱼全部逃走，连击归零"};
   var recognition=new GameObject("RecognitionCharacter",typeof(RectTransform),typeof(RawImage));recognition.transform.SetParent(tutorial,false);
   var rr=recognition.GetComponent<RectTransform>();rr.anchorMin=new Vector2(.015f,.16f);rr.anchorMax=new Vector2(.2f,.82f);rr.offsetMin=rr.offsetMax=Vector2.zero;
   recognition.GetComponent<RawImage>().texture=Resources.Load<Texture2D>("Opening/Recognition");recognition.GetComponent<RawImage>().raycastTarget=false;
   recognition.GetComponent<RawImage>().uvRect=new Rect(0,0,1,1);
   var raised=new GameObject("RaiseHandsCharacter",typeof(RectTransform),typeof(RawImage));raised.transform.SetParent(tutorial,false);
   var ar=raised.GetComponent<RectTransform>();ar.anchorMin=new Vector2(.8f,.16f);ar.anchorMax=new Vector2(.985f,.82f);ar.offsetMin=ar.offsetMax=Vector2.zero;
   raised.GetComponent<RawImage>().texture=Resources.Load<Texture2D>("Opening/RaiseHands");raised.GetComponent<RawImage>().raycastTarget=false;
   raised.GetComponent<RawImage>().uvRect=new Rect(0,0,1,1);
   float[] bottoms={.69f,.49f,.14f},tops={.83f,.67f,.47f};
   for(int i=0;i<3;i++){
    var r=Card("Step"+(i+1),tutorial,new Vector2(.21f,bottoms[i]),new Vector2(.79f,tops[i]),Color.white);
    var text=Label(r,steps[i],new Vector2(.02f,.03f),new Vector2(.98f,.97f),i==2?28:30);
    text.resizeTextForBestFit=true;text.resizeTextMinSize=22;text.resizeTextMaxSize=i==2?28:30;
   }
   Button(tutorial,"返回首页",new Vector2(.38f,.025f),new Vector2(.62f,.135f),()=>{ConfirmTutorial();});
   results=Card("TeamResultCards",safe,new Vector2(.06f,.08f),new Vector2(.94f,.92f),new Color(.95f,.97f,.99f));
   resultTitle=Label(results,"团队成绩",new Vector2(.05f,.85f),new Vector2(.95f,.98f),44);
   string[] names={"捕获鱼数","总分","同步率","最长连击","星级","历史最佳"};
   for(int i=0;i<6;i++){int col=i%3,row=i/3;float x=.04f+col*.31f,y=.61f-row*.23f;var r=Card(names[i],results,new Vector2(x,y),new Vector2(x+.29f,y+.21f),Color.white);Label(r,names[i],new Vector2(.02f,.6f),new Vector2(.98f,.94f),34);values[i]=Label(r,"—",new Vector2(.02f,.05f),new Vector2(.98f,.6f),48);}
   for(int i=0;i<2;i++) {
    float x=i==0?.04f:.515f;
    var player=Card("PlayerReport"+(i+1),results,new Vector2(x,.18f),new Vector2(x+.445f,.36f),Color.white);
    Label(player,"P"+(i+1),new Vector2(.02f,.7f),new Vector2(.98f,.98f),34);
    Label(player,"平均响应",new Vector2(.02f,.4f),new Vector2(.49f,.7f),30);
    Label(player,"完美次数",new Vector2(.51f,.4f),new Vector2(.98f,.7f),30);
    responses[i]=Label(player,"—",new Vector2(.02f,.03f),new Vector2(.49f,.4f),38);
    perfects[i]=Label(player,"0",new Vector2(.51f,.03f),new Vector2(.98f,.4f),38);
   }
   Button(results,"再来一局",new Vector2(.21f,.025f),new Vector2(.47f,.15f),()=>{if(ui.game.CanAdvance)ui.game.AdvanceStage();else if(ui.game.Stage==3 && ui.game.IsFinished)ui.game.ReplayCampaign();else ui.game.ResetRound();});
   advanceText=results.Find("再来一局/Label").GetComponent<Text>();
   Button(results,"返回首页",new Vector2(.53f,.025f),new Vector2(.79f,.15f),()=>GetComponent<FishStartScreen>().ReturnHome());
   homeText=results.Find("返回首页/Label").GetComponent<Text>();
   tutorial.gameObject.SetActive(false);results.gameObject.SetActive(false);
  }
  void FitCharacter(string name,float left,float right){
   var rect=tutorial.Find(name) as RectTransform;if(rect==null)return;
   var image=rect.GetComponent<RawImage>();if(image.texture==null)return;
   rect.anchorMin=rect.anchorMax=new Vector2((left+right)*.5f,.48f);rect.pivot=Vector2.one*.5f;rect.anchoredPosition=Vector2.zero;
   float width=tutorial.rect.width*(right-left),height=tutorial.rect.height*.62f;
   float ratio=(float)image.texture.width/image.texture.height;
   rect.sizeDelta=width/height>ratio?new Vector2(height*ratio,height):new Vector2(width,width/ratio);
  }
  public bool Teaching => teaching;
  public void ConfirmTutorial(){teaching=false;tutorial.gameObject.SetActive(false);}
  public void ShowTutorial(bool camera){gesture=camera;teaching=true;tutorial.gameObject.SetActive(true);tutorial.SetAsLastSibling();}
  public void ResultAction(int direction)
  {
   if (!ui.game.IsFinished || !results.gameObject.activeSelf) return;
   if (direction == 0)
   {
    var label = resultSelection == 0 ? advanceText : homeText;
    label.GetComponentInParent<Button>().onClick.Invoke();
   }
   else
   {
    resultSelection = direction > 0 ? 1 : 0;
    RefreshResultSelection();
   }
  }

  void RefreshResultSelection()
  {
   string advance = ui.game.CanAdvance ? "下一关" : ui.game.Stage == 3 ? "重新挑战" : "重试本关";
   SetResultLabel(advanceText, advance, resultSelection == 0);
   SetResultLabel(homeText, "返回首页", resultSelection == 1);
  }

  static void SetResultLabel(Text label, string caption, bool selected)
  {
   var image = label.transform.parent.GetComponent<Image>();
   image.color = selected ? new Color(1f, .91f, .68f) : new Color(.83f, .93f, .95f);
   var outline = image.GetComponent<Outline>();
   if (outline == null)
   {
    outline = image.gameObject.AddComponent<Outline>();
    outline.effectColor = new Color(.70f, .43f, .16f);
    outline.effectDistance = new Vector2(4f, -4f);
   }
   outline.enabled = selected;
   label.color = selected ? new Color(.36f,.24f,.12f) : new Color(.16f,.36f,.41f);
   label.fontStyle = selected ? FontStyle.Bold : FontStyle.Normal;
   label.text = selected ? "▶  " + caption : caption;
  }

  void LateUpdate(){FitCharacter("RecognitionCharacter",.02f,.2f);FitCharacter("RaiseHandsCharacter",.8f,.98f);tutorial.gameObject.SetActive(teaching);if(teaching)tutorial.SetAsLastSibling();var g=ui.game;results.gameObject.SetActive(g.IsFinished);if(!g.IsFinished){resultWasVisible=false;return;}if(!resultWasVisible){resultSelection=0;resultWasVisible=true;}if(ui.finishPanel!=null)ui.finishPanel.SetActive(false);results.SetAsLastSibling();resultTitle.text=g.StageName+" · "+(g.CanAdvance?"完成":"成绩");RefreshResultSelection();values[0].text=g.Catches+" 条";values[1].text=g.Score.ToString();values[2].text=g.SyncRate.ToString("P0");values[3].text=g.LongestCombo.ToString();values[4].text=new string('★',g.Stars)+new string('☆',3-g.Stars);values[5].text=g.BestScore+" 分";for(int i=0;i<2;i++){responses[i].text=g.PlayerResponse(i);perfects[i].text=g.PerfectWaves.ToString();}}
 }
}
