using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;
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
    [SerializeField] private GameObject optionPanel;
    [SerializeField] private GameObject textPanel;
    [SerializeField] private GameObject loadPanel;

    private Color selectOn = new Color(100f / 255f, 100f / 255f, 100f / 255f, 255 / 255);
    private Color selectOff = new Color(0, 0, 0, 255 / 255);
    private ColorBlock buttonColors_On;
    private ColorBlock buttonColors_Off;

    private bool gamePadStickLock_X = false;
    private bool gamePadStickLock_Y = false;

    [SerializeField] private float unLockTime = 0.3f;
    private float nowLockTime;
    #endregion

    #region titlePanel
    [Header("タイトルシーン設定")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button openCreditButton;
    [SerializeField] private GameObject creditPanel;
    [SerializeField] private Button exitCreditButton;

    Rigidbody rb;

    private int selectTitleButtonNo = 1;
    private bool selectCredit = false;
    private bool openCreditPanel = false;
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
    [SerializeField] private TextMeshProUGUI shopGariText;
    //[SerializeField] private List<GameObject> itmes = new List<GameObject>();    //スキル一覧               ：１
    //[SerializeField] private GameObject defaultItem;                             //お助けアイテム           ：２
    [SerializeField] private Button shopExitButton;                                //アイテム選択終了パネル   ：３
    [SerializeField] private Image itemsCheckMark;
    [SerializeField] private Image itemsSelect;
    [SerializeField] private Image itemCheckMark;
    [SerializeField] private Image itemSelect;
    [SerializeField] private GameObject item1GariPanel;
    [SerializeField] private GameObject item2GariPanel;
    private int selectItemNo;               //選択しているスキルの番号
    private int selectHierarchyNo;          //上記番号で選択覧変更
    private bool canBuy = false;            //アイテムを買えたかどうか
    

    #endregion

    #region stageSelectPanel
    [Header("StageSelectPanel")]
    [SerializeField] private GameObject stageNamePanel;
    [SerializeField] private TextMeshProUGUI stageNameText;
    [SerializeField] private TextMeshProUGUI stageNoText;
    [SerializeField] private TextMeshProUGUI stageClearText;
    [SerializeField] private TextMeshProUGUI stageSelectSusiSoul;
    [SerializeField] private GameObject padControl;
    [SerializeField] private GameObject keyControl;

    #endregion

    #region pausePanel
    [Header("PausePanel")]
    [SerializeField] private Button pauseQuitButton;
    [SerializeField] private Button optionButton;
    [SerializeField] private Button stageSelectBackButton;
    [SerializeField] private Button titleBackButton;
    [SerializeField] private TextMeshProUGUI pauseSusiSoulCount;
    [SerializeField] private TextMeshProUGUI pauseGariCount;
    private Image stageSelectBackImage;
    private Color a_On = new Color(1, 1, 1, 1);
    private Color a_Off = new Color(1, 1, 1, 0);
    private int selectPauseNo = 1;
    private bool isOption = false;
    #endregion

    #region optionPanel
    [Header("OptionPanel")]
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider seSlider;
    [SerializeField] private Slider voiceSlider;
    [SerializeField] private Slider cameraXSlider;
    [SerializeField] private Slider cameraYSlider;

    [SerializeField] private TextMeshProUGUI bgmValText;
    [SerializeField] private TextMeshProUGUI seValText;
    [SerializeField] private TextMeshProUGUI voiceValText;
    [SerializeField] private TextMeshProUGUI cameraXValText;
    [SerializeField] private TextMeshProUGUI cameraYValText;

    [SerializeField] private TextMeshProUGUI bgmImageText;
    [SerializeField] private TextMeshProUGUI seImageText;
    [SerializeField] private TextMeshProUGUI voiceImageText;
    [SerializeField] private TextMeshProUGUI cameraXImageText;
    [SerializeField] private TextMeshProUGUI cameraYImageText;

    private Color selectText_ON = Color.yellow;
    private Color selectText_OFF = Color.white;

    [SerializeField] private Button pauseBackButton;

    //注意：Valは大きさの取得用であり書き換えてもスライダーは変更されません
    [HideInInspector] public float bgmVal = 10f;
    [HideInInspector] public float seVal = 10f;
    [HideInInspector] public float voiceVal = 10f;
    [HideInInspector] public float cameraXVal = 10f;
    [HideInInspector] public float cameraYVal = 10f;

    private int selectOptionNo = 1;
    #endregion

    #region textPanel
    [Header("TextPanel")]
    [SerializeField] private TextMeshProUGUI voiceText;
    private string voiceString;
    #endregion

    #region loadPanel
    [SerializeField] private GameObject fadeInPanel;
    [SerializeField] private GameObject fadeOutPanel;
    #endregion

    #region 共有関数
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

        buttonColors_On.normalColor = selectOn;
        buttonColors_Off.normalColor = selectOff;


        buttonColors_On.highlightedColor = selectOn;
        buttonColors_On.colorMultiplier  = 1;
        buttonColors_On.fadeDuration     = 0.1f;
        buttonColors_On.pressedColor     = selectOn;
        buttonColors_On.selectedColor    = selectOn;
        buttonColors_On.disabledColor    = selectOn;

        buttonColors_Off.highlightedColor = selectOn;
        buttonColors_Off.colorMultiplier = 1;
        buttonColors_Off.fadeDuration = 0.1f;
        buttonColors_Off.pressedColor = selectOn;
        buttonColors_Off.selectedColor = selectOn;
        buttonColors_Off.disabledColor = selectOn;

        //オプションデータの呼び出し
        bgmSlider.value = gameManager.optionData.BGMVolume;
        seSlider.value = gameManager.optionData.SEVolume;
        voiceSlider.value = gameManager.optionData.voiceVolume;
        cameraXSlider.value = gameManager.optionData.cameraSensitivityX;
        cameraYSlider.value = gameManager.optionData.cameraSensitivityY;

        stageSelectBackImage = stageSelectBackButton.gameObject.GetComponent<Image>();
    }

    public void Select()
    {
        if (gameManager.isPause)
        {
            if (isOption)
            {
                if (selectOptionNo == 6)
                {
                    PauseBackOnClick();
                }
                return;
            }
            if (selectPauseNo == 1)
            {
                PauseQuitOnClick();
            }
            else if (selectPauseNo == 2)
            {
                OptionOnCkick();
            }
            else if (selectPauseNo == 3)
            {
                StageSelectBackOnClick();
            }
            else 
            { 
                TitleBackOnClick();
            }
            return;
        }

        switch (gameManager.gameState)
        {
            case GameState.Title:
                if (openCreditPanel)
                {
                    CloseCreditOnClick();
                }
                else if (selectCredit)
                {
                    OpenCreditOnClick();
                }
                else if (selectTitleButtonNo == 1)
                {
                    gameManager.SetGameStateWait();
                    StartOnClick();
                }
                else
                {
                    gameManager.SetGameStateWait();
                    QuitOnClick();
                }
            break;

            case GameState.ItemSelect:
                if(selectHierarchyNo == 1)
                {
                    if(selectItemNo == 0)
                    {
                        Items0OnClick();
                    }
                    else if(selectItemNo == 1)
                    {
                        Items1OnClick();
                    }
                    else
                    {
                        Items2OnClick();
                    }
                }
                else if (selectHierarchyNo == 2)
                {
                    ItemDefoOnClick();
                }
                else
                {
                    ExitShopOnClick();
                }
            break;
        }
    }
    #endregion

    #region titlePanel用関数

    public void OpenStartPanel()
    {
        if (!gameManager.isGamePad)
        {
            //カーソルの表示
            Cursor.visible = true;
        }
        selectTitleButtonNo = 1;
        gameManager.SetGameStateTitle();
        titlePanel.SetActive(true);
        audioManager.PlayBGM(BGM.Title, 0.5f);
    }

    public async void StartOnClick()
    {
        //カーソルの非表示
        Cursor.visible = false;

        rb = GameObject.FindGameObjectWithTag("TitleSushi").GetComponent<Rigidbody>();
        rb.useGravity = true;
        audioManager.PlaySE(SE.SusiSoul);

        await Task.Delay(800);

        audioManager.PlaySE(SE.CountDown2);

        await Task.Delay(800);

        FadeOut();
        gameManager.SelectStageActive();
        audioManager.PlayBGM(BGM.StageSelect);
    }

    public void QuitOnClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void OpenCreditOnClick()
    {
        creditPanel.SetActive(true);
        openCreditPanel = true;
    }

    public void CloseCreditOnClick()
    {
        creditPanel.SetActive(false);
        openCreditPanel = false;
    }

    public void TitleUIUpdate()
    {
        if (gameManager.isGamePad)
        {
            if (openCreditPanel)
            {
            }
            else if (selectCredit)
            {
                openCreditButton.colors = buttonColors_On;
                startButton.colors = buttonColors_Off;
                quitButton.colors = buttonColors_Off;
            }
            if (selectTitleButtonNo == 1)
            {
                openCreditButton.colors = buttonColors_Off;
                startButton.colors = buttonColors_On;
                quitButton.colors = buttonColors_Off;
            }
            else
            {
                openCreditButton.colors = buttonColors_Off;
                startButton.colors = buttonColors_Off;
                quitButton.colors = buttonColors_On;
            }

            if ((gameManager.uiMove.x >= 0.3f || gameManager.uiMove.x <= -0.3f) && gamePadStickLock_X == false)
            {
                if (selectCredit) selectCredit = false;
                else selectCredit = true;

                gamePadStickLock_X = true;
            }
            else if ((gameManager.uiMove.x >= 0.3f || gameManager.uiMove.x <= -0.3f)) { }
            else
            {
                gamePadStickLock_X = false;
            }

            if (!selectCredit)
            {
                if ((gameManager.uiMove.z >= 0.3f || gameManager.uiMove.z <= -0.3f) && gamePadStickLock_Y == false)
                {
                    if (selectTitleButtonNo == 1) selectTitleButtonNo = 2;
                    else selectTitleButtonNo = 1;

                    gamePadStickLock_Y = true;
                }
                else if ((gameManager.uiMove.z >= 0.3f || gameManager.uiMove.z <= -0.3f)) { }
                else
                {
                    gamePadStickLock_Y = false;
                }
            }
        }
        else
        {
            startButton.colors = buttonColors_Off;
            quitButton.colors = buttonColors_Off;
            openCreditButton.colors = buttonColors_Off;
        }
    }
    #endregion

    #region playPanel用関数

    //ゲームスタート時のカウントダウン
    public async UniTask StartCountDown()
    {
        gamePlayPanel.SetActive(true);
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

    public void OpenGamePlayPanel()
    {
        playPanel.SetActive(true);
        gamePlayPanel.SetActive(true);
    }

    public void CloseGamePlayPanel()
    {
        gamePlayPanel.SetActive(false);
        playPanel.SetActive(false);
    }

    //ステージで発生するUI
    public void GamePlayUIUpdate()
    {
        playerHp = gameManager.hp/gameManager.maxHp;                
        hpSlider.value = playerHp;          //HP残量を表示

        if (playerHp > 0.5f)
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

        
    }

    public async void GameOverUI()
    {
        playPanel.SetActive(false);
        audioManager.PlaySE(SE.Explosion);

        await UniTask.Delay(1000);
        audioManager.PlaySE(SE.Dead);
        audioManager.PlayVoice(VOICE.Dead);
        await UniTask.Delay(3000);
        FadeOut();
        gameManager.StageReLoad();
    }

    public async void GameClearUI()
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


        audioManager.PlayBGM(BGM.Goal);

        clearTime.text = $"Time:{gameManager.time.ToString("00.00")}";
        gariCount.text = $"+{gameManager.stageGariCount.ToString()}";   //ステージで獲得したガリを表示

        gameClearPanel.SetActive(true);

        await UniTask.Delay(500);
        gariCount.text = $"{gameManager.data.gariCount.ToString()}";         //所持しているガリで上書き
        await UniTask.Delay(500);
        susiSoulText.text = gameManager.sushiSoulCount.ToString();       //今まで持っていた寿司ソウルを表示
        susiSoulPanel.SetActive(true);
        await UniTask.Delay(300);
        gameManager.SushiSoulUp();
        audioManager.PlayVoice(VOICE.Clear2);
        susiSoulText.text = gameManager.sushiSoulCount.ToString();      //寿司ソウルを獲得した数値で上書き
        await UniTask.Delay(1500);
        audioManager.StopBGM(0.5f);

        //UIのリセット
        ExitStageName();
        OutVoiceText();
        gamePlayPanel.SetActive(false);
        gameClearPanel.SetActive(false);
        susiSoulPanel.SetActive(false);
        FadeOut();
        gameManager.SelectStageActive();
    }

    #endregion

    #region shopPanel用関数

    public void OpenShopPanel()
    {
        if (!gameManager.isGamePad)
        {
            //カーソルの表示
            Cursor.visible = true;
        }

        selectHierarchyNo = 1;
        selectItemNo = 0;
        if (gameManager.data.isUnlockedItems[0]) item1GariPanel.SetActive(false);
        else item1GariPanel.SetActive(true);

        if (gameManager.data.isUnlockedItems[1]) item2GariPanel.SetActive(false);
        else item2GariPanel.SetActive(true);

        if(gameManager.data.selectItemNum == 0) itemsCheckMark.rectTransform.anchoredPosition = new Vector3(150, -30, 0);
        else if (gameManager.data.selectItemNum == 1) itemsCheckMark.rectTransform.anchoredPosition = new Vector3(450, -30, 0);
        else itemsCheckMark.rectTransform.anchoredPosition = new Vector3(750, -30, 0);

        if (gameManager.data.isUnlockedHelp) itemCheckMark.enabled = true;
        else itemCheckMark.enabled = false;

        shopGariText.text = gameManager.data.gariCount.ToString();

        shopPanel.SetActive(true);
        gamePadStickLock_Y = true;
    }

    public void CloseShopPanel()
    {
        shopPanel.SetActive(false);
    }

    public void Items0OnClick()
    {
        audioManager.PlaySE(SE.ItemSelect);
        gameManager.SelectItem(0);
        itemsCheckMark.rectTransform.anchoredPosition = new Vector3(150, -30, 0);
    }

    public void Items1OnClick() 
    {
        if (!gameManager.data.isUnlockedItems[0])
        {
            canBuy = gameManager.ItemBuy(1, 150);
            if(canBuy) audioManager.PlaySE(SE.By1);
            else audioManager.PlaySE(SE.By2);
        }

        if (gameManager.data.isUnlockedItems[0])
        {
            audioManager.PlaySE(SE.ItemSelect);
            shopGariText.text = gameManager.data.gariCount.ToString();
            item1GariPanel.SetActive(false);
            gameManager.SelectItem(1);
            itemsCheckMark.rectTransform.anchoredPosition = new Vector3(450, -30, 0);
        }       
        
    }

    public void Items2OnClick()
    {
        if (!gameManager.data.isUnlockedItems[1])
        {
            canBuy = gameManager.ItemBuy(2, 150);
            if (canBuy) audioManager.PlaySE(SE.By1);
            else audioManager.PlaySE(SE.By2);
        }

        if (gameManager.data.isUnlockedItems[1])
        {
            audioManager.PlaySE(SE.ItemSelect);
            shopGariText.text = gameManager.data.gariCount.ToString();
            item2GariPanel.SetActive(false);
            gameManager.SelectItem(2);
            itemsCheckMark.rectTransform.anchoredPosition = new Vector3(750, -30, 0);
        }
        
    }

    public void ItemDefoOnClick()
    {
        if (!gameManager.data.isUnlockedHelp)
        {
            canBuy = gameManager.ItemBuy(100);
            if (canBuy)
            {
                shopGariText.text = gameManager.data.gariCount.ToString();
                audioManager.PlaySE(SE.By1);
                itemCheckMark.enabled = true;
            }
            else audioManager.PlaySE(SE.By2);
        }
    }

    public void ExitShopOnClick()
    {
        //カーソルの非表示
        Cursor.visible = false;
        CloseShopPanel();
        OpenStageSelectPanel();
        gameManager.ExitShop();
    }

    public void ItemSelectActtion()
    {
        if (gameManager.isGamePad)
        {
            if (selectHierarchyNo == 1)
            {
                shopExitButton.colors = buttonColors_Off;
                itemSelect.enabled = false;
                itemsSelect.enabled = true;

                if (selectItemNo == 0)
                {
                    itemsSelect.rectTransform.anchoredPosition = new Vector3(75, 0, 0);
                }
                else if (selectItemNo == 1)
                {
                    itemsSelect.rectTransform.anchoredPosition = new Vector3(375, 0, 0);
                }
                else if (selectItemNo == 2)
                {
                    itemsSelect.rectTransform.anchoredPosition = new Vector3(675, 0, 0);
                }
            }
            else if (selectHierarchyNo == 2)
            {
                shopExitButton.colors = buttonColors_Off;
                itemSelect.enabled = true;
                itemsSelect.enabled = false;
            }
            else if (selectHierarchyNo == 3)
            {
                shopExitButton.colors = buttonColors_On;
                itemSelect.enabled = false;
                itemsSelect.enabled = false;
            }


            if (gameManager.uiMove.z >= 0.3f && gamePadStickLock_Y == false)
            {
                selectHierarchyNo--;
                
                if (selectHierarchyNo <= 0) selectHierarchyNo = 3;

                gamePadStickLock_Y = true;
            }
            else if (gameManager.uiMove.z <= -0.3f && gamePadStickLock_Y == false)
            {
                selectHierarchyNo++;

                if (selectHierarchyNo >= 4) selectHierarchyNo = 1;

                gamePadStickLock_Y = true;
            }
            else if ((gameManager.uiMove.z >= 0.3f || gameManager.uiMove.z <= -0.3f)) { }
            else
            {
                gamePadStickLock_Y = false;
            }

            if (selectHierarchyNo == 1) 
            {
                if (gameManager.uiMove.x >= 0.3f && gamePadStickLock_X == false)
                {
                    selectItemNo++;

                    if (selectItemNo >= 3) selectItemNo = 0;

                    gamePadStickLock_X = true;
                }
                else if (gameManager.uiMove.x <= -0.3f && gamePadStickLock_X == false)
                {
                    selectItemNo--;

                    if (selectItemNo <= -1) selectItemNo = 2;

                    gamePadStickLock_X = true;
                }
                else if ((gameManager.uiMove.x >= 0.3f || gameManager.uiMove.x <= -0.3f)) { }
                else
                {
                    gamePadStickLock_X = false;
                }
            }
        }
        else
        {
            shopExitButton.colors = buttonColors_Off;
            itemSelect.enabled = false;
            itemsSelect.enabled = false;
        }
    }

    #endregion

    #region stageSelectPanel用関数

    public void OpenStageSelectPanel()
    {
        titlePanel.SetActive(false);
        stageSelectPanel.SetActive(true);
        stageSelectSusiSoul.text = gameManager.sushiSoulCount.ToString();
        
        if (gameManager.isGamePad)
        {
            padControl.SetActive(true);
            keyControl.SetActive(false);
        }
        else
        {
            padControl.SetActive(false);
            keyControl.SetActive(true);
        }
        
    }

    public void CloseStageSelectPanel()
    {
        stageSelectPanel.SetActive(false);
        stageNamePanel.SetActive(false);
    }

    public void OnStageName(StageNum stageNum)
    {
        stageNameText.text = stageNum.stageName;
        stageNoText.text = stageNum.stageNo;
        stageClearText.text = stageNum.stageClearConditions;
        stageNamePanel.SetActive(true);
    }

    public void ExitStageName()
    {
        stageNamePanel.SetActive(false);
    }

    #endregion

    #region pausePanel用関数

    public void OpenPausePanel()
    {
        if (!gameManager.isGamePad)
        {
            //カーソルの表示
            Cursor.visible = true;
        }

        selectPauseNo = 1;
        CloseGamePlayPanel();
        CloseStageSelectPanel();
        pausePanel.SetActive(true);
        textPanel.SetActive(false);
    }

    public void ClosePausePanel()
    {
        //カーソルの非表示
        Cursor.visible = false;

        pausePanel.SetActive(false);
    }

    public void PauseQuitOnClick()
    {
        gameManager.ExitPause();
        if(gameManager.gameState == GameState.StageSelect) OpenStageSelectPanel();
        if(gameManager.gameState == GameState.Play) OpenGamePlayPanel();
        CloseOptionPanel();
    }

    public void OptionOnCkick()
    {
        pausePanel.SetActive(false);
        OpenOptionPanel();
    }

    public void StageSelectBackOnClick()
    {
        if (gameManager.gameState != GameState.StageSelect)
        {
            FadeOut();
            gameManager.SetGameStateWait();
            gameManager.SelectStageActive();
            gameManager.ExitPause();
        }
    }

    public void TitleBackOnClick()
    {
        FadeOut();
        gameManager.SetGameStateWait();
        gameManager.StageChange(1);
        gameManager.ExitPause();
        OpenStartPanel();
    }

    public void PausePanelUIUpdate()
    {
        if (isOption)
        {
            OptionPanelUIUpdate();
            return;
        }

        if (gameManager.isGamePad)
        {
            if (selectPauseNo == 1)
            {
                pauseQuitButton.colors = buttonColors_On;
                optionButton.colors = buttonColors_Off;
                stageSelectBackButton.colors = buttonColors_Off;
                titleBackButton.colors = buttonColors_Off;
            }
            else if(selectPauseNo == 2)
            {
                pauseQuitButton.colors = buttonColors_Off;
                optionButton.colors = buttonColors_On;
                stageSelectBackButton.colors = buttonColors_Off;
                titleBackButton.colors = buttonColors_Off;
            }
            else if(selectPauseNo == 3)
            {
                pauseQuitButton.colors = buttonColors_Off;
                optionButton.colors = buttonColors_Off;
                stageSelectBackButton.colors = buttonColors_On;
                titleBackButton.colors = buttonColors_Off;
            }
            else
            {
                pauseQuitButton.colors = buttonColors_Off;
                optionButton.colors = buttonColors_Off;
                stageSelectBackButton.colors = buttonColors_Off;
                titleBackButton.colors = buttonColors_On;
            }

            if (gameManager.uiMove.z >= 0.3f && gamePadStickLock_Y == false)
            {
                selectPauseNo--;
                if(gameManager.gameState == GameState.StageSelect
                    && selectPauseNo == 3) selectPauseNo--;

                if (selectPauseNo <= 0) selectPauseNo = 4;

                gamePadStickLock_Y = true;
            }
            else if(gameManager.uiMove.z <= -0.3f && gamePadStickLock_Y == false)
            {
                selectPauseNo++;
                if (gameManager.gameState == GameState.StageSelect
                    && selectPauseNo == 3) selectPauseNo++;

                if (selectPauseNo >= 5) selectPauseNo = 1;

                gamePadStickLock_Y = true;
            }
            else if ((gameManager.uiMove.z >= 0.3f || gameManager.uiMove.z <= -0.3f)) { }
            else
            {
                gamePadStickLock_Y = false;
            }
        }
        else
        {
            pauseQuitButton.colors = buttonColors_Off;
            stageSelectBackButton.colors = buttonColors_Off;
            titleBackButton.colors = buttonColors_Off;
        }
    

        if(gameManager.gameState == GameState.StageSelect)   //ゲームステートがステージセレクト画面なら
        {
            stageSelectBackImage.color = a_Off;
        }
        else
        {
            stageSelectBackImage.color= a_On;
        }

        pauseSusiSoulCount.text = gameManager.data.sushiSoulCount.ToString();
        pauseGariCount.text = gameManager.data.gariCount.ToString();
    }

    #endregion

    #region optionPanel用関数

    public void OpenOptionPanel()
    {
        selectOptionNo = 1;
        isOption = true;
        optionPanel.SetActive(true);
    }

    public void CloseOptionPanel()
    {
        isOption = false;
        /*
         ここに設定のセーブを実装
        */
        gameManager.AudioOptionSave();
        gameManager.cameraOptionSave();
        optionPanel.SetActive(false);
    }

    public void PauseBackOnClick()
    {
        CloseOptionPanel();
        OpenPausePanel();
    }

    public void OptionPanelUIUpdate()
    {
        bgmVal = bgmSlider.value - (bgmSlider.value % 1);
        seVal = seSlider.value - (seSlider.value % 1);
        voiceVal = voiceSlider.value - (voiceSlider.value % 1);
        cameraXVal = cameraXSlider.value - (cameraXSlider.value % 1);
        cameraYVal = cameraYSlider.value - (cameraYSlider.value % 1);

        bgmValText.text = bgmVal.ToString("N0");
        seValText.text = seVal.ToString("N0");
        voiceValText.text = voiceVal.ToString("N0");
        cameraXValText.text = cameraXVal.ToString("N0");
        cameraYValText.text = cameraYVal.ToString("N0");

        audioManager.SetVolume();

        if (gameManager.isGamePad)
        {
            if (selectOptionNo == 1)
            {
                bgmImageText.color = selectText_ON;
                seImageText.color = selectText_OFF;
                voiceImageText.color = selectText_OFF;
                cameraXImageText.color = selectText_OFF;
                cameraYImageText.color = selectText_OFF;
                pauseBackButton.colors = buttonColors_Off;
            }
            else if (selectOptionNo == 2)
            {
                bgmImageText.color = selectText_OFF;
                seImageText.color = selectText_ON;
                voiceImageText.color = selectText_OFF;
                cameraXImageText.color = selectText_OFF;
                cameraYImageText.color = selectText_OFF;
                pauseBackButton.colors = buttonColors_Off;
            }
            else if (selectOptionNo == 3)
            {
                bgmImageText.color = selectText_OFF;
                seImageText.color = selectText_OFF;
                voiceImageText.color = selectText_ON;
                cameraXImageText.color = selectText_OFF;
                cameraYImageText.color = selectText_OFF;
                pauseBackButton.colors = buttonColors_Off;
            }
            else if (selectOptionNo == 4)
            {
                bgmImageText.color = selectText_OFF;
                seImageText.color = selectText_OFF;
                voiceImageText.color = selectText_OFF;
                cameraXImageText.color = selectText_ON;
                cameraYImageText.color = selectText_OFF;
                pauseBackButton.colors = buttonColors_Off;
            }
            else if (selectOptionNo == 5)
            {
                bgmImageText.color = selectText_OFF;
                seImageText.color = selectText_OFF;
                voiceImageText.color = selectText_OFF;
                cameraXImageText.color = selectText_OFF;
                cameraYImageText.color = selectText_ON;
                pauseBackButton.colors = buttonColors_Off;
            }
            else if (selectOptionNo == 6)
            {
                bgmImageText.color = selectText_OFF;
                seImageText.color = selectText_OFF;
                voiceImageText.color = selectText_OFF;
                cameraXImageText.color = selectText_OFF;
                cameraYImageText.color = selectText_OFF;
                pauseBackButton.colors = buttonColors_On;
            }

            if (gameManager.uiMove.x >= 0.3f && gamePadStickLock_X == false)
            {
                if (selectOptionNo == 1 && bgmVal < 10) bgmSlider.value++;
                if (selectOptionNo == 2 && seVal < 10) seSlider.value ++;
                if (selectOptionNo == 3 && voiceVal < 10) voiceSlider.value ++;
                if (selectOptionNo == 4 && cameraXVal < 10) cameraXSlider.value++;
                if (selectOptionNo == 5 && cameraYVal < 10) cameraYSlider.value++;

                gamePadStickLock_X = true;
                nowLockTime = unLockTime;
            }
            else if (gameManager.uiMove.x <= -0.3f && gamePadStickLock_X == false)
            {
                if (selectOptionNo == 1 && bgmVal > 0) bgmSlider.value--;
                if (selectOptionNo == 2 && seVal > 0) seSlider.value--;
                if (selectOptionNo == 3 && voiceVal > 0) voiceSlider.value--;
                if (selectOptionNo == 4 && cameraXVal > 0) cameraXSlider.value--;
                if (selectOptionNo == 5 && cameraYVal > 0) cameraYSlider.value--;

                gamePadStickLock_X = true;
                nowLockTime = unLockTime;
            }
            else if ((gameManager.uiMove.x >= 0.3f || gameManager.uiMove.x <= -0.3f))
            {
                if (nowLockTime < 0)
                {
                    gamePadStickLock_X = false;
                    nowLockTime = unLockTime;
                }
                else nowLockTime = nowLockTime - Time.unscaledDeltaTime;
            }
            else
            {
                gamePadStickLock_X = false;
            }
            

            if (gameManager.uiMove.z >= 0.3f && gamePadStickLock_Y == false)
            {
                selectOptionNo--;

                if (selectOptionNo <= 0) selectOptionNo = 6;

                gamePadStickLock_Y = true;
            }
            else if (gameManager.uiMove.z <= -0.3f && gamePadStickLock_Y == false)
            {
                selectOptionNo++;

                if (selectOptionNo >= 7) selectOptionNo = 1;

                gamePadStickLock_Y = true;
            }
            else if ((gameManager.uiMove.z >= 0.3f || gameManager.uiMove.z <= -0.3f)) { }
            else
            {
                gamePadStickLock_Y = false;
            }
        }
        else
        {
            pauseBackButton.colors = buttonColors_Off;
        }
    }

    #endregion

    #region textPanel用関数

    public async void SetVoiceText(string text)
    {
        textPanel.SetActive(true);
        voiceString = text;
        voiceText.text = voiceString;

        await UniTask.Delay(3000);
        if (!audioManager.audioSourceVoice.isPlaying)
        {
            OutVoiceText();
        } 
    }

    public void OutVoiceText()
    {
        voiceString = null;
        voiceText.text = voiceString;
        textPanel.SetActive(false);
    }

    #endregion

    #region fadePanel用関数

    public void FadeOut()
    {
        fadeInPanel.SetActive(false);
        fadeOutPanel.SetActive(true);
        loadPanel.SetActive(true);
    }

    public async UniTask FadeIn()
    {
        fadeOutPanel.SetActive(false);
        fadeInPanel.SetActive(true);
        loadPanel.SetActive(true);

        await UniTask.Delay(1000);

        FadeEnd();
    }

    public void FadeEnd()
    {
        loadPanel.SetActive(false);
        fadeOutPanel.SetActive(false);
        fadeInPanel.SetActive(false);
    }

    #endregion
}
