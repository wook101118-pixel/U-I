
using System.Collections;
using System.Collections.Generic;
using sung_wook.Utils;
using UnityEngine;

public enum SoundType
{
    BGM,
    SFX
}

public class SoundManager : MonoSingleton<SoundManager>
{
    [SerializeField] private SoundData soundData;

    [Range(0f,1f)]
    [SerializeField] public float _MasterVol=1f;

    [Range(0f,1f)]
    [SerializeField] public float _BackVol=1f;

    [Range(0f,1f)]
    [SerializeField] public float _FXVol=1f;

    [SerializeField] private int poolSize=10;

    private AudioSource _BGM;
    private List<AudioSource> _SFXPool;

    private int _CurrentSFXIndex;
    private int _CurrentBGMIndex=-1;

    private float _FadeVolume=1f;

    private Coroutine _FadeCoroutine;

    private readonly Dictionary<int,AudioSource> _Loops=new Dictionary<int,AudioSource>();
    private readonly Dictionary<int,int> _LoopCounts=new Dictionary<int,int>();

    private bool _Initialized;

    private const string MasterVolumeKey="Sound.MasterVolume";
    private const string BGMVolumeKey="Sound.BGMVolume";
    private const string SFXVolumeKey="Sound.SFXVolume";

    protected override void Awake()
    {
        base.Awake();

        if(Instance!=this)
            return;

        _MasterVol=PlayerPrefs.GetFloat(MasterVolumeKey,_MasterVol);
        _BackVol=PlayerPrefs.GetFloat(BGMVolumeKey,_BackVol);
        _FXVol=PlayerPrefs.GetFloat(SFXVolumeKey,_FXVol);
    }

    private void Start()
    {
        Initialize();
    }

    private void Initialize()
    {
        if(_Initialized)
            return;

        _Initialized=true;
        _BGM=gameObject.AddComponent<AudioSource>();
        _BGM.playOnAwake=false;
        _BGM.loop=true;
        _SFXPool=new List<AudioSource>(poolSize);

        for(int i=0;i<poolSize;i++)
        {
            GameObject obj=new GameObject("SFX AudioSource "+i);
            obj.transform.SetParent(transform);

            AudioSource audioSource=obj.AddComponent<AudioSource>();
            audioSource.playOnAwake=false;
            audioSource.loop=false;

            _SFXPool.Add(audioSource);
        }

        UpdateBGMVolume();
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
        _BGM.clip=clip;
        _BGM.loop=true;
        _BGM.volume=_BackVol*_MasterVol*_FadeVolume;
        _BGM.Play();
    }

    public void PlaySFX(int index)
    {
        EnsureInitialized();

        if(soundData==null)
            return;

        if(index<0||index>=soundData.sfxClips.Count)
        {
            Debug.LogWarning("잘못된 SFX Index: "+index);
            return;
        }

        AudioClip clip=soundData.sfxClips[index];

        if(clip==null)
            return;

        AudioSource audioSource=GetAvailableSource();

        if(audioSource==null)
            return;

        audioSource.clip=clip;
        audioSource.volume=_FXVol*_MasterVol;
        audioSource.Play();
    }

    public AudioClip GetSFXClip(int index)
    {
        if(soundData==null||index<0||index>=soundData.sfxClips.Count)
            return null;

        return soundData.sfxClips[index];
    }

    public void PlayLoop(int index)
    {
        EnsureInitialized();

        if(soundData==null)
            return;

        if(index<0||index>=soundData.sfxClips.Count)
        {
            Debug.LogWarning("잘못된 SFX Index: "+index);
            return;
        }

        AudioClip clip=soundData.sfxClips[index];

        if(clip==null)
            return;

        _LoopCounts.TryGetValue(index,out int count);
        _LoopCounts[index]=count+1;

        if(count>0)
            return;

        if(!_Loops.TryGetValue(index,out AudioSource audioSource)||audioSource==null)
        {
            GameObject obj=new GameObject("Loop AudioSource "+index);
            obj.transform.SetParent(transform);

            audioSource=obj.AddComponent<AudioSource>();
            audioSource.playOnAwake=false;
            audioSource.loop=true;
            audioSource.clip=clip;

            _Loops[index]=audioSource;
        }

        audioSource.volume=_FXVol*_MasterVol;
        audioSource.Play();
    }

    public void StopLoop(int index)
    {
        if(!_LoopCounts.TryGetValue(index,out int count)||count<=0)
            return;

        _LoopCounts[index]=count-1;

        if(count>1)
            return;

        if(_Loops.TryGetValue(index,out AudioSource audioSource)&&audioSource!=null)
            audioSource.Stop();
    }

    private void UpdateLoopVolume()
    {
        foreach(AudioSource audioSource in _Loops.Values)
        {
            if(audioSource!=null)
                audioSource.volume=_FXVol*_MasterVol;
        }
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
        PlayerPrefs.SetFloat(MasterVolumeKey,_MasterVol);
        UpdateBGMVolume();
        UpdateLoopVolume();
    }

    public void SetBGMVolume(float volume)
    {
        _BackVol=Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(BGMVolumeKey,_BackVol);
        UpdateBGMVolume();
    }

    public void SetSFXVolume(float volume)
    {
        _FXVol=Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(SFXVolumeKey,_FXVol);
        UpdateLoopVolume();
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }

    private void UpdateBGMVolume()
    {
        if(_BGM==null)
            return;

        _BGM.volume=_MasterVol*_BackVol*_FadeVolume;
    }

    public void FadeOutVolum(float duration=1f)
    {
        EnsureInitialized();
        StartFade(0f,duration);
    }

    public void FadeInVolum(float duration=1f)
    {
        EnsureInitialized();
        StartFade(1f,duration);
    }

    private void StartFade(float targetVolume,float duration)
    {
        if(_FadeCoroutine!=null)
            StopCoroutine(_FadeCoroutine);

        _FadeCoroutine=StartCoroutine(FadeCoroutine(targetVolume,duration));
    }

    private IEnumerator FadeCoroutine(float targetVolume,float duration)
    {
        float startVolume=_FadeVolume;

        if(duration<=0f)
        {
            _FadeVolume=targetVolume;
            UpdateBGMVolume();
            _FadeCoroutine=null;
            yield break;
        }

        float timer=0f;

        while(timer<duration)
        {
            timer+=Time.unscaledDeltaTime;
            float t=Mathf.Clamp01(timer/duration);
             _FadeVolume=Mathf.Lerp(startVolume,targetVolume,t);
            UpdateBGMVolume();

            yield return null;
        }

        _FadeVolume=targetVolume;
        UpdateBGMVolume();
        _FadeCoroutine=null;
    }
}
