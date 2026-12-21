using Cysharp.Threading.Tasks;
using UnityEngine;

public enum BGM
{
    Title,
    StageSelect,
    Stage,
    Goal,
}

public enum SE
{
    CountDown1,
    CountDown2,
    Explosion,
    Dead,
    JumpPad,
    Eat,
    SusiSoul,
    Goal,
    Ability,
    By1,
    By2,
    ItemSelect,
    ReStart,
}

public enum VOICE
{
    Dead,
    Clear1,
    Clear2,
    Damage,
    Eat,
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    private UIManager uiManager;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    public void AudioManagerSetUp()
    {
        uiManager = UIManager.Instance;
    }

    [SerializeField] private AudioSource audioSourceBGM;   //BGM用
    [SerializeField] private AudioSource[] audioSourcesSE; //同時に使用するSEの個数分AudioSourceをアタッチ
    public AudioSource audioSourceVoice; //キャラクターボイス用

    [SerializeField] private AudioClip[] bgmList;

    [SerializeField] private AudioClip[] seList;

    [SerializeField] private AudioClip[] voiceList;
    [SerializeField] private string[] voiceString;


    [SerializeField] private float bgmVolume;
    [SerializeField] private float seVolume;
    [SerializeField] private float voixceVolume;

    public void SetVolume()
    {
        audioSourceBGM.volume = bgmVolume * uiManager.bgmVal * 0.1f;
        targetVolume = bgmVolume * uiManager.bgmVal * 0.1f;
        for(int i = 0; i < audioSourcesSE.Length; i++)
        {
            audioSourcesSE[i].volume = seVolume * uiManager.seVal * 0.1f;
        }
        audioSourceVoice.volume = voixceVolume * uiManager.voiceVal * 0.1f;
    }

    #region ==BGM==

    private int bgmIndex;
    private float startVolume;
    private float targetVolume;
    private float t;

    public void PlayBGM(BGM bgm, float fadeTime = 1f)
    {
        PlayBGMInternalAsync(bgm, fadeTime).Forget(); 
    }

    public void StopBGM(float fadeTime = 1f)
    {
        StopBGMInternalAsync(fadeTime).Forget(); 
    }

    private async UniTask PlayBGMInternalAsync(BGM bgm, float fadeTime)
    {
        bgmIndex = (int)bgm;
        AudioClip clip = bgmList[bgmIndex];

        if (audioSourceBGM.clip == clip && audioSourceBGM.isPlaying)
            return;

        if (audioSourceBGM.isPlaying)
            await FadeOutBGM(fadeTime);

        audioSourceBGM.clip = clip;
        audioSourceBGM.Play();

        await FadeInBGM(fadeTime);
    }

    private async UniTask StopBGMInternalAsync(float fadeTime)
    {
        if (!audioSourceBGM.isPlaying)
            return;

        await FadeOutBGM(fadeTime);
        audioSourceBGM.Stop();
        audioSourceBGM.clip = null;
    }

    private async UniTask FadeOutBGM(float fadeTime)
    {
        startVolume = audioSourceBGM.volume;
        t = 0f;

        while (t < fadeTime)
        {
            t += Time.deltaTime;
            audioSourceBGM.volume = Mathf.Lerp(startVolume, 0f, t / fadeTime);
            await UniTask.Yield();
        }

        audioSourceBGM.volume = 0f;
    }

    private async UniTask FadeInBGM(float fadeTime)
    {
        t = 0f;
        //targetVolume = 1f;
        audioSourceBGM.volume = 0f;

        while (t < fadeTime)
        {
            t += Time.deltaTime;
            audioSourceBGM.volume = Mathf.Lerp(0f, targetVolume, t / fadeTime);
            await UniTask.Yield();
        }

        audioSourceBGM.volume = targetVolume;
    }

    #endregion


    #region ==SE==

    private int seIndex;
    public void PlaySE(SE se)
    {
        seIndex = (int)se;
        AudioClip clip = seList[seIndex];

        // 効果音再生数が最大でないとき再生を実行
        foreach (AudioSource audioSource in audioSourcesSE)
        {
            if (!audioSource.isPlaying)
            {
                audioSource.clip = clip;
                audioSource.Play();
                return;
            }
        }
    }

    #endregion


    #region ==Voice==

    private int voiceIndex;
    private int nowPlayingIndex = 0;
    private AudioClip clip;
    private int voiceNo;

    public void PlayVoice(VOICE voice)
    {
        voiceIndex = (int)voice;

        if (!audioSourceVoice.isPlaying || nowPlayingIndex > voiceIndex)
        {
            nowPlayingIndex = voiceIndex;
            //ダメージ
            if(voiceIndex == 3)
            {
                voiceNo = Random.Range(3, 5);
                clip = voiceList[voiceNo];
            }
            //寿司取得
            else if (voiceIndex == 4)
            {
                voiceNo = Random.Range(5, voiceList.Length);
                clip = voiceList[voiceNo];
            }
            //その他
            else
            {
                voiceNo = nowPlayingIndex;
                clip = voiceList[voiceNo];
            }

            uiManager.SetVoiceText(voiceString[voiceNo]);

            audioSourceVoice.clip = clip;
            audioSourceVoice.Play();
            return;
        }
    }
    #endregion
}