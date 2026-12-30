using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Following_player : MonoBehaviour
{
    public Transform player;

    public float x_offset;

    public float smoothSpeed = 5;

    private float y_pos;
    private float z_pos;
    private void Start()
    {
        y_pos = transform.position.y;
        z_pos = transform.position.z;
    }

    [SerializeField] private GameObject cam;
    [SerializeField] private float shake = 0;
    [SerializeField] private float Maxshake = 0;
    [SerializeField] private float shakeAmount = 0.7f;
    [SerializeField] private float decreaseFactor = 1.0f;

    public void ShakeStart(float shakeAng, float period, float drop, bool shakeDirection_Right = true)
    {
        if (LeanTween.isTweening(cam))
        {
            LeanTween.cancel(cam);
            cam.transform.rotation = Quaternion.identity;
        }
        //shakeAmount = shakePower;
        //shake = shakeing;
        //Maxshake = shakeing;

        //float height = Mathf.PerlinNoise(9.5f, 0) * 10f * Mathf.PerlinNoise(9.5f, 0) * 10f * 0.3f;
        //Debug.Log("height: " + height.ToString());

        //float shakeAmt = shakeAng;// * 0.2f; // the degrees to shake the camera
        //float shakePeriodTime = period; // The period of each shake
        //float dropOffTime = drop; // How long it takes the shaking to settle down to nothing

        Vector3 shakeDirec = (shakeDirection_Right == true) ? Vector3.up : Vector3.right;

        Debug.Log("shakeVec: x:" + shakeDirec.x + " y:" + shakeDirec.y + " z:" + shakeDirec.z);

        float shakeAmt = shakeAng * 0.2f; // the degrees to shake the camera
        float shakePeriodTime = period; // The period of each shake
        float dropOffTime = drop; // How long it takes the shaking to settle down to nothing
        LTDescr shakeTween = LeanTween.rotateAroundLocal(cam, shakeDirec, shakeAmt, shakePeriodTime)
        .setEase(LeanTweenType.easeShake) // this is a special ease that is good for shaking
        .setLoopClamp()
        .setRepeat(-1);

        // Slow the camera shake down to zero
        LeanTween.value(cam, shakeAmt, 0f, dropOffTime).setOnUpdate(
            (float val) =>
            {
                shakeTween.setTo(Vector3.right * val);
            }
        ).setEase(LeanTweenType.easeOutQuad).setOnComplete(() => { cam.transform.rotation = Quaternion.identity; });
    }

    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.K))
        //{
        //    ShakeStart(15, 0.3f, 1f, true);
        //}
        //if (Input.GetKeyDown(KeyCode.L))
        //{
        //    ShakeStart(15, 0.3f, 1f, false);
        //}
        //if (shake > 0)
        //{
        //    cam.transform.localPosition = Random.insideUnitCircle * shakeAmount * (shake/Maxshake);
        //    shake -= Time.unscaledDeltaTime * decreaseFactor;

        //}
        //else
        //{
        //    cam.transform.localPosition = new Vector3(0, 0, 0);
        //    shake = 0.0f;
        //}
    }

    void LateUpdate()
    {
        //Vector3 smoothedPosition = Vector3.Lerp(transform.position, new Vector3(player.transform.position.x + x_offset, 5, -10), smoothSpeed * Time.deltaTime);
        //smoothedPosition.y = y_pos;
        //smoothedPosition.z = z_pos;
        //transform.position = smoothedPosition;


        transform.position = new Vector3(player.transform.position.x + x_offset, y_pos, z_pos);
    }
}
