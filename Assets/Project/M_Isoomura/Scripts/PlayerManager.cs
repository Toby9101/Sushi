using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private RuntimeAnimatorController[] runtimeAnimatorControllers;
    [SerializeField] private GameObject playerObj;
    [SerializeField] private float moveSpeed = 5.0f;
    [SerializeField] private float jumpHeight = 10.0f;
    [SerializeField] private float jumpDuration = 1.0f;

    private Transform playerModelTransform;
    private Transform playerTransform;
    private Vector3 lookVec;
    private Vector3 move;
    private Vector3 jumpOffset;
    private Vector3 nowPos;
    private float jumpTime;
    private float height;
    private float deltaTime;
    private bool isJumping;

    void Start()
    {
        playerModelTransform = playerObj.transform;
        playerTransform = transform;
    }

    void Update()
    {
        deltaTime = Time.deltaTime;
        PlayerMove();
        playerTransform.Translate(move + jumpOffset);
    }

    private void PlayerMove()
    {
        move.x = GameManager.Instance.move.x * moveSpeed * deltaTime;
        move.z = GameManager.Instance.move.z * moveSpeed * deltaTime;

        //ÉWÉÉÉìÉvÇµÇƒÇ‡è„Çå¸Ç©Ç»Ç¢ÇÊÇ§Ç…Ç∑ÇÈÇΩÇﬂ
        lookVec = move;
        lookVec.y = 0;

        if (move.magnitude > 0.01f)
        {
            playerModelTransform.rotation = Quaternion.LookRotation(lookVec);
            animator.runtimeAnimatorController = runtimeAnimatorControllers[1];
        }
        else
        {
            animator.runtimeAnimatorController = runtimeAnimatorControllers[0];
        }     
        move = Vector3.zero;
    }

    public async UniTask PlayerJump()
    {
        if (isJumping) return;
        else isJumping = true;

        //è„è∏
        jumpTime = 0;
        while(jumpTime < 1.0f)
        {
            jumpTime += deltaTime / (jumpDuration * 0.5f);
            height = Mathf.Sin(jumpTime * 3.14f) * jumpHeight;
            jumpOffset.y = height;
            await UniTask.Yield();
        }

        //â∫ç~
        jumpTime = 0;
        while (jumpTime < 1.0f)
        {
            jumpTime += deltaTime / (jumpDuration * 0.5f);
            height = Mathf.Sin(jumpTime * 3.14f) * -jumpHeight;
            jumpOffset.y = height;
            await UniTask.Yield();
        }
        nowPos = playerTransform.position;
        nowPos.y = 0;
        playerTransform.position = nowPos;

        jumpOffset = Vector3.zero;
        isJumping = false;
    }
}
