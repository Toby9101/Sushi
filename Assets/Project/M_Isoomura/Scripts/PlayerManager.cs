using Cysharp.Threading.Tasks;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Windows;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5.0f;
    [SerializeField] private float jumpPower = 10.0f;
    [SerializeField] private GameObject playerModel;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private RuntimeAnimatorController[] runtimeAnimatorController;
    [SerializeField] private Animator animator;
    [SerializeField] private CameraController cameraController;

    private Rigidbody rb;
    private Vector3 moveDirection;
    private Vector3 camForward;
    private Vector3 camRight;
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
        //moveDirection = playerTransform.forward * gameManager.move.z + playerTransform.right * gameManager.move.x;
        camForward = cameraTransform.forward;
        camRight = cameraTransform.right;
        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();

        //移動
        moveDirection.Normalize();
        moveDirection = (camForward * gameManager.move.z + camRight * gameManager.move.x).normalized * moveSpeed;
        rb.linearVelocity = new Vector3(moveDirection.x,rb.linearVelocity.y,moveDirection.z);

        if (gameManager.move.magnitude != 0)
        {
            //走ってる
            animator.runtimeAnimatorController = runtimeAnimatorController[1];
            //向きの変更
            //playerTransform.rotation = Quaternion.LookRotation(moveDirection);
            playerTransform.rotation = Quaternion.Euler(0, cameraController._parameter.angles.y, 0);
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
