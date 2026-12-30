using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Pause_Manager : MonoBehaviour
{

    public static bool GAME_IS_PAUSED = true;

    [SerializeField] private GameObject UI_pause_menu;
    [SerializeField] private level_play_system play_System;

    [SerializeField] private Animator UI_Fade_Animator;

    void Start()
    {
        
    }

    public void Pause_Game()
    {
        GAME_IS_PAUSED = !GAME_IS_PAUSED;

        if (GAME_IS_PAUSED) { //just paused game
            MusicManager.Instance.dampen_music(0.3f);
        }
        else //just unpaused
        {
            MusicManager.Instance.unDamp_music();
        }

        UI_pause_menu.SetActive(GAME_IS_PAUSED);
    }
    public void unPauseGame_noMenu()
    {
        GAME_IS_PAUSED = false;
    }
    public void PauseGame_noMenu()
    {
        GAME_IS_PAUSED = true;
    }
    public void Pause_Game_without_menu()
    {
        GAME_IS_PAUSED = !GAME_IS_PAUSED;

        if (GAME_IS_PAUSED)
        { //just paused game
            MusicManager.Instance.dampen_music(0.3f);
        }
        else //just unpaused
        {
            MusicManager.Instance.unDamp_music();
        }
    }

    public void Load_Menu()
    {
        play_System.save_moneys();

        

        StartCoroutine(waitforMenuLoad());
    }

    IEnumerator waitforMenuLoad()
    {
        UI_Fade_Animator.SetTrigger("Fade");

        yield return new WaitForSeconds(1.3f);

        GAME_IS_PAUSED = false;
        Resources.UnloadUnusedAssets();
        System.GC.Collect();

        SceneManager.LoadScene("Menu");
    }
}
