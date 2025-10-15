using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    #region 共有
    public static UIManager Instance { get; private set; }
    private GameManager gameManager;
    private AudioManager audioManager;

    [Header("パネル一覧")]
    [SerializeField] private GameObject titlePanel;
    [SerializeField] private GameObject gamePlayPanel;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject stageSelectPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject textPanel;

    private bool isPad = false;
    private Color selectOn = new Color(50 / 255, 50 / 255, 50 / 255, 255 / 255);
    private Color selectOff = new Color(0, 0, 0, 255 / 255);
    private bool gamePadStickLock_X = false;
    private bool gamePadStickLock_Y = false;
    #endregion

    #region titlePanel
    [Header("タイトルシーン設定")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;
    Rigidbody rb;

    private int selectTitleButtonNo = 1;
    #endregion

    #region gamePlayPanel

    [Header("ゲーム中パネル一覧")]
    [SerializeField] private GameObject gameStartPanel;
    [SerializeField] private GameObject playPanel;
    [SerializeField] private GameObject gameClearPanel;


    [Header("スタート")]
    [SerializeField] private TextMeshProUGUI startCountText;    //スタート時のカウントダウン用テキスト


    [Header("プレイ中")]
    [SerializeField] private TextMeshProUGUI susiCountText;     //寿司のカウントテキスト
    private string susiCount;                                   //寿司のカウントテキストに代入する文
    private int hubSusi;                                        //現在取得した寿司の数
    private int maxSusi;                                        //ステージクリアに必要な寿司の数

    [SerializeField] private TextMeshProUGUI timeScore;         //現在進行しているゲームの経過時間
    [SerializeField] private GameObject highScorePanel;         //現在のステージをクリア済みなら表示
    [SerializeField] private TextMeshProUGUI highScoreText;     //ステージのハイスコアを代入

    [SerializeField] private Slider hpSlider;                   //命ゲージ HP "そろそろ寿司を食べないと死ぬぜ"
    [SerializeField] private Image hpColor;                     //HPの残量部分
    private float playerHp;                                     //HP残量実数地
    private Color playerHp_G = new Color(0, 1, 0);              //HP残量50％より多いと緑色
    private Color playerHp_Y = new Color(1, 1, 0);              //HP残量10％より多いと黄色
    private Color playerHp_R = new Color(1, 0, 0);              //HP残量10％以下で赤色


    [Header("ゴール")]
    [SerializeField] private TextMeshProUGUI clearTime;         //今回ステージをクリアしたタイム
    [SerializeField] private TextMeshProUGUI gariCount;         //ガリを表示するテキスト
    [SerializeField] private GameObject susiSoulPanel;          //寿司ソウルを表示する黒帯のパネル
    [SerializeField] private TextMeshProUGUI susiSoulText;      //現在所持する寿司ソウルを表示
    [SerializeField] private GameObject highScore;              //ハイスコアを更新した場合表示
    #endregion

    #region shopPanel
    [Header("ShopPanel")]
    [SerializeField] private List<Image> itmes = new List<Image>();      //スキル一覧               ：１
    [SerializeField] private Image defaultItem;                          //お助けアイテム           ：２
    [SerializeField] private Image exitPanel;                            //アイテム選択終了パネル   ：３
    private int itemCount;                              //スキル全体数
    private int selectItemNo;                           //選択しているスキルの番号
    private int selectHierarchyNo;                      //上記番号で選択覧変更

    #endregion

    #region stageSelectPanel
    [Header("StageSelectPanel")]
    [SerializeField] private GameObject stageNamePanel;
    [SerializeField] private TextMeshProUGUI stageNameText;
    [SerializeField] private TextMeshProUGUI stageNoText;
    [SerializeField] private TextMeshProUGUI stageClearText;

    #endregion

    #region pausePanel
    [Header("PausePanel")]
    [SerializeField] private Button pauseQuitButton;
    [SerializeField] private Button stageSelectBackButton;
    [SerializeField] private Button titleBackButton;
    #endregion

    #region textPanel
    [Header("TextPanel")]
    [SerializeField] private TextMeshProUGUI voiceText;
    private string voiceString;
    #endregion

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    public void UIManagerSetUp()
    {
        gameManager = GameManager.Instance;
        audioManager = AudioManager.Instance;
    }

    public void Select()
    {
        switch (gameManager.gameState)
        {
            case GameState.Title:
                    if (selectTitleButtonNo == 0) { StartOnClick(); }
                    else { QuitOnClick(); }
                break;

            case GameState.ItemSelect:
                break;

            case GameState.Pause:
                break;
        }
    }

    public void UIUpdate()
    {

    }

    #region titlePanel用関数
    public async void StartOnClick()
    {
        rb = GameObject.FindGameObjectWithTag("TitleSushi").GetComponent<Rigidbody>();
        rb.useGravity = true;
        audioManager.PlaySE(SE.SusiSoul);

        await Task.Delay(800);

        audioManager.PlaySE(SE.CountDown2);

        await Task.Delay(800);
        
        gameManager.SelectStageActive();
    }

    public void QuitOnClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void TitleUIUpdate()
    {
        if (isPad)
        {
            if ((gameManager.uiMove.y >= 0.3f || gameManager.uiMove.y <= -0.3f) & !gamePadStickLock_Y)
            {
                if (selectTitleButtonNo == 0) selectTitleButtonNo = 1;
                else selectTitleButtonNo = 0;
                gamePadStickLock_Y = true;
            }
            else
            {
                gamePadStickLock_Y = false;
            }
        }
    }
    #endregion

    #region playPanel用関数

    //ゲームスタート時のカウントダウン
    public async UniTask StartCountDown()
    {
        gameStartPanel.SetActive(true);
        startCountText.text = "3";
        audioManager.PlaySE(SE.CountDown1);
        await UniTask.Delay(500);

        startCountText.text = "2";
        audioManager.PlaySE(SE.CountDown1);
        await UniTask.Delay(500);

        startCountText.text = "1";
        audioManager.PlaySE(SE.CountDown1);
        await UniTask.Delay(500);

        startCountText.text = "GO";
        audioManager.PlaySE(SE.CountDown2);
        gameStartPanel.SetActive(false);
        playPanel.SetActive(true);
    }

    public void GamePlayUIStart()
    {
        stageSelectPanel.SetActive(false);
        /*
        if(gameManager. != null)                            //ハイスコアが記録されているなら
        {                                                   //ハイスコアを代入して表示
            highScorePanel.SetActive(true);                 //されていないなら非表示
            //highScoreText.text = 
        }
        else
        {
            highScorePanelSetActive(false);
        }
        */


    }

    //ステージで発生するUI
    public void GamePlayUIUpdate()
    {
        playerHp = gameManager.hp/gameManager.maxHp;                
        hpSlider.value = playerHp;          //HP残量を表示

        if (playerHp <= 0 && !gameManager.isDead)              //HPが0になったら
        {
            GameOverUI();
        }
        else if (playerHp > 0.5f)
        {
            hpColor.color = playerHp_G;     //HPが50％以上なら緑色
        }
        else if (playerHp > 0.1f)
        {
            hpColor.color = playerHp_Y;     //HPが10％以上なら黄色
        }
        else if (playerHp <= 0.1f)
        {
            hpColor.color = playerHp_R;     //HPが10％以下なら赤色
        }
        
        hubSusi = gameManager.sushiCount;                            //
        susiCount = $"{hubSusi.ToString()}貫/{gameManager.maxSushiCount.ToString()}";  //クリアのための必要数が受け取れていない
        susiCountText.text = susiCount;                              //寿司のカウント表示

        timeScore.text = $"Time:{gameManager.time.ToString("00.00")}";           //現在進行形のタイムスコア
        if (gameManager.maxSushiCount <= gameManager.sushiCount)
        {
            audioManager.PlaySE(SE.Goal);
            audioManager.PlayVoice(VOICE.Clear1);
            gameManager.SetGameStateWait();
            gameManager.gariCount += gameManager.stageGariCount;
            GameClearUI();
        }
    }

    private async void GameOverUI()
    {
        playPanel.SetActive(false);
        audioManager.PlaySE(SE.Explosion);

        await UniTask.Delay(1000);
        audioManager.PlaySE(SE.Dead);
        audioManager.PlayVoice(VOICE.Dead);
        await UniTask.Delay(3000);
        gameManager.StageReLoad();
    }

    private async void GameClearUI()
    {
        playPanel.SetActive(false);
/*
        if(gameManager. == null || gameManager. > gameManager.)     //ハイスコアがないもしくは
        {                                                           //ハイスコアより今回のクリアタイムの方が速いなら
            highScore.SetActive(true);                              //ハイスコアテキストを表示、でなければ非表示
        }
        else
        {
            highScore.SetActive(false);
        }
*/
        clearTime.text = $"Time:{gameManager.time.ToString("00.00")}";
        gariCount.text = $"+{gameManager.stageGariCount.ToString()}";   //ステージで獲得したガリを表示

        gameClearPanel.SetActive(true);

        await UniTask.Delay(500);
        gariCount.text = $"{gameManager.gariCount.ToString()}";         //所持しているガリで上書き
        await UniTask.Delay(500);
        susiSoulText.text = gameManager.susiSoulCount.ToString();       //今まで持っていた寿司ソウルを表示
        susiSoulPanel.SetActive(true);
        await UniTask.Delay(300);
        gameManager.susiSoulCount++;
        audioManager.PlaySE(SE.SusiSoul);
        audioManager.PlayVoice(VOICE.Clear2);
        susiSoulText.text = gameManager.susiSoulCount.ToString();      //寿司ソウルを獲得した数値で上書き
        await UniTask.Delay(1000);

        //UIのリセット
        ExitStageName();
        OutVoiceText();
        gamePlayPanel.SetActive(false);
        gameClearPanel.SetActive(false);
        susiSoulPanel.SetActive(false);
        gameManager.SelectStageActive();
    }

    #endregion

    #region shopPanel用関数

    void ItemSelectActtion()
    {
        switch (selectHierarchyNo)
        {
            case 0:
                break;

            case 1:
                break;

            case 2:
                break;
        }
    }

    #endregion

    #region stageSelectPanel

    public void Title_StageSelect_Change()
    {
        titlePanel.SetActive(false);
        stageSelectPanel.SetActive(true);
    }
    public void OnStageName(string stage,string no,string clear)
    {
        stageNameText.text = stage;
        stageNoText.text = no;
        stageClearText.text = clear;
        stageNamePanel.SetActive(true);
    }

    public void ExitStageName()
    {
        stageNamePanel.SetActive(false);
    }

    #endregion

    #region pausePanel

    public void PauseQuitOnClick()
    {
        pausePanel.SetActive(false);
    }

    public void StageSelectBackOnClick()
    {

    }

    public void TaitleBackOnClick()
    {

    }

    public void PausePanelUIUpdate()
    {
        if(gameManager.isStageSelect == true)   //ゲームステートがステージセレクト画面なら
        {
                //stageSelectBackButton.
        }
        else
        {

        }
    }

    #endregion

    #region textPanel用関数

    public void SetVoiceText(string text)
    {
        voiceString = text;
        voiceText.text = voiceString;
    }

    public void OutVoiceText()
    {
        voiceString = null;
        voiceText.text = voiceString;
    }

    #endregion
}
