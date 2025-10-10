using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    #region 共有
    private GameManager gameManager;
    #endregion

    #region GameState.Play
    [Header("ゲームステージで使用する変数")]
    private bool isGameStart = false;
    [SerializeField] private TextMeshProUGUI startCountText;    //スタート時のカウントダウン用テキスト
    [SerializeField] private TextMeshProUGUI timeScore;         //現在進行しているゲームの経過時間
    [SerializeField] private Slider hpSlider;                   //命ゲージ HP "そろそろ寿司を食べないと死ぬぜ"

    [SerializeField] private Image hpColor;                     //HPの残量部分
    private float playerHp;                                     //HP残量実数地
    private Color playerHp_G = new Color(0, 1, 0);              //HP残量50％より多いと緑色
    private Color playerHp_Y = new Color(1, 1, 0);              //HP残量10％より多いと黄色
    private Color playerHp_R = new Color(1, 0, 0);              //HP残量10％以下で赤色
    #endregion

    #region GameState.ItemSelect
    [Header("ショップ画面で使用するUI")]
    [SerializeField] private List<Image> itmes = new List<Image>();      //スキル一覧               ：１
    [SerializeField] private Image defaultItem;                          //お助けアイテム           ：２
    [SerializeField] private Image exitPanel;                            //アイテム選択終了パネル   ：３
    private int itemCount;                              //スキル全体数
    private int selectItemNo;                           //選択しているスキルの番号
    private int selectHierarchyNo;                      //上記番号で選択覧変更

    private Color selectOn = new Color(0, 0, 0, 100 / 255);
    private Color selectOff = new Color(0, 0, 0, 255 / 255);
    #endregion

    #region デバック用
    private int hp;         //ライフゲージ用
    private int hpMax;      //ライフの最大値
    private float time;     //クリアタイム
    #endregion

    private void Start()
    {
        gameManager = GameManager.Instance;
    }

    #region デバック用
    private void Update()
    {
        if (gameManager.gameState == GameState.ItemSelect) Debug.Log(gameManager.uiMove);
        else Debug.Log(gameManager.move);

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

    #region ステージ用関数

    //ゲームスタート時のカウントダウン
    public async void StartCountDown()
    {
        startCountText.text = "3";
        await Task.Delay(500);

        startCountText.text = "2";
        await Task.Delay(500);

        startCountText.text = "1";
        await Task.Delay(500);

        startCountText.text = "GO";
        isGameStart = true;
    }

    //ステージで発生するUI
    public void GamePlayUI()
    {
        playerHp = hp/hpMax;                
        hpSlider.value = playerHp;          //HP残量を表示

        if (playerHp > 0.5f)
        {
            hpColor.color = playerHp_G;     //HPが50％以上なら緑色
        }
        else if (playerHp > 0.1f)
        {
            hpColor.color = playerHp_Y;     //HPが10％以上なら黄色
        }
        else
        {
            hpColor.color = playerHp_R;     //HPが10％以下なら赤色
        }

        timeScore.text = time.ToString();   //現在進行形のタイムスコア
    }

    public void GameClearUI()
    {

    }

    #endregion

    #region セレクト用関数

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
