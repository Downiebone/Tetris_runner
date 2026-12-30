using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartAnimation : MonoBehaviour
{
    public GameObject WallBeforeExpl;
    public GameObject WallafterExpl;

    public GameObject MainCamera;

    public ParticleSystem ExplosionParticles;

    public Following_player ScreenShakeScript;

    public Transform[] camFirstPlaytrough_pos;
    public Transform[] camSubsequent_pos;
    public Transform HallwayBombs_end_pos;

    public AudioClip HallwayExplosives_Sound;
    public GameObject HallwayBombs_obj;
    public ParticleSystem MissiliesParticle;

    public Animator EntanceAlienAnimation;
    public SpriteRenderer EntanceAlienRenderer;
    public Pause_Manager pause_man;
    public Player_Script realPlayerAlien;

    [Header("screenShake")]
    public float shakePow_Hallway;
    public float shakePeriod_Hallway;
    public float shakeDrop_Hallway;
    [Space]
    public float shakePow_Entrance;
    public float shakePeriod_Entrance;
    public float shakeDrop_Entrance;

    private bool firstTimePlaying = false;

    [Space]
    [SerializeField] private bool ForceStartFromAnimation = false;

    private void Awake()
    {
        pause_man.PauseGame_noMenu();
    }

    void Start()
    {
        

        if (PlayerPrefs.GetInt("PlayedTheseGamesBefore") == 0 || ForceStartFromAnimation)
        {
            firstTimePlaying = true;
            StartAnimationSequence();
            PlayerPrefs.SetInt("PlayedTheseGamesBefore", 1);
        }
        else
        {
            MainCamera.transform.position = new Vector3(camFirstPlaytrough_pos[1].position.x, camFirstPlaytrough_pos[0].position.y, -10);
            LeanTween.delayedCall(1, StartAnimationSequence_Subsequent);
        }
        
    }
    private void StartAnimationSequence_Subsequent()
    {
        entranceExplosion();
    }
    private void StartAnimationSequence()
    {
        MusicManager.Instance.dampen_music(0.3f);
        MainCamera.transform.position = new Vector3(camFirstPlaytrough_pos[0].position.x, camFirstPlaytrough_pos[0].position.y, -10);
        LeanTween.moveX(MainCamera, camFirstPlaytrough_pos[1].position.x, 5).setEase(LeanTweenType.easeOutSine).setOnComplete(
            () =>
            {
                BobertIntroduction();
            }
            );
    }
    void BobertIntroduction()
    {
        LeanTween.delayedCall(3, missiles);
    }

    void missiles()
    {
        MissiliesParticle.Play();
        LeanTween.delayedCall(2, HallwayBombs);
    }
    void HallwayBombs()
    {
        MusicManager.Instance.play_soundeffect(HallwayExplosives_Sound);
        HallwayBombs_obj.GetComponent<ParticleSystem>().Play();
        ScreenShakeScript.ShakeStart(shakePow_Hallway, shakePeriod_Hallway, shakeDrop_Hallway, true);
        LeanTween.moveX(HallwayBombs_obj, HallwayBombs_end_pos.position.x, 1).setOnComplete(
            () =>
            {
                LeanTween.delayedCall(0.5f, entranceExplosion);
            }
            );
    }

    void entranceExplosion()
    {
        WallBeforeExpl.SetActive(false);
        WallafterExpl.SetActive(true);

        ExplosionParticles.Play();
        ScreenShakeScript.ShakeStart(shakePow_Entrance, shakePeriod_Entrance, shakeDrop_Entrance, true);
        EntanceAlienAnimation.SetTrigger("Start");

        MusicManager.Instance.Fade_unDamp_music();

        LeanTween.moveX(MainCamera, camFirstPlaytrough_pos[2].position.x, 1).setOnComplete(
            () =>
            {
                LeanTween.delayedCall(1, playerStandsUp);
            }
            );
    }
    void playerStandsUp()
    {
        float startTime = firstTimePlaying == true ? 3 : 1;

        LeanTween.moveX(MainCamera, camFirstPlaytrough_pos[3].position.x, startTime).setEase(LeanTweenType.easeInOutSine).setOnComplete(
            () =>
            {
                beginGame();
            }
            );
    }
    void beginGame()
    {
        EntanceAlienRenderer.enabled = false; //turn off entrance alien
        realPlayerAlien.BeginPlayer(); //enable real player animation;
        pause_man.unPauseGame_noMenu();
    }

    
}
