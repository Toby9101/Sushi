using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5.0f;
    [SerializeField] private float jumpPower = 10.0f;
    [SerializeField] private GameObject playerModel;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private RuntimeAnimatorController[] runtimeAnimatorController;
    [SerializeField] private Animator animator;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private float downLength = 1.0f;

    private int Mask;
    private Rigidbody rb;
    private Vector3 moveDirection;
    private Vector3 camForward;
    private Vector3 camRight;
    private Vector3 downVec;
    private RaycastHit hit;
    
    private Transform playerTransform;  
    private GameManager gameManager;
    private bool isJump = false;
    private bool isStartJump = false;
    
    private void Start()
    {
        Mask = LayerMask.GetMask("Stage");
        downVec = new Vector3(0,-1,0);
        rb = GetComponent<Rigidbody>();
        playerTransform = playerModel.transform;
        gameManager = GameManager.Instance;
    }

    private async void FixedUpdate()
    {
        Move();
        if (!isJump)
        {
            await GroundCheck();
        }    
    }

    private async UniTask GroundCheck()
    {
        if (Physics.Raycast(playerTransform.position, downVec, downLength, Mask)){
            isJump = false;
            if (isStartJump)
            {
                animator.runtimeAnimatorController = runtimeAnimatorController[3];
                //アニメーションの再生が終わるまで待機
                await UniTask.Delay(TimeSpan.FromSeconds(0.15f));
                isStartJump = false;
            }            
            Debug.DrawRay(playerTransform.position, downVec, Color.red, downLength);
        }
    }

    private void Move()
    {
        //入力値の取得
        camForward = cameraTransform.forward;
        camRight = cameraTransform.right;
        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();

        //移動
        moveDirection.Normalize();
        moveDirection = (camForward * gameManager.move.z + camRight * gameManager.move.x).normalized * moveSpeed;
        rb.linearVelocity = new Vector3(moveDirection.x, rb.linearVelocity.y, moveDirection.z);

        //アニメーションによる位置ずれの修正
        playerTransform.position = rb.position;

        if (gameManager.move.magnitude != 0)
        {
            if (!isStartJump)
            {
                //走ってる
                animator.runtimeAnimatorController = runtimeAnimatorController[1];
            }

            //向きの変更
            playerTransform.rotation = Quaternion.LookRotation(moveDirection);
        }
        else
        {
            if (!isStartJump)
            {
                //アイドル状態
                animator.runtimeAnimatorController = runtimeAnimatorController[0];
            }
        }
    }

    public async UniTask Jump()
    {
        if (isStartJump) return;
        else
        {
            rb.AddForce(playerTransform.up * jumpPower, ForceMode.Impulse);
            animator.SetBool("isJump",false);
            isStartJump = true;
            isJump = true;
            animator.runtimeAnimatorController = runtimeAnimatorController[2];
            await UniTask.Delay(TimeSpan.FromSeconds(0.1f));
            isJump = false;
        }
            
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Sushi"))
        {
            gameManager.SushiCountUp();
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.CompareTag("Wasabi"))
        {
            gameManager.Damage();
            Destroy(collision.gameObject);
        }
    }
}
