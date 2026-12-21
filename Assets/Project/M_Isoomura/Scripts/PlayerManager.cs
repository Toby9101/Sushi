using System;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;


public partial class PlayerManager : MonoBehaviour
{
    [Header("プレイヤーの設定")]
    [SerializeField] private float moveSpeed = 5.0f;
    [SerializeField] private float jumpPower = 10.0f;
    [SerializeField] private float diveSpeed = 10.0f;
    [SerializeField] private float dashSpeed = 20.0f;
    [SerializeField] private GameObject playerModel;
    [SerializeField] private Transform cameraTransform;
    /// <summary>
    /// [0] : Idle 
    /// [1] : Run 
    /// [2] : JumpStart 
    /// [3] : Jumping 
    /// [4] : JumpEnd 
    /// [5] : Fall 
    /// [6] : Die 
    /// </summary>
    [SerializeField] private String[] animatorLayerName;
    [SerializeField] private Animator animator;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private float downLength = 1.0f;
    [SerializeField] private LayerMask Mask;

    [Header("0:寿司取得 1:ワサビ取得 2:アビリティ 3:死亡 4:リスタート")]
    [SerializeField] private GameObject[] effects;
    private List<Transform> effectTransform = new List<Transform>();


    private static StateNormal stateNormal = new StateNormal();
    private static StateFall stateFall = new StateFall();
    private static StateDash stateDash = new StateDash();
    private static StateDive stateDive = new StateDive(); 
    private PlayerStateBase currentState;
    private Ray playerRay;
    private Rigidbody rb;
    private Vector3 camForward;
    private Vector3 camRight;
    private Vector3 upPosition = new Vector3(0,1,0);
    private RaycastHit hit;
    private UIManager uiManager;
    private AnimatorStateInfo info;
   
    
    private Transform playerTransform;  
    private GameManager gameManager;
    private bool isGround = true;
    private bool isItemUse = false;
    private bool isJump = false;
    private bool isLanding = false;
    private bool isFall = false;

    public int stageNo { get; private set; }
    public Vector3 moveDirection { get; private set; }

    private void Start()
    {
        Mask = LayerMask.GetMask("Stage");
        playerRay.direction = Vector3.down;
        rb = GetComponent<Rigidbody>();
        playerTransform = playerModel.transform;
        gameManager = GameManager.Instance;
        uiManager = UIManager.Instance; 
        stageNo = 0;
        for(int i = 0;i < effects.Length;i++)
        {
            effectTransform.Add(effects[i].transform);
        }

        //初期ステート設定
        currentState = stateNormal;
        currentState.OnEnter(this, null);
    }

    private void FixedUpdate()
    {
        currentState.OnUpDate(this);
        GroundCheck();
        if (!gameManager.isDead)
        {
            Move();

            //ジャンプアニメーションの終了を検知
            if (isJump) AnimationEndChange(2, 3);

            //着地アニメーションの終了を検知
            if (isLanding) isLanding = AnimationEndChange(4, 0);

            //建物から落下した際のアニメーション終了を検知
            if (isFall) AnimationEndChange(5, 3);
            
        }
    }

    private bool AnimationEndChange(int beforeAnimNum , int nextAnimNum)
    {
        info = animator.GetCurrentAnimatorStateInfo(0);
        if (info.IsName(animatorLayerName[beforeAnimNum]) && info.normalizedTime >= 1.0f)
        {
            PlayAnimation(nextAnimNum);
            //再生が終了されたらfalseを返す
            return false;
        }
        else
        {
            //まだ再生中ということ
            return true;
        }
        
    }

    private void ChangeState(PlayerStateBase nextState)
    {
        currentState.OnExit(this, nextState);
        nextState.OnEnter(this, currentState);
        currentState = nextState;
    }

    private void Normal()
    {
        isItemUse = false;
        //もし地面についていないんだったら
        if (!isGround)
        {
            ChangeState(stateFall);
        }
    }

    private void Fall()
    {
        if(isGround)
        {
            //跳ねるの防止
            rb.linearVelocity = Vector3.zero;
            ChangeState(stateNormal);
        }
    }

    public async void Dead()
    {
        //死亡アニメーション
        PlayAnimation(6);

        rb.linearVelocity = Vector3.zero;

        //エフェクト再生
        effectTransform[3].position = playerTransform.position;
        effects[3].SetActive(true);
        await UniTask.Delay(TimeSpan.FromSeconds(4.0f));
        effects[3].SetActive(false);
    }

    public async void ReStart()
    {
        effectTransform[4].position = playerTransform.position;
        effects[4].SetActive(true);
        await UniTask.Delay(TimeSpan.FromSeconds(2.0f));
        effects[4].SetActive(false);
    }

    private void GroundCheck()
    {
        if (gameManager.isDead) return;

        playerRay.origin = playerTransform.position + upPosition;

        bool wasGround = isGround;

        isGround = Physics.Raycast(playerRay, out hit, downLength, Mask);
        //地面についているかどうか
        if (!wasGround && isGround)
        {
            Vector3 velocity = rb.linearVelocity;
            velocity.y = 0;
            rb.linearVelocity = velocity;
            //着地したときは着地のアニメーションを流す
            if(isJump || isFall)
            {
                PlayAnimation(4);
                isJump = false;
                isFall = false;
                isLanding = true;
            }

            ChangeState(stateNormal);
#if デバッグ
            Debug.DrawRay(playerTransform.position, playerRay.direction, Color.red, downLength);
#endif
        }

        //落下開始アニメーション
        if(!isGround && !isJump && !isFall)
        {
            PlayAnimation(5);
            isFall = true;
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

        //移動方向(カメラ基準)
        moveDirection = (camForward * gameManager.move.z + camRight * gameManager.move.x).normalized * moveSpeed;

        //プレイヤーの移動に合わせてカメラの向きを変更
        rb.linearVelocity = new Vector3(moveDirection.x, rb.linearVelocity.y, moveDirection.z);

        //アニメーションによる位置ずれの修正
        playerTransform.position = rb.position;

        if (gameManager.move.magnitude > 0.001f)
        {
            if (currentState == stateNormal && !isJump)
            {
                //走ってる
                PlayAnimation(1);
                isLanding = false;
            }

            //向きの変更
            playerTransform.rotation = Quaternion.LookRotation(moveDirection);
        }
        else
        {
            if (currentState == stateNormal && !isJump && !isLanding)
            {
                //アイドル状態
                PlayAnimation(0);
            }
        }
    }

    public async UniTask Jump()
    {
        //空中で押された場合
        if (!isGround && !isItemUse)
        {
            isItemUse = true;
            switch(gameManager.data.selectItemNum)
            {
                case 0:
                    break;
                case 1:
                    ChangeState(stateDive);
                    break;
                case 2:
                    ChangeState(stateDash);
                    break;
            }
        }
        //もし地面についていたら
        else if(isGround)
        {
            //瞬間的に上に力を与えてジャンプ
            isJump = true;
            rb.AddForce(playerTransform.up * jumpPower, ForceMode.Impulse);
            PlayAnimation(2);

            await UniTask.Delay(TimeSpan.FromSeconds(1.0f));
            ChangeState(stateFall);
        }
            
    }

    private async void Dash()
    {
        //瞬間的に前に力を与えてダッシュ
        rb.AddForce(playerTransform.forward * dashSpeed, ForceMode.Impulse);

        //エフェクト再生
        effects[2].SetActive(true);
        effectTransform[2].position = playerTransform.position;
        await UniTask.Delay(TimeSpan.FromSeconds(0.5f));
        effects[2].SetActive(false);
    }

    private async void Dive()
    {
        //瞬間的に下に力を与えてダイブ
        rb.AddForce(-playerTransform.up * diveSpeed, ForceMode.Impulse);
        ChangeState(stateFall);

        //エフェクト再生
        effects[2].SetActive(true);
        effectTransform[2].position = playerTransform.position;
        await UniTask.Delay(TimeSpan.FromSeconds(0.5f));
        effects[2].SetActive(false);
    }

    private async void OnTriggerEnter(Collider collision)
    {
        if (gameManager.isDead) return;
        //寿司ゲット
        if (collision.gameObject.CompareTag("Sushi"))
        {
            gameManager.SushiCountUp();
            Destroy(collision.gameObject);
            effectTransform[0].position = playerTransform.position;
            effects[0].SetActive(true);
            await UniTask.Delay(TimeSpan.FromSeconds(0.5f));
            effects[0].SetActive(false);
        }
        //ダメージを受ける
        else if (collision.gameObject.CompareTag("Wasabi"))
        {
            gameManager.Damage();
            Destroy(collision.gameObject);

            //爆破エフェクト再生
            if (gameManager.hp <= 0) return;
            effectTransform[1].position = playerTransform.position;
            effects[1].SetActive(true);
            await UniTask.Delay(TimeSpan.FromSeconds(0.5f));
            effects[1].SetActive(false);
        }
        //ステージ名表示
        else if (collision.gameObject.CompareTag("GateName1"))
        {
            stageNo = 0;
            uiManager.OnStageName(gameManager.stageNum[stageNo]);
        }
        //ステージ名表示
        else if (collision.gameObject.CompareTag("GateName2"))
        {
            stageNo = 1;
            uiManager.OnStageName(gameManager.stageNum[stageNo]);
        }
        //ステージ名表示
        else if (collision.gameObject.CompareTag("GateName3"))
        {
            stageNo = 2;
            uiManager.OnStageName(gameManager.stageNum[stageNo]);
        }
        //ステージ切り替え
        else if (collision.gameObject.CompareTag("Gate1"))
        {
            gameManager.StageChange(stageNo+2);
        }
        else if (collision.gameObject.CompareTag("Shop"))
        {
            gameManager.OpenShop();
        }
    }

    private void OnTriggerExit(Collider collision)
    {
        //ステージ名非表示
        if (collision.gameObject.CompareTag("GateName1"))
        {
            uiManager.ExitStageName();
        }
        //ステージ名非表示
        else if (collision.gameObject.CompareTag("GateName2"))
        {
            uiManager.ExitStageName();
        }
        //ステージ名非表示
        else if (collision.gameObject.CompareTag("GateName3"))
        {
            uiManager.ExitStageName();
        }
    }
    private void PlayAnimation(int index)
    {
        info =　animator.GetCurrentAnimatorStateInfo(0);

        if (!info.IsName(animatorLayerName[index]))
        {
            animator.Play(animatorLayerName[index]);
        }
    }

}
