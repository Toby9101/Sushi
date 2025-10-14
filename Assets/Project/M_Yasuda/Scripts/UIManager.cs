using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class UIManager : MonoBehaviour
{
    #region 共有
    public static UIManager Instance { get; private set; }
    private GameManager gameManager;

    [Header("パネル一覧")]
    [SerializeField] private GameObject titlePanel;
    [SerializeField] private GameObject gamePlayPanel;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject stageSelectPanel;
    [SerializeField] private GameObject pausePanel;

    private Color selectOn = new Color(0, 0, 0, 100 / 255);
    private Color selectOff = new Color(0, 0, 0, 255 / 255);
    #endregion

    #region titlePanel
    #endregion

    #region gamePlayPanel

    [Header("ゲーム中パネル一覧")]
    [SerializeField] private GameObject gameStartPanel;
    [SerializeField] private GameObject playPanel;
    [SerializeField] private GameObject gameClearPanel;
    [SerializeField] private GameObject gameOverPanel;


    [Header("スタート")]
    [SerializeField] private TextMeshProUGUI startCountText;    //スタート時のカウントダウン用テキスト
    private bool isGameStart = false;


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
    #endregion

    #region pausePanel
    #endregion


    #region デバック用
    //private int hp;         //ライフゲージ用
    //private int hpMax;      //ライフの最大値
    //private float time;     //クリアタイム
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

    #region デバック用関数
    public void UIManagerUpdate()
    {
        switch (gameManager.gameState)
        {
            case GameState.Play:
                break;

            case GameState.ItemSelect:
                ItemSelectActtion();
                break;
        }
    }
    #endregion

    #region titlePanel用関数

    #endregion

    #region playPanel用関数

    //ゲームスタート時のカウントダウン
    public async UniTask StartCountDown()
    {
        gameManager = GameManager.Instance;         //ゲームマネージャーのインスタンス取得

        gameStartPanel.SetActive(true);
        startCountText.text = "3";
        await UniTask.Delay(500);

        startCountText.text = "2";
        await UniTask.Delay(500);

        startCountText.text = "1";
        await UniTask.Delay(500);

        startCountText.text = "GO";
        gameStartPanel.SetActive(false);
        GamePlayUIStart();
        isGameStart = true;
    }

    private void GamePlayUIStart()
    {
        /*
        maxSusi = gameManager.                              //寿司の必要数を代入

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
        playPanel.SetActive(true);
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
        else if(playerHp <= 0.1f)
        {
            hpColor.color = playerHp_R;     //HPが10％以下なら赤色
        }
        else if(playerHp <= 0)              //HPが0になったら
        {

        }

            hubSusi = gameManager.sushiCount;                            //
        susiCount = $"{hubSusi.ToString()}貫/{gameManager.maxSushiCount.ToString()}";  //クリアのための必要数が受け取れていない
        susiCountText.text = susiCount;                              //寿司のカウント表示

        if(gameManager.maxSushiCount <= gameManager.sushiCount)
        {
            gameManager.SetGameStateWait();
            GameClearUI();
        }
        timeScore.text = $"Time:{gameManager.time.ToString("00.00")}";           //現在進行形のタイムスコア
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
        //gariCount.text = $"+{gameManager..ToString()}";   //ステージで獲得したガリを表示

        gameClearPanel.SetActive(true);

        await Task.Delay(500);
        //gariCount.text = $"{gameManager..ToString()}";    //所持しているガリで上書き
        await Task.Delay(500);
        //susiSoulText.text = gameManager..ToString();      //今まで持っていた寿司ソウルを表示
        susiSoulPanel.SetActive(true);
        await Task.Delay(500);
        //susiSoulText.text = gameManager..ToString();      //寿司ソウルを獲得した数値で上書き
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
}
