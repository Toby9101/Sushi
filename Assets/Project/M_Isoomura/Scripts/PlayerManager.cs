using System;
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

    private int Mask;
    private Rigidbody rb;
    private Vector3 moveDirection;
    private Vector3 camForward;
    private Vector3 camRight;
    private Vector3 downVec;
    private RaycastHit hit;
    private float downLength = 5.0f;
    private Transform playerTransform;  
    private GameManager gameManager;
    private bool isJump = false;
    
    private void Start()
    {
        Mask = LayerMask.GetMask("Stage");
        downVec = new Vector3(0,-1,0);
        rb = GetComponent<Rigidbody>();
        playerTransform = playerModel.transform;
        gameManager = GameManager.Instance;
    }

    private void FixedUpdate()
    {
        Move();
        GroundCheck();
    }

    private void GroundCheck()
    {
        if (Physics.Raycast(playerTransform.up, downVec, downLength, Mask)){
            isJump = false;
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
        if (collision.gameObject.CompareTag("Sushi"))
        {
            gameManager.SushiCountUp();
        }
        else if (collision.gameObject.CompareTag("Wasabi"))
        {
            gameManager.Damage();
        }
    }
}
