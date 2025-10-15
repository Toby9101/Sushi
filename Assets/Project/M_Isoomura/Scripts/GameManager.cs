using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public enum GameState 
{
    Title,
    Wait,
    Play,
    ItemSelect,
    StageSelect,
    Pause
}

[System.Serializable]
public class StageNum
{
    public string stageName;
    public string stageNo;
    public string stageClearConditions;
    public int setMaxSushiCount = 20;

}

public class GameManager : MonoBehaviour
{
    //インスタンス化
    public static GameManager Instance { get; private set; }
    private UIManager uiManager;
    private AudioManager audioManager;

    [SerializeField] private PlayerManager playerManager;
    [Header("ゲーム内の各種設定")]
    [SerializeField] private float setMaxHp = 10.0f;
    [SerializeField] private float healValue = 1.0f;
    [SerializeField] private float damageValue = 1.0f;
    [SerializeField] private float damageSpeed = 2.0f;
    [SerializeField] private GameObject startTimeLine;
    [SerializeField] private GameObject mainCameraObj;
    [SerializeField] private GameObject selctStageObj;
    [SerializeField] private GameObject playerObj;
    [SerializeField] private GameObject playerModel;
    public StageNum[] stageNum;
    //データの受け渡し用（カプセル化）
    public GameState gameState {  get; private set; }
    public Vector3 move {  get; private set; }
    public Vector3 cameraAngle { get; private set; }
    public Vector3 uiMove { get; private set; }
    public bool isCameraMove { get; private set; }
    public float hp {  get; private set; }
    public float maxHp { get; private set; }
    public float time { get; private set; }
    public int sushiCount { get; private set; }
    public int maxSushiCount { get; private set; }
    public bool isDead { get; private set; }

    public int stageGariCount;                          //★安田追加
    public int gariCount;                               //★
    public int susiSoulCount;                           //★
    public bool isStageSelect { get; private set; }     //★

    private Vector3 moveInput = Vector3.zero;
    private Vector3 cameraAngleInput = Vector3.zero;
    private Vector3 SelectDefPos = new Vector3(0, 0, -15);
    private float deltaTime;
    private int nowStageNo;

    private void Awake()
    {
        if(Instance != null)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
        playerManager = FindFirstObjectByType<PlayerManager>();
        StageChange(1);
        

        uiManager = UIManager.Instance;
        uiManager.UIManagerSetUp();

        audioManager = AudioManager.Instance;
        audioManager.AudioManagerSetUp();
    }

    private async void GameStageStart(int sushiNum)
    {
        sushiNum -= 2;
        isDead = false;
        gameState = GameState.Wait;
        playerObj.transform.position = Vector3.zero;
        playerModel.transform.rotation = Quaternion.Euler(0,0,0);
        move = Vector3.zero;
        uiManager.OutVoiceText();

        //hpは始めに最大にしておく
        hp = setMaxHp;
        maxHp = setMaxHp;
        maxSushiCount = stageNum[sushiNum].setMaxSushiCount;
        sushiCount = 0;
        time = 0;

        mainCameraObj.SetActive(false);
        uiManager.GamePlayUIStart();
        await StartTimeLine();
        await uiManager.StartCountDown();
        gameState = GameState.Play;

    }

    private async UniTask StartTimeLine()
    {
        startTimeLine.SetActive(true);
        await UniTask.Delay(TimeSpan.FromSeconds(4.6f));
        mainCameraObj.SetActive(true);
        startTimeLine.SetActive(false);

    }
    void Update()
    {
        deltaTime = Time.deltaTime;
        if (gameState == GameState.Play)
        {
            hp -= deltaTime * damageSpeed;
            time += deltaTime;
            uiManager.GamePlayUIUpdate();
            //死亡
            if (hp <= 0)
            {
                isDead = true;
                gameState = GameState.Wait;
                move = Vector3.zero;
            }        
        }
        else if(gameState == GameState.StageSelect)
        {

        }
    }

    public void SetGameStateWait()
    {
        gameState = GameState.Wait;

        //以前の入力値を初期化
        move = Vector3.zero;
    }

    public async void OnEastButton(InputAction.CallbackContext context)
    {
        uiManager.Select();
        if(context.started && gameState != GameState.Wait)
        {
            await playerManager.Jump();
        }
    }

    public void OnPauseButton(InputAction.CallbackContext context)
    {
        gameState = GameState.Pause;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (gameState == GameState.Wait) return;
        if(context.performed)
        {
            moveInput.x = context.ReadValue<Vector2>().x;
            moveInput.z = context.ReadValue<Vector2>().y;

            //プレイ中の処理
            if (gameState == GameState.Play || gameState == GameState.StageSelect)
            {
                move = moveInput;
            }
            //アイテム選択中の処理
            else
            {
                uiMove = moveInput;
            }
        }
        else if (context.canceled)
        {
            move = Vector3.zero;
        }
        
    }
    
    public void OnCameraMove(InputAction.CallbackContext context)
    {
        cameraAngleInput.x = context.ReadValue<Vector2>().x;
        cameraAngleInput.y = context.ReadValue<Vector2>().y;
        cameraAngle = cameraAngleInput;
        if (context.performed)
        {
            isCameraMove = true;
        }
        else
        {
            isCameraMove = false;
        }
    }

    public void SushiCountUp()
    {
        audioManager.PlaySE(SE.Eat);
        audioManager.PlayVoice(VOICE.Eat);
        sushiCount++;
        stageGariCount += 5;
        hp += healValue;
        if(hp > setMaxHp) hp = setMaxHp;
    }

    public void Damage()
    {
        audioManager.PlaySE(SE.Explosion);
        audioManager.PlayVoice(VOICE.Damage);
        hp -= damageValue;
        if (hp < 0) hp = 0;
    }

    public void StageChange(int sceneNo)
    {
        selctStageObj.SetActive(false);

        nowStageNo = sceneNo;
        SceneManager.LoadScene(nowStageNo, LoadSceneMode.Additive);

        if(nowStageNo >= 2)
        {

            //uiManager.GamePlayUIStart();
            GameStageStart(sceneNo);          
        }
        else
        {
            isStageSelect = false;            
            playerObj.SetActive(false);
            mainCameraObj.SetActive(false);
        }
    }

    public void SelectStageActive()
    {
        //カーソルの非表示
        Cursor.visible = false;
        playerObj.transform.position = SelectDefPos;
        playerModel.transform.rotation = Quaternion.Euler(0, 0, 0);

        isStageSelect = true;
        selctStageObj.SetActive(true);
        playerObj.SetActive(true);
        mainCameraObj.SetActive(true);
        uiManager.Title_StageSelect_Change();

        SceneManager.UnloadSceneAsync(nowStageNo);
        gameState = GameState.StageSelect;
    }

    public void StageReLoad()
    {
        SceneManager.UnloadSceneAsync(nowStageNo);
        SceneManager.LoadScene(nowStageNo, LoadSceneMode.Additive);
        GameStageStart(nowStageNo);
    }
}
