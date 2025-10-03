using Cysharp.Threading.Tasks;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

public enum GameState 
{
    Play,
    ItemSelect
}


public class GameManager : MonoBehaviour
{
    //インスタンス化
    public static GameManager Instance { get; private set; }

    [SerializeField] PlayerManager playerManager;

    //データの受け渡し用（カプセル化）
    public GameState gameState {  get; private set; }
    public Vector3 move {  get; private set; }

    public Vector3 uiMove { get; private set; }

    private Vector3 moveInput;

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
        gameState = GameState.Play;

        playerManager = FindFirstObjectByType<PlayerManager>();
    }
    void Update()
    {
       
    }

    public void OnEastButton(InputAction.CallbackContext context)
    {
        if(context.started)
        {
            playerManager.Jump();
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    { 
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

    }
}
