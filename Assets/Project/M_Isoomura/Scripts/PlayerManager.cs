using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5.0f;
    [SerializeField] private float jumpPower = 10.0f;
    [SerializeField] private GameObject playerModel;
    [SerializeField] private RuntimeAnimatorController[] runtimeAnimatorController;
    [SerializeField] private Animator animator;

    private Rigidbody rb;
    private Vector3 moveVelocity;
    private Vector3 moveDirection;
    private Transform playerTransform;
    private GameManager gameManager;
    private bool isJump = false;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerTransform = playerModel.transform;
        gameManager = GameManager.Instance;
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        //入力値の取得
        moveDirection.x = gameManager.move.x;
        moveDirection.z = gameManager.move.z;

        //移動
        moveDirection.Normalize();
        moveVelocity = moveDirection * moveSpeed;
        rb.linearVelocity = new Vector3(moveVelocity.x,rb.linearVelocity.y,moveVelocity.z);

        if (gameManager.move.magnitude != 0)
        {
            //走ってる
            animator.runtimeAnimatorController = runtimeAnimatorController[1];
            //向きの変更
            playerTransform.rotation = Quaternion.LookRotation(moveDirection);
        }
        else
        {
            //アイドル状態
            animator.runtimeAnimatorController = runtimeAnimatorController[0];
        }
    }

    public void Jump()
    {
        if (isJump) return;
        else
        {
            rb.AddForce(playerTransform.up * jumpPower, ForceMode.Impulse);
            isJump = true;
        }
            
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(isJump && collision.gameObject.CompareTag("Ground"))
        {
            isJump = false;
        }
    }
}
