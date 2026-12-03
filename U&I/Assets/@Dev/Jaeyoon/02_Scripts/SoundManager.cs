
using System.Collections.Generic;
using sung_wook.Utils;
using UnityEngine;
using UnityEngine.Audio;

public enum SoundType
{
    BGM,
    SFX
}

public class SoundManager : MonoSingleton<SoundManager>
{
    private const string MasterParam="MASTER";
    private const string BGMParam="BGM";
    private const string SFXParam="SFX";
    private const string FadeParam="FadeBGM";

    [SerializeField] private SoundData soundData;

    [Header("Mixer")]
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private AudioMixerGroup bgmGroup;
    [SerializeField] private AudioMixerGroup sfxGroup;

    [Header("Volume")]
    [SerializeField] private float _MasterVol=1f;
    [SerializeField] private float _BackVol=1f;
    [SerializeField] private float _FXVol=1f;

    [SerializeField] private int poolSize=10;
    [SerializeField] private float sfxInterval=0.05f;
    [SerializeField] private float bgmChangeTime=0.5f;

    private AudioSource _BGM;
    private List<AudioSource> _SFXPool;

    private int _CurrentSFXIndex;
    private int _CurrentBGMIndex=-1;

    private float _FadeVolume=1f;
    private float _FadeTarget=1f;
    private float _FadeSpeed=1f;
    private AudioClip _NextBGM;

    private readonly Dictionary<int,float> _SFXTimes=new Dictionary<int,float>();
    private readonly Dictionary<int,AudioSource> _Loops=new Dictionary<int,AudioSource>();
    private readonly Dictionary<int,int> _LoopCounts=new Dictionary<int,int>();

    private bool _Initialized;

    public static void Play(SfxId id)
    {
        if(HasInstance)
            Instance.PlaySFX((int)id);
    }

    public static void Play(BgmId id)
    {
        if(HasInstance)
            Instance.PlayBGM((int)id);
    }

    public static void PlayLoop(SfxId id)
    {
        if(HasInstance)
            Instance.PlayLoopSFX((int)id);
    }

    public static void StopLoop(SfxId id)
    {
        if(HasInstance)
            Instance.StopLoopSFX((int)id);
    }

    private void Start()
    {
        if(Instance!=this)
            return;

        Initialize();
        ApplyVolume();
    }

    private void Update()
    {
        if(!_Initialized)
            return;

        float target=_NextBGM!=null ? 0f : _FadeTarget;

        if(_FadeVolume!=target)
        {
            _FadeVolume=Mathf.MoveTowards(_FadeVolume,target,_FadeSpeed*Time.unscaledDeltaTime);
            ApplyVolume();
        }

        if(_NextBGM==null||_FadeVolume>0f)
            return;

        _BGM.clip=_NextBGM;
        _NextBGM=null;
        _BGM.Play();
    }

    private void Initialize()
    {
        if(_Initialized)
            return;

        _Initialized=true;
        _BGM=CreateSource("BGM AudioSource",bgmGroup,true);
        _SFXPool=new List<AudioSource>(poolSize);

        for(int i=0;i<poolSize;i++)
        {
            _SFXPool.Add(CreateSource("SFX AudioSource "+i,sfxGroup,false));
        }
    }

    private AudioSource CreateSource(string sourceName,AudioMixerGroup group,bool loop)
    {
        GameObject obj=new GameObject(sourceName);
        obj.transform.SetParent(transform);

        AudioSource audioSource=obj.AddComponent<AudioSource>();
        audioSource.playOnAwake=false;
        audioSource.loop=loop;
        audioSource.outputAudioMixerGroup=group;

        return audioSource;
    }

    private void EnsureInitialized()
    {
        if(!_Initialized)
            Initialize();
    }

    public void PlaySound(SoundType type,int index)
    {
        EnsureInitialized();

        switch(type)
        {
            case SoundType.BGM:
                PlayBGM(index);
                break;

            case SoundType.SFX:
                PlaySFX(index);
                break;
        }
    }

    public void PlayBGM(int index)
    {
        EnsureInitialized();

        if(soundData==null)
            return;

        if(index<0||index>=soundData.bgmClips.Count)
        {
            Debug.LogWarning("잘못된 BGM Index: "+index);
            return;
        }

        AudioClip clip=soundData.bgmClips[index];

        if(clip==null)
            return;

        if(_CurrentBGMIndex==index&&_BGM.isPlaying)
            return;

        _CurrentBGMIndex=index;
        _NextBGM=null;

        if(!_BGM.isPlaying)
        {
            _BGM.clip=clip;
            _BGM.Play();
        }
        else if(_BGM.clip!=clip)
        {
            _NextBGM=clip;
            _FadeSpeed=1f/Mathf.Max(bgmChangeTime,0.0001f);
        }
    }

    public void PlaySFX(int index)
    {
        EnsureInitialized();

        AudioClip clip=GetSFXClip(index);

        if(clip==null)
            return;

        if(_SFXTimes.TryGetValue(index,out float time)&&Time.unscaledTime-time<sfxInterval)
            return;

        _SFXTimes[index]=Time.unscaledTime;

        AudioSource audioSource=GetAvailableSource();

        if(audioSource==null)
            return;

        audioSource.clip=clip;
        audioSource.Play();
    }

    public void PlayLoopSFX(int index)
    {
        EnsureInitialized();

        AudioClip clip=GetSFXClip(index);

        if(clip==null)
            return;

        _LoopCounts.TryGetValue(index,out int count);
        _LoopCounts[index]=count+1;

        if(count>0)
            return;

        if(!_Loops.TryGetValue(index,out AudioSource audioSource))
        {
            audioSource=CreateSource("Loop AudioSource "+index,sfxGroup,true);
            audioSource.clip=clip;
            _Loops[index]=audioSource;
        }

        audioSource.Play();
    }

    public void StopLoopSFX(int index)
    {
        if(!_LoopCounts.TryGetValue(index,out int count)||count<=0)
            return;

        _LoopCounts[index]=count-1;

        if(count==1)
            _Loops[index].Stop();
    }

    private AudioClip GetSFXClip(int index)
    {
        if(soundData==null)
            return null;

        if(index<0||index>=soundData.sfxClips.Count)
        {
            Debug.LogWarning("잘못된 SFX Index: "+index);
            return null;
        }

        return soundData.sfxClips[index];
    }

    private AudioSource GetAvailableSource()
    {
        for(int i=0;i<_SFXPool.Count;i++)
        {
            int index=(_CurrentSFXIndex+i)%_SFXPool.Count;

            if(!_SFXPool[index].isPlaying)
            {
                _CurrentSFXIndex=(index+1)%_SFXPool.Count;
                return _SFXPool[index];
            }
        }

        AudioSource source=_SFXPool[_CurrentSFXIndex];
        _CurrentSFXIndex=(_CurrentSFXIndex+1)%_SFXPool.Count;
        source.Stop();

        return source;
    }

    public void SetMasterVolume(float volume)
    {
        _MasterVol=Mathf.Clamp01(volume);
        ApplyVolume();
    }

    public void SetBGMVolume(float volume)
    {
        _BackVol=Mathf.Clamp01(volume);
        ApplyVolume();
    }

    public void SetSFXVolume(float volume)
    {
        _FXVol=Mathf.Clamp01(volume);
        ApplyVolume();
    }

    private void ApplyVolume()
    {
        if(mixer==null)
            return;

        mixer.SetFloat(MasterParam,ToDecibel(_MasterVol));
        mixer.SetFloat(BGMParam,ToDecibel(_BackVol));
        mixer.SetFloat(SFXParam,ToDecibel(_FXVol));
        mixer.SetFloat(FadeParam,ToDecibel(_FadeVolume));
    }

    private static float ToDecibel(float volume)
    {
        volume=Mathf.Clamp01(volume);

        return volume<=0.0001f ? -80f : Mathf.Log10(volume)*20f;
    }

    public void FadeOutVolum(float duration=1f)
    {
        StartFade(0f,duration);
    }

    public void FadeInVolum(float duration=1f)
    {
        StartFade(1f,duration);
    }

    private void StartFade(float targetVolume,float duration)
    {
        EnsureInitialized();

        _FadeTarget=targetVolume;
        _FadeSpeed=1f/Mathf.Max(duration,0.0001f);
    }
}
