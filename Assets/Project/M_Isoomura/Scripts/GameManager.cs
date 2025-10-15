using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public enum GameState 
{
    Wait,
    Play,
    ItemSelect
}


public class GameManager : MonoBehaviour
{
    //インスタンス化
    public static GameManager Instance { get; private set; }
    private UIManager uiManager;

    [SerializeField] private PlayerManager playerManager;
    [Header("ゲーム内の各種設定")]
    [SerializeField] private float setMaxHp = 10.0f;
    [SerializeField] private int setMaxSushiCount = 20;
    [SerializeField] private float healValue = 1.0f;
    [SerializeField] private float damageValue = 1.0f;
    [SerializeField] private float damageSpeed = 2.0f;
    [SerializeField] private GameObject startTimeLine;
    [SerializeField] private GameObject mainCameraObj;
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

    private Vector3 moveInput = Vector3.zero;
    private Vector3 cameraAngleInput = Vector3.zero;
    private float deltaTime;

    private async void Awake()
    {
        if(Instance != null)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }

        gameState = GameState.Wait;
        //カーソルの非表示
        Cursor.visible = false;
        playerManager = FindFirstObjectByType<PlayerManager>();

        //hpは始めに最大にしておく
        hp = setMaxHp;
        maxHp = setMaxHp;
        maxSushiCount = setMaxSushiCount;

        mainCameraObj.SetActive(false);
        await StartTimeLine();
        uiManager = UIManager.Instance;
        await uiManager.StartCountDown();
        gameState = GameState.Play;
    }

    private async UniTask StartTimeLine()
    {
        startTimeLine.SetActive(true);
        await UniTask.Delay(TimeSpan.FromSeconds(4));
        mainCameraObj.SetActive(true);
        startTimeLine.SetActive(false);

    }
    void Update()
    {
        deltaTime = Time.deltaTime;
        hp -= deltaTime * damageSpeed;
        time += deltaTime;

        if(gameState == GameState.Play)
        {
            uiManager.GamePlayUIUpdate();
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

    public void OnMove(InputAction.CallbackContext context)
    {
        if (gameState == GameState.Wait) return;
        if(context.performed)
        {
            moveInput.x = context.ReadValue<Vector2>().x;
            moveInput.z = context.ReadValue<Vector2>().y;

            //プレイ中の処理
            if (gameState == GameState.Play)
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
        sushiCount++;
        hp += healValue;
        if(hp > setMaxHp) hp = setMaxHp;
    }

    public void Damage()
    {
        hp -= damageValue;
        if (hp < 0) hp = 0;
    }

    public void StageChange()
    {

    }
}
