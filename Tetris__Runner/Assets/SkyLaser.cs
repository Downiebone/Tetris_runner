using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkyLaser : MonoBehaviour
{
    public GridEditor gridScript;
    public Following_player shakerScript;
    [Space]

    public Transform WholeLaser_Start;
    public Transform WholeLaser_End;
    Vector2 startpos;
    [Space]
    public GameObject LaserObjs;
    public Transform LaserStartPos;
    public SpriteRenderer laserstartSparkles;
    [Space]
    public ParticleSystem ChargingRings;
    public ParticleSystem LaserStart_SuckSmoke;
    public ParticleSystem LaserEnd_Explosion;
    [Space]
    public LineRenderer LaserRend;
    [Space]
    public AudioClip LaserSound;

    public GameObject ExplosionPrefab;

    private float laserLength = 10;

    bool chargingLaser = false;

    public GameObject[] BlockRemoveHighlights;
    private Vector2Int[] highlightPositions =
    {
        new Vector2Int(0,0),
        new Vector2Int(1,0),
        new Vector2Int(-1,0),
        new Vector2Int(0,-1),
        new Vector2Int(0,1),
        new Vector2Int(-1,1),
        new Vector2Int(1,1),
        new Vector2Int(0,2),
    };

    void Start()
    {
        startpos = WholeLaser_Start.position;
        resetSkyLaser();
    }
    private void resetSkyLaser()
    {
        LaserObjs.transform.position = WholeLaser_Start.position;
        LaserRend.SetPosition(1, new Vector3(0, 0, 0));
        //turn of sparkles
        Color tmpC = laserstartSparkles.color;
        tmpC.a = 0;
        laserstartSparkles.color = tmpC;

        foreach (GameObject go in BlockRemoveHighlights)
        {
            SpriteRenderer rend = go.GetComponent<SpriteRenderer>();
            Color tmpCo = rend.color;
            tmpCo.a = 0;
            rend.color = tmpCo;
        }
    }



    public void DeployLaser()
    {
        LeanTween.moveY(LaserObjs, WholeLaser_End.position.y, 1).setEase(LeanTweenType.easeInQuart).setOnComplete(
            () =>
            {
                LeanTween.delayedCall(0.5f, startVisuals);
            }
            );
    }

    Vector2 laserEndPosition;

    private void startVisuals()
    {
        float rai = GridBlocksRaycastDist(LaserStartPos.position);
        laserLength = rai - 0.5f; //go half a block up
        laserEndPosition = new Vector2(LaserStartPos.position.x, LaserStartPos.position.y - laserLength);
        LaserStart_SuckSmoke.gameObject.transform.position = laserEndPosition;
        LaserStart_SuckSmoke.Play();

        ChargingRings.gameObject.transform.position = LaserStartPos.position;
        ChargingRings.Play();

        chargingLaser = true;

        LeanTween.delayedCall(3.5f, startDeployLaser);
        //enable highlights
        LeanTween.value(gameObject, updateHighlightersAlpha, 0, 1, 3.5f).setEase(LeanTweenType.easeOutCubic);
    }
    private float GridBlocksRaycastDist(Vector2 startPos)
    {
        Vector2Int currentExpandingPos = Vector2Int.RoundToInt(startPos);
        float startY = startPos.y;
        //recalculate laser
        for (int i = 0; i < gridScript.gridHeight; i++)
        {
            currentExpandingPos += Vector2Int.down; //go down one step
            //Cell expandingLaser_TestPos_Cell = gridScript.getCellAtPoint(currentExpandingPos);
            //only expand laser if its a space within grid and inactive
            if (gridScript.Cell_is_Active_and_blocking_building(currentExpandingPos) || currentExpandingPos.y <= 0)
            {
                //Debug.Log("foundPos = x " + currentExpandingPos.x.ToString() + " y " + currentExpandingPos.y.ToString());
                //Debug.Log("returns: " + (startY - currentExpandingPos.y).ToString());
                return startY - currentExpandingPos.y; //distance from base to hit block
            }
        }

        return 10; //default
    }
    public float shakeAng = 5;
    public float period = 0.3f;
    public float drop = 7f;
    void startDeployLaser()
    {

        //enable sparkle
        Color tmpC = laserstartSparkles.color;
        tmpC.a = 1;
        laserstartSparkles.color = tmpC;

        MusicManager.Instance.play_soundeffect(LaserSound);
        
        //start laser
        LeanTween.value(gameObject, updateLineRendererCallback, 0, -laserLength, 0.2f).setOnComplete(
            () =>
            { //laser hits ground
                chargingLaser = false;


                laserEndPosition = new Vector2(LaserStartPos.position.x, LaserStartPos.position.y - laserLength);

                Instantiate(ExplosionPrefab, laserEndPosition, Quaternion.identity);

                shakerScript.ShakeStart(shakeAng, period, drop, false);

                LaserEnd_Explosion.gameObject.transform.position = new Vector2(LaserStartPos.position.x, laserEndPosition.y);
                LaserEnd_Explosion.Play();

                Vector2Int rounded_endPos = Vector2Int.RoundToInt(laserEndPosition) + new Vector2Int(0, -1);
                for (int i = 0; i < BlockRemoveHighlights.Length; i++)
                {
                    SpriteRenderer rend = BlockRemoveHighlights[i].GetComponent<SpriteRenderer>();
                    Color tmpCo = rend.color;
                    tmpCo.a = 0;
                    rend.color = tmpCo;
                    gridScript.bombTile(rounded_endPos + highlightPositions[i]);
                }
                for (int i = BlockRemoveHighlights.Length; i < highlightPositions.Length; i++)
                {
                    Vector2Int po = rounded_endPos + highlightPositions[i];

                    if (gridScript.Cell_is_Active_and_blocking_building(po))
                    {
                        gridScript.bombTile(rounded_endPos + highlightPositions[i]);
                    }
                    
                }

                fade_l_expand_outLaser();
            }
            );
    }

    void updateLineRendererCallback(float val)
    {
        LaserRend.SetPosition(1, new Vector3(0, val, 0));
    }
    float LaserFadeOutTime = 0.4f;
    void fade_l_expand_outLaser() //start removing laser
    {
        LeanTween.value(gameObject, updateLineRendererWidthCallback, 1.3f, 6, LaserFadeOutTime).setEase(LeanTweenType.easeInQuart).setOnComplete(
            () =>
            {
                disableLaser();
            }
            );
        LeanTween.value(gameObject, updateLineAlpha, 1, 0, LaserFadeOutTime).setEase(LeanTweenType.easeInQuart);
    }
    void updateLineRendererWidthCallback(float val)
    {
        LaserRend.startWidth = val;
        LaserRend.endWidth = val;
    }
    void updateLineAlpha(float alph)
    {
        LaserRend.material.SetFloat("_AlphaVal", alph);

        Color tmpC = laserstartSparkles.color;
        tmpC.a = alph;
        laserstartSparkles.color = tmpC;
    }
    void updateHighlightersAlpha(float alph)
    {
        foreach (GameObject go in BlockRemoveHighlights)
        {
            SpriteRenderer rend = go.GetComponent<SpriteRenderer>();
            Color tmpC = rend.color;
            tmpC.a = gridScript.Cell_is_Active_and_blocking_building(Vector2Int.FloorToInt(go.transform.position)) == true ? alph : 0;
            rend.color = tmpC;
        }
    }
    void disableLaser()
    {
        LaserRend.SetPosition(1, new Vector3(0, 0, 0));

        LeanTween.moveY(LaserObjs, startpos.y, 1).setEase(LeanTweenType.easeInQuart).setOnComplete(()=> { canDeploy = true; });
    }

    bool canDeploy = true;
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.O) && canDeploy)
        {
            canDeploy = false;
            DeployLaser();
        }
    }

    private void LateUpdate()
    {
        if (chargingLaser)
        {
            float rai = GridBlocksRaycastDist(LaserStartPos.position);
            laserLength = rai - 0.5f; //go half a block up

            laserEndPosition = new Vector2(LaserStartPos.position.x, LaserStartPos.position.y - laserLength);

            LaserStart_SuckSmoke.gameObject.transform.position = laserEndPosition;

            ChargingRings.gameObject.transform.position = LaserStartPos.position;

            Vector2Int rounded_endPos = Vector2Int.RoundToInt(laserEndPosition + new Vector2(0,-0.5f));
            for (int i = 0; i < BlockRemoveHighlights.Length; i++)
            {
                BlockRemoveHighlights[i].transform.position = (Vector2)(rounded_endPos + highlightPositions[i]);
            }
        }
    }
}
