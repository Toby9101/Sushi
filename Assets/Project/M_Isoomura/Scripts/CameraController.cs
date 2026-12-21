using UnityEngine;

public class CameraController : MonoBehaviour
{
    #region 他クラスなど
    [System.Serializable]
    public class Parameter
    {
        [Header("カメラのデフォルトの位置")]
        public Transform trackTarget;
        public Vector3 position;
        public Vector3 angles = new Vector3(10f, 0f, 0f);
        public float distance = 7f;
        public float fieldOfView = 45f;
        public Vector3 offsetPosition = new Vector3(0f, 1f, 0f);
        public Vector3 offsetAngles;

        [Header("カメラの上下の可動域")]
        public float aboveAngle = 40.0f;
        public float underAngle = -20.0f;

        [Header("カメラ最下部のアングル")]
        public float maxUnderAngle = -20.0f;
        public float maxUnderDistance = 3.0f;

        [Header("カメラのアングルのスピード")]
        public float angleSpeedWidth = 40.0f;
        public float angleSpeedHeight = 5.0f;
        public float angleSpeedZoom = 10.0f;

        [Header("自動で動くカメラのX軸の範囲")]
        public float autoCameraMoveRange = 0.5f;
    }

    private enum CameraState
    {
        UpCantMove,
        CanMove,
        DownCanMove,
        DownCantMove
    }

    #endregion
    [SerializeField]
    private Transform _parent;

    [SerializeField]
    private Transform _child;

    [SerializeField]
    private Camera _camera;

    [Header("カメラのパラメーター")]
    public Parameter _parameter;

    public Vector3 camForward {private set; get; }
    public Vector3 camRight {private set; get; }
    #region 変数
    private RaycastHit hit;
    private int Mask;
    private Vector3 childPos = Vector3.zero;
    private Vector3 defOffsetPos;
    private Transform cameraTransform;
    private float defDistance;
    private float originDistance;
    private float errorRange = 0.1f;
    private float cameraRadius = 0.3f;
    private float _deltaTime;
    private bool isCameraMove;
    private CameraState cameraState = CameraState.CanMove;
    private GameManager gameManager;
    private Vector3 _currentVelocity = Vector3.zero;
    private float targetYaw;
    private float defTargetYaw;
    private float yawVelocity;
    private bool isPushCameraMove;
    #endregion
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        defDistance = _parameter.distance;
        originDistance = defDistance;
        cameraTransform = _camera.transform;
        defOffsetPos = _parameter.offsetPosition;
        targetYaw = _parameter.angles.y;
        defTargetYaw = targetYaw;
        //player以外のレイヤーを取得
        Mask = LayerMask.GetMask("Stage");
        if (GameManager.Instance != null)
        {
            gameManager = GameManager.Instance;
        }
    }

    // 被写体などの移動更新が済んだ後にカメラを更新したいので、LateUpdateを使う
    private void LateUpdate()
    {
        _deltaTime = Time.deltaTime;
        
        if(Application.isPlaying)
        {
            //カメラが障害物に阻まれていないかどうか
            ObstacleCheck();
        }
      
        if (_parameter.trackTarget != null)
        {
            // 被写体がTransformで指定されている場合、positionパラメータに座標を上書き
            _parameter.position = _parameter.trackTarget.position;
        }

        if (gameManager != null)
        {
            isCameraMove = gameManager.isCameraMove;
            if (isCameraMove)
            {
                CameraMoveUpDown();
                _parameter.angles.y += gameManager.cameraAngle.x * _parameter.angleSpeedWidth * _deltaTime;
            }
        }

        ParameterSet();

        //オートで動くカメラ
        isPushCameraMove = gameManager.isPushCameraMove;
        if(isPushCameraMove == false)
        {
            _parameter.angles.y = Mathf.SmoothDampAngle(
                _parameter.angles.y,
                targetYaw,
                ref yawVelocity,
                0.5f);
        }
       
    }

    private void ObstacleCheck()
    {
        //カメラが障害物にめり込んでいないかどうかチェック
        if (Physics.CheckSphere(cameraTransform.position, cameraRadius, Mask))
        {
            _parameter.distance -= _deltaTime * _parameter.angleSpeedZoom;
            //cameraTransform.position = Vector3.Lerp(cameraTransform.position, _parameter.trackTarget.position, 1);
        }
        //カメラのがくがく防止
        else if (Physics.CheckSphere(cameraTransform.position, cameraRadius * 1.5f, Mask))
        {
            defDistance = _parameter.distance;
            //cameraTransform.position = Vector3.Lerp(cameraTransform.position, _parameter.trackTarget.position, 1);
        }
        //障害物などで阻まれていなければ
        else
        {
            defDistance = originDistance;
            if (_parameter.distance > defDistance + errorRange)
            {
                _parameter.distance -= _deltaTime * _parameter.angleSpeedZoom;
            }
            else if (_parameter.distance < defDistance - errorRange)
            {
                _parameter.distance += _deltaTime * _parameter.angleSpeedZoom;
            }
            //cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, defOffsetPos, 1);
        }
    }

    private void ParameterSet()
    {
        // パラメータを各種オブジェクトに反映
        _parent.position = _parameter.position;
        _parent.eulerAngles = _parameter.angles;

        childPos = _child.localPosition;
        childPos.z = -_parameter.distance;
        _child.localPosition = childPos;

        _camera.fieldOfView = _parameter.fieldOfView;
        cameraTransform.localPosition = _parameter.offsetPosition;
        cameraTransform.localEulerAngles = _parameter.offsetAngles;
    }

    //カメラの上限下限をここで制限
    private void CameraMoveUpDown()
    {
        if (cameraState == CameraState.UpCantMove && gameManager.cameraAngle.y < 0)
        {
            //カメラのアングル上限で下への入力を検知したらカメラが再び動かせるようにする

            _parameter.angles.x = _parameter.underAngle;
            cameraState = CameraState.CanMove;
        }
        else if (cameraState == CameraState.DownCantMove && gameManager.cameraAngle.y > 0)
        {
            //カメラのアングル下限で上への入力を検知したらカメラが再び動かせるようにする

            _parameter.angles.x = _parameter.aboveAngle;
            cameraState = CameraState.CanMove;
        }

        //underAngleより下に行こうとすると
        if (_parameter.underAngle > _parameter.angles.x)
        {
            cameraState = CameraState.UpCantMove;
        }
        //aboveAngleより上に行こうとすると
        else if (_parameter.angles.x > _parameter.aboveAngle)
        {
            cameraState = CameraState.DownCantMove;
        }
        //入力値をアングルに加算していく
        else if (cameraState == CameraState.CanMove)
        {
            _parameter.angles.x -= gameManager.cameraAngle.y * _parameter.angleSpeedHeight * _deltaTime;
        }
    }

    public void CameraSensitivity()
    {
        _parameter.angleSpeedWidth = gameManager.optionData.cameraSensitivityX;
        _parameter.angleSpeedHeight = gameManager.optionData.cameraSensitivityY;
    }

    public void AutoCamera(float moveDir)
    {
        targetYaw = _parameter.angles.y + moveDir * 45f;
    }

    public void RemoveCamera()
    {
        targetYaw = _parameter.trackTarget.eulerAngles.y;
    }
}
