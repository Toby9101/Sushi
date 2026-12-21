using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.IO;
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
}

[System.Serializable]
public class StageNum
{
    public string stageName;
    public string stageNo;
    public string stageClearConditions;
    public int setMaxSushiCount = 20;
    public int releaseSushiSoulCount = 0;
}

public class SaveData
{
    public int sushiSoulCount;
    public int gariCount;
    public int selectItemNum = 0;
    public List<bool> isUnlockedItems = new List<bool>();
    public List<bool> isFirstSushiSoulGetStage = new List<bool>();
    public bool isUnlockedHelp = false;
}

public class OptionData
{
    public float BGMVolume = 10;
    public float SEVolume = 10;
    public float voiceVolume = 10;
    public float cameraSensitivityX = 10;
    public float cameraSensitivityY = 10;
}

public class GameManager : MonoBehaviour
{
    //インスタンス化
    public static GameManager Instance { get; private set; }
    private UIManager uiManager;
    private AudioManager audioManager;

    [SerializeField] private PlayerManager playerManager;
    [SerializeField] private CameraController cameraController;
    [Header("ゲーム内の各種設定")]
    [SerializeField] private float setMaxHp = 10.0f;
    [SerializeField] private float healValue = 5.0f;
    [SerializeField] private float damageValue = 1.0f;
    [SerializeField] private float damageSpeed = 2.0f;
    [SerializeField] private GameObject startTimeLine;
    [SerializeField] private GameObject gameSet;
    [SerializeField] private GameObject mainCameraObj;
    [SerializeField] private GameObject selectStageObj;
    [SerializeField] private GameObject playerObj;
    [SerializeField] private GameObject playerModel;

    [Header("0:main 1:clear 2:over")]
    [SerializeField] private GameObject[] cameraObj;
    public StageNum[] stageNum;
    //データの受け渡し用（カプセル化）
    public GameState gameState {  get; private set; }
    public Vector3 move {  get; private set; }
    public Vector3 cameraAngle { get; private set; }
    public Vector3 uiMove { get; private set; }
    public bool isCameraMove { get; private set; }
    public bool isPushCameraMove { get; private set; }
    public float hp {  get; private set; }
    public float maxHp { get; private set; }
    public float time { get; private set; }
    public int sushiCount { get; private set; }
    public int maxSushiCount { get; private set; }
    public int selectItemNum { get; private set; }
    public bool isUnlockedHelp { get; private set; }
    public bool isDead { get; private set; }
    public bool isPause {  get; private set; }
    public SaveData data { get; private set; }
    public OptionData optionData { get; private set; }
    public int sushiSoulCount { get; private set; }
    public int stageGariCount { get; private set; }                          
    public int gariCount { get; private set; }                                
    public bool isGamePad {  get; private set; }
    

    private Vector3 moveInput = Vector3.zero;
    private Vector3 cameraAngleInput = Vector3.zero;
    private Vector3 SelectDefPos = new Vector3(0, 0, -15);
    private float deltaTime;
    private float cameraMoveSensitivityX = 7;
    private float cameraMoveSensitivityY = 3;
    private float cameraMinSensitivityX = 70;
    private float cameraMinSensitivityY = 30;
    private bool isMove = false;

    private int nowStageNo;
    private string savePath => Application.persistentDataPath + "/gameData.json";
    private string optionSavePath => Application.persistentDataPath + "optionData.json";
    private string json;
   
    

    [SerializeField] private Vector3 timelinePos;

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
        //データのロード
        Load();
        OptionLoad();

        uiManager = UIManager.Instance;
        uiManager.UIManagerSetUp();

        audioManager = AudioManager.Instance;
        audioManager.AudioManagerSetUp();
        audioManager.SetVolume();

#if デバッグ
        Debug.Log(savePath);
        Debug.Log(optionSavePath);
#endif
        uiManager.FadeOut();
        playerManager = FindFirstObjectByType<PlayerManager>();
        StageChange(1);
        isPause = false;

        isPushCameraMove = false;


        uiManager.OpenStartPanel();
    }

    public void SetGameStateTitle()
    {
        gameState = GameState.Title;
    }

    private async void GameStageStart(int sushiNum)
    {
        startTimeLine.transform.position = gameSet.transform.position + timelinePos;
        audioManager.StopBGM();
        sushiNum -= 2;
        isDead = false;
        SetGameStateWait();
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

        await UniTask.Yield();

        await StartTimeLine();
        await uiManager.StartCountDown();
        gameState = GameState.Play;
        audioManager.PlayBGM(BGM.Stage);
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
        if(Gamepad.current == null) isGamePad = false;
        else isGamePad = true;

        deltaTime = Time.deltaTime;

        //タイトルでのUIの挙動
        if (gameState == GameState.Title)
        {
            uiManager.TitleUIUpdate();
        }
        //ポーズ画面でのUIの挙動
        else if (isPause)
        {
            uiManager.PausePanelUIUpdate();
        }
        //ゲーム開始後のUI、プレイヤーの挙動
        else if (gameState == GameState.Play)
        {
            GamePlay();
        }
        //ショップでの挙動
        else if (gameState == GameState.ItemSelect)
        {
            uiManager.ItemSelectActtion();
        }
    }

    private void GamePlay()
    {
        hp -= deltaTime * damageSpeed;
        time += deltaTime;
        uiManager.GamePlayUIUpdate();
        //死亡
        if (hp <= 0)
        {
            if (data.isUnlockedHelp)
            {
                data.isUnlockedHelp = false;
                hp = setMaxHp;
                Save();
                audioManager.PlaySE(SE.ReStart);
                playerManager.ReStart();
                return;
            }
            GameOver();
        }
    }

    public void SetGameStateWait()
    {
        gameState = GameState.Wait;
        InputReset();
    }

    private void InputReset()
    {
        //以前の入力値を初期化
        move = Vector3.zero;
        cameraAngle = Vector3.zero;
        cameraAngleInput = Vector3.zero;
    }

    public async void OnEastButton(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            if (gameState != GameState.Wait && (gameState == GameState.Title || gameState == GameState.ItemSelect || isPause))
            {
                uiManager.Select();
            }
            else if(gameState == GameState.ItemSelect)
            {
                //ここにショップでの選択処理
            }
            else if (gameState != GameState.Wait)
            {
                await playerManager.Jump();
            }
        }
        
    }

    public void OnPauseButton(InputAction.CallbackContext context)
    {
        if (context.performed && gameState != GameState.Title && gameState != GameState.Wait && gameState != GameState.ItemSelect)
        {
            isPause = !isPause;

            if (isPause)
            {
                Time.timeScale = 0;
                uiManager.OpenPausePanel();
            }
            else
            {
                uiManager.PauseQuitOnClick();
            }
        }
    }

    public void OnRestartButton(InputAction.CallbackContext context)
    {
        if (context.performed && gameState != GameState.Title && gameState != GameState.Wait && gameState != GameState.ItemSelect)
        {
            uiManager.CloseGamePlayPanel();
            playerObj.transform.position = Vector3.zero;
            playerModel.transform.rotation = Quaternion.Euler(0, 0, 0);
            move = Vector3.zero;

            hp = setMaxHp; 
            sushiCount = 0;
            StageReLoad();
        }
    }

    public void ExitPause()
    {
        uiManager.ClosePausePanel();
        isPause = false;
        Time.timeScale = 1;
    }

    public void OpenShop()
    {
        uiManager.CloseStageSelectPanel();
        uiManager.OpenShopPanel();
        gameState = GameState.ItemSelect;
        InputReset();
    }

    public void ExitShop()
    {
        gameState = GameState.StageSelect;
        uiManager.OpenStageSelectPanel();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (gameState == GameState.Wait) return;
        if(context.started)
        {
            isMove = true;
        }
        else if (context.canceled)
        {
            isMove = false;
            move = Vector3.zero;
            uiMove = Vector3.zero;
        }
        if(isMove)
        {
            moveInput.x = context.ReadValue<Vector2>().x;
            moveInput.z = context.ReadValue<Vector2>().y;

            //プレイ中の処理
            if ((gameState == GameState.Play || gameState == GameState.StageSelect) && !isPause)
            {
                move = moveInput;
                if(!isCameraMove) cameraController.AutoCamera(move.x);
            }
            //アイテム選択中の処理
            else
            {
                uiMove = moveInput;
            }
        }
    }
    
    public void OnCameraMove(InputAction.CallbackContext context)
    {
        if (gameState != GameState.Wait && gameState != GameState.ItemSelect)
        {
            cameraAngleInput.x = context.ReadValue<Vector2>().x;
            cameraAngleInput.y = context.ReadValue<Vector2>().y;
            cameraAngle = cameraAngleInput;
            if (context.performed)
            {
                isCameraMove = true;
                isPushCameraMove = true;
            }
            else
            {
                isCameraMove = false;
            }
        }
    }

    public void OnCameraMoveReset(InputAction.CallbackContext context)
    {
        if (gameState != GameState.Wait && gameState != GameState.ItemSelect)
        {
            if(context.performed)
            {
                isPushCameraMove = false;
                cameraController.RemoveCamera();
            }   
        }
    }

    public void SushiCountUp()
    {
        audioManager.PlaySE(SE.Eat);
        audioManager.PlayVoice(VOICE.Eat);
        sushiCount++;
        stageGariCount += 5;
        hp += healValue;

        //ゲームクリア時の判定
        if (maxSushiCount <= sushiCount) GameClear();

        //hpの回復
        if (hp > setMaxHp) hp = setMaxHp;
    }

    public void Damage()
    {
        audioManager.PlaySE(SE.Explosion);
        audioManager.PlayVoice(VOICE.Damage);
        hp -= damageValue;
        if (hp < 0) hp = 0;
    }

    private void GameOver()
    {
        isDead = true;
        playerManager.Dead();
        gameState = GameState.Wait;
        move = Vector3.zero;

        //メインのカメラからゲームオーバー後のカメラにアングル変更
        cameraObj[0].SetActive(false);
        cameraObj[2].SetActive(true);
        SetGameStateWait();
        audioManager.StopBGM(0.5f);
        uiManager.GameOverUI();
    }

    private void GameClear()
    {
        audioManager.PlaySE(SE.Goal);
        audioManager.PlayVoice(VOICE.Clear1);
        SetGameStateWait();
        gariCount += stageGariCount;
        data.gariCount = gariCount;
        Save();
        gariCount = 0;
        //メインのカメラからゲームクリア後のカメラにアングル変更
        cameraObj[0].SetActive(false);
        cameraObj[1].SetActive(true);

        uiManager.GameClearUI();
    }

    //寿司ソウルゲット
    public void SushiSoulUp()
    {
        if (data.isFirstSushiSoulGetStage[playerManager.stageNo]) //初めてのステージなら寿司ソウル獲得
        {
            sushiSoulCount++;
            data.sushiSoulCount = sushiSoulCount;
            data.isFirstSushiSoulGetStage[playerManager.stageNo] = false;      
            audioManager.PlaySE(SE.SusiSoul);
            Save();
        }
    }

    public void SelectItem(int selectItemNum)
    {
        data.selectItemNum = selectItemNum;
        Save();
    }

    public bool ItemBuy(int selectItemNum,int selectItemGari)
    {
        if(selectItemGari <= data.gariCount)
        {
            data.gariCount -= selectItemGari;
            data.isUnlockedItems[selectItemNum - 1] = true;
            Save();
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool ItemBuy(int selectItemGari)
    {
        if(selectItemGari <= data.gariCount)
        {
            data.gariCount -= selectItemGari;
            data.isUnlockedHelp = true;
            Save();
            return true;
        }
        else
        {
            return false;
        }
    }

    public void cameraOptionSave()
    {
        optionData.cameraSensitivityX = cameraMinSensitivityX + uiManager.cameraXVal * cameraMoveSensitivityX;
        optionData.cameraSensitivityY = cameraMinSensitivityY + uiManager.cameraYVal * cameraMoveSensitivityY;
        OptionSave();
        cameraController.CameraSensitivity();
    }

    public void AudioOptionSave()
    {
        optionData.BGMVolume = uiManager.bgmVal;
        optionData.SEVolume = uiManager.seVal;
        optionData.voiceVolume = uiManager.voiceVal;
        OptionSave();
    }
    
    #region ===SceneManager===
    public async void StageChange(int sceneNo)
    {
        if (stageNum[playerManager.stageNo].releaseSushiSoulCount > data.sushiSoulCount) return;
        uiManager.FadeOut();
        gameState = GameState.Wait;
        selectStageObj.SetActive(false);

        SceneManager.LoadScene(sceneNo, LoadSceneMode.Additive);

        //ゲームプレイステージ
        if(sceneNo >= 2)
        {
            GameStageStart(sceneNo);
            nowStageNo = sceneNo;
            await uiManager.FadeIn();
        }
        else
        {
            if(nowStageNo != 0) await SceneManager.UnloadSceneAsync(nowStageNo);
            nowStageNo = sceneNo;
            playerObj.SetActive(false);
            mainCameraObj.SetActive(false);
            await uiManager.FadeIn();
        }
    }

    public async void SelectStageActive()
    {
        isDead = false;

        //カメラをメインに戻す
        cameraObj[0].SetActive(true);
        cameraObj[1].SetActive(false);
        cameraObj[2].SetActive(false);
        
        playerObj.transform.position = SelectDefPos;
        playerModel.transform.rotation = Quaternion.Euler(0, 0, 0);

        selectStageObj.SetActive(true);
        playerObj.SetActive(true);
        mainCameraObj.SetActive(true);
        uiManager.OpenStageSelectPanel();
        audioManager.PlayBGM(BGM.StageSelect);

        await SceneManager.UnloadSceneAsync(nowStageNo);
        nowStageNo = 0;
        await uiManager.FadeIn();
        gameState = GameState.StageSelect;
    }

    public async void StageReLoad()
    {
        await SceneManager.UnloadSceneAsync(nowStageNo);
        SceneManager.LoadScene(nowStageNo, LoadSceneMode.Additive);
        GameStageStart(nowStageNo);

        //カメラをメインに戻す
        cameraObj[0].SetActive(true);
        cameraObj[1].SetActive(false);
        cameraObj[2].SetActive(false);
        await uiManager.FadeIn();
    }
    #endregion

    #region セーブやロードなど
    //セーブ
    public void Save()
    {
        json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
#if デバッグ
        Debug.Log("セーブ完了: " + savePath);
#endif
    }

    public void OptionSave()
    {
        json = JsonUtility.ToJson(optionData, true);
        File.WriteAllText(optionSavePath, json);
    }

    //ゲームデータをリセットする
    public void DataReset()
    {
        data = new SaveData();
        data.sushiSoulCount = 0;
        data.sushiSoulCount = 0;
        data.selectItemNum  = 0;
        for (int i = 0; i < 4; i++)
        {
            data.isUnlockedItems.Add(false);
        }
        for(int i = 0;i < 3; i++)
        {
            data.isFirstSushiSoulGetStage.Add(true);
        }
        isUnlockedHelp = false;
        Save();
    }

    public void OptionDataReset()
    {
        optionData = new OptionData();
        optionData.BGMVolume = 10;
        optionData.SEVolume = 10;
        optionData.voiceVolume = 10;
        optionData.cameraSensitivityX = 10;
        optionData.cameraSensitivityY = 10;
        OptionSave();
    }

    public void Load()
    {
        if (File.Exists(savePath))
        {
            json = File.ReadAllText(savePath);
            data = JsonUtility.FromJson<SaveData>(json);
            sushiCount = data.sushiSoulCount;
            sushiSoulCount = data.sushiSoulCount;
            selectItemNum = data.selectItemNum;
            isUnlockedHelp = data.isUnlockedHelp;
            
#if デバッグ
            Debug.Log("ロード成功: コイン=" + data.coinCount);
#endif
        }
        else
        {
#if デバッグ
            Debug.Log("セーブデータが見つかりません");
#endif
            DataReset();
        }
    }

    public void OptionLoad()
    {
        if (File.Exists(optionSavePath))
        {
            json = File.ReadAllText(optionSavePath);
            optionData = JsonUtility.FromJson<OptionData>(json);
        }
        else
        {
            OptionDataReset();  
        }
    }
    #endregion
}
