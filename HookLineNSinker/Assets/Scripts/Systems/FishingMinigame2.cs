using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using Unity.VisualScripting;
using System.Runtime.CompilerServices;

public partial class FishingMinigame : MonoBehaviour
{
    private int lineTension; // increases while not aligned with fish
    public bool inPlay;
    private int lives; // 3 lives, regen 1 on skill check rounds that you don't fail
    private Fishclass cfishClass;

    // skill check
    public GameObject checkObj;
    public GameObject checkRot;
    public GameObject pointerRot;
    public Slider checkSize;
    private int totalChecks;
    private bool noFailure = true;
    public float pointerSpeed = 200;
    [Header("Skill check sounds")]
    [SerializeField] private AudioClip skillCheckSuccessSound;
    [SerializeField] private AudioClip skillCheckFailureSound;
    public GameObject[] lifeIndicator;
    private bool spinMeBaby = false;
    /* For lining up the rotation check the rotation vs slider amt
     * say set it to .5 and check against rotation
     * Though should assumably be 180 and .25:90 meaning the rotation as to be within those past
     * So 36 degrees per .1 and 3.6 per .01 (duh its 1.0 and 360 degrees)
     */

    // Rod alignment Fish Struggle
    public Slider rodAlignment;
    public GameObject rodHandle;

    [Header("Continuous fish struggle")]
    [SerializeField, Range(0f, 1f)] private float baseStruggleChance = 0.25f;
    [SerializeField, Range(0f, 1f)] private float struggleChancePerPound = 0.10f;
    [SerializeField, Range(0f, 1f)] private float maxStruggleChance = 0.85f;
    [SerializeField, Min(0.05f)] private float struggleCheckInterval = 0.75f;

    [Header("UiExtra")]
    public GameObject sideBarUi;

    /*
     * Start with skill check
     * then have the fish struggle
     * repeat.
     * 
     * failure occurs when you fail 3 checks, you regain a life when you complete a skill check section without failure.
     * 
     * SkillCheck 5x - > Struggling (keep following the fish with the slider) 
     */
    IEnumerator FishingGo()
    {
        bool win = false;

        //inPlay = true; ex
        cfishClass = currentFish.GetComponent<Fishclass>();
        height = 0; // Do not carry unfinished upward movement into the next catch.
        lineTension = 0; // breaks if it hits 10
        rodHandle.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
        lives = 3;
        for (int i = 0; i < lifeIndicator.Length; i++)
            lifeIndicator[i].SetActive(true);

        totalChecks = 0; // as it goes up checks get harder

        // The previous catch turned the skill check off.
        checkObj.SetActive(true);

        // Skill checks and fish movement run independently for the entire catch.
        Coroutine cameraMoving = StartCoroutine(MoveUpwards());
        Coroutine checks = StartCoroutine(ContinuousSkillChecks());
        Coroutine struggle = StartCoroutine(FishStrugle());
        Coroutine heartbeat = StartCoroutine(HeartBeat());

        // Monitor both failure conditions while checks are waiting for input.
        while (inPlay)
        {
            if (lives <= 0 || lineTension >= 10)
            {
                inPlay = false;
                break;
            }
            if (camera.transform.position.y > -280f)
            {
                win = true;
                inPlay = false;
                break;
            }
            yield return null;
        }

        StopCoroutine(checks);
        StopCoroutine(struggle);
        StopCoroutine(heartbeat);
        ResetHeartPositions();
        checkObj.SetActive(false);

        // this will be implemented later once more ui has been developed
        if (win)
        {
            GameObject rui = GameObject.Find("CanvasRUI (1)");
            FishEncyclopediaController encyclopedia = rui != null
                ? rui.GetComponentInChildren<FishEncyclopediaController>(true) : null;
            if (encyclopedia != null) encyclopedia.RecordCaughtFish(cfishClass);
            else Debug.LogWarning("Could not find the RUI (1) encyclopedia for this catch.");

            var wallet = GetComponent<PlayerCurrency>();
            if (wallet != null && cfishClass != null) wallet.AddCurrency(cfishClass.getmoney());
            osm.OpenMe(currentFish);
        }
        else
        {
            sideBarUi.SetActive(true);
        }
        // stop animation
        ladAnimatior.Play("LadIdle");

        // return to the surface
        StopCoroutine(cameraMoving);
        StartCoroutine(ReturnToSurface(.15f));
        
        
        Destroy(currentFish);
    }

    private IEnumerator ContinuousSkillChecks()
    {
        while (inPlay)
            yield return SkillRoutine();
    }

    IEnumerator SkillRoutine()
    {
        int checkCount = Random.Range(3, 7);
        noFailure = true;

        while (inPlay && checkCount > 0)
        {
            if (lives == 0)
            {
                checkCount = 0;
                break;
            }

            // if win condition has already been met
            if (camera.transform.position.y > -280f)
            {
                checkCount = 0;
                break;
            }

            // skill check
            yield return SkillCheck();

            checkCount--;
            yield return null;
        }

        if (noFailure && lives < 3)
            LifeChange(1); //lives++;
    }

    IEnumerator SkillCheck()
    {
        // set random check size
        float checkFloat = Random.Range(.15f, .25f);
        float decreasePercentage = Random.Range(0, totalChecks + 1);
        checkFloat *= 1f - (.1f * decreasePercentage);
        checkFloat = Mathf.Clamp(checkFloat, 0.05f, 0.25f);

        float slowSpeed = (checkFloat < .10f) ? 1.5f : 1f;

        checkSize.value = checkFloat;
        Debug.Log($"Check Value = {checkFloat}");

        // set random rotation
        float randRotation = Random.Range(0, 360);
        checkRot.transform.rotation = Quaternion.Euler(0, 0, randRotation);
        
        randRotation = Random.Range(0, 360);
        pointerRot.transform.rotation = Quaternion.Euler(0, 0, randRotation);

        // set random position

        // consider setting a random speed later
        //float pointerSpeed = 100;

        // giving the player a second to breathe
        yield return new WaitForSeconds(1);

        spinMeBaby = true;

        while (spinMeBaby)
        {
            pointerRot.transform.Rotate(0, 0, (pointerSpeed / slowSpeed) * Time.deltaTime);
            //if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && !IsPointerOverRodControl())
            //    spinMeBaby = false;

            yield return null;
        }

        // after check and effects
        float pRotNum = pointerRot.transform.eulerAngles.z;
        float cRotNum = checkRot.transform.eulerAngles.z;

        Debug.Log($"Pointer = {pRotNum} \nCheck = {cRotNum}");

        // is the pointer within the check zone?
        float zoneWidth = checkFloat * 360f;
        //float angleFromStart = (pRotNum - cRotNum + 360f) % 360f;
        float angleFromStart = (cRotNum - pRotNum + 360f) % 360f;

        if (angleFromStart <= zoneWidth)
        {
            Debug.Log("Win");
            SoundEffects.Play(skillCheckSuccessSound != null
                ? skillCheckSuccessSound : Resources.Load<AudioClip>("SkillCheckSounds/Win"));
            // Each rod tier pulls proportionally farther on a successful check.
            // Accumulate pending movement so a new success does not erase it.
            height += (noFailure ? 25f : 15f) * GetRodLevel();

            checkSize.value = 1f; // set full max on win to indicate success
            
            PlayScaleAndFade();

            //camera.transform.position += new Vector3(0, height, 0);
        }
        else
        {
            Debug.Log("Lose");
            SoundEffects.Play(skillCheckFailureSound != null
                ? skillCheckFailureSound : Resources.Load<AudioClip>("SkillCheckSounds/Fail"));
            noFailure = false;
            LifeChange(-1); //lives--;
            
            TriggerLoseFlashAndShake();
        }

        totalChecks++;
        yield return new WaitForSeconds(1);
    }

    
    private bool IsPointerOverRodControl()
    {
        if (EventSystem.current == null || Mouse.current == null || rodSlider == null) return false;
        PointerEventData pointer = new PointerEventData(EventSystem.current)
        {
            position = Mouse.current.position.ReadValue()
        };
        List<RaycastResult> hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, hits);
        foreach (RaycastResult hit in hits)
            if (hit.gameObject != null && hit.gameObject.transform.IsChildOf(rodSlider.transform))
                return true;
        return false;
    }

    // Heavier fish have a higher chance to move on each tick, rather than a longer struggle
    private IEnumerator FishStrugle()
    {
        Image handleImage = rodHandle.GetComponent<Image>();
        float chance = Mathf.Clamp(baseStruggleChance + Mathf.Max(0f, cfishClass.weight) * struggleChancePerPound,
            0f, Mathf.Clamp01(maxStruggleChance));

        while (inPlay)
        {
            yield return new WaitForSeconds(Mathf.Max(0.05f, struggleCheckInterval));
            if (!inPlay) yield break;

            float handleAngle = Mathf.DeltaAngle(0f, rodHandle.transform.localEulerAngles.z);
            if (Mathf.Abs(handleAngle) > 7f)
                lineTension = Mathf.Min(10, lineTension + 1);
            else
                lineTension = Mathf.Max(0, lineTension - 1);

            if (handleImage != null)
                handleImage.color = new Color(1f, 1f - lineTension * .1f, 1f - lineTension * .1f, 1f);
            if (lineTension >= 10) yield break;

            if (Random.value < chance)
                yield return FishRotate();
        }
    }

    IEnumerator FishRotate()
    {

        // rotate the knob and therefore the fish on the line
        float dur = .15f;
        float timer = 0;

        Quaternion start = rodHandle.transform.localRotation;

        // pick the rotation based on the slider value
        Quaternion end = getRotationDirection();
        if (end == Quaternion.Euler(0, 0, 0))
            yield break;

        while (timer < dur)
        {
            timer += Time.deltaTime;

            rodHandle.transform.localRotation = Quaternion.Lerp(start, end, timer / dur);

            yield return null;
        }

        rodHandle.transform.localRotation = end;
    }

    private Quaternion getRotationDirection() // can end up changing this later for more dramatic distant rotations.
    {
        Quaternion rot = Quaternion.Euler(0, 0, 0);

        int direction = 0;

        if (rodAlignment.value <= 0.25f)
            direction = 1; // left
        else if (rodAlignment.value >= 0.75f)
            direction = -1; // right
        else
            direction = Random.Range(0, 2) == 0 ? -1 : 1; // random

        return rot = Quaternion.Euler(0, 0, 15f * direction);
    }

    // return camera to defaut position
    private IEnumerator ReturnToSurface(float dur)
    {
        float timer = 0;

        Vector3 start = camera.transform.position;
        Vector3 end = new Vector3(0, 0, -695);
        
        while (timer < dur)
        {
            timer += Time.deltaTime;

            camera.transform.position = Vector3.Lerp(start, end, timer / dur);

            yield return null;
        }

        camera.transform.position = end;

        // turn off fishing ui
        minigameUI.SetActive(false);
        sideBarUi.SetActive(true);
    }

    float height;

    private int GetRodLevel()
    {
        MainSystem mainSystem = GetComponent<MainSystem>();
        return mainSystem != null ? Mathf.Max(1, mainSystem.UnlockedTier) : 1;
    }

    private IEnumerator MoveUpwards()
    {
        bool weFly = true;

        while (weFly)
        {
            if (camera.transform.position.y >= 0)
            {
                height = 0;

                weFly = false;
                yield return null;
            }

            if (height > 0)
            {
                float timer = 0;

                Vector3 start = camera.transform.position;
                float step = Mathf.Min(height, GetRodLevel());
                Vector3 end = start + new Vector3(0, step, 0);

                while (timer < .05f)
                {
                    timer += Time.deltaTime;

                    camera.transform.position = Vector3.Lerp(start, end, timer / .05f);

                    yield return null;
                }

                height = Mathf.Max(0f, height - step);
                camera.transform.position = end;
            }
            yield return null;
        }
    }

    private void LifeChange(int change)
    {
        lives += change;
        for (int i = 0; i < lifeIndicator.Length; i++)
        {
            bool active = (i < lives);
            lifeIndicator[i].SetActive(active);
        }

        /*
        switch (lives)
        {
            case 0:
                lifeIndicator[0].SetActive(false); // final life indicator
                goto case 1;
            case 1:
                lifeIndicator[1].SetActive(false); // second life indicator
                goto case 2;
            case 2:
                lifeIndicator[2].SetActive(false); // fire life indicator
                break;
            default:
                break;
        }*/
    }

    public void SpinMeBabyFalse()
    {
        spinMeBaby = false;
    }


    [Header("Dbd circle extras")]
    public Image uiImage;
    public RectTransform rectTransform;
    public Vector2 originalPosition;
    public void TriggerLoseFlashAndShake(float duration = 0.75f, float shakeMagnitude = 10f, float shakeSpeed = 50f)
    {
        rectTransform.anchoredPosition = originalPosition;
        uiImage.color = Color.white;

        StartCoroutine(FlashAndShakeCoroutine(duration, shakeMagnitude, shakeSpeed));
    }

    private IEnumerator FlashAndShakeCoroutine(float duration, float magnitude, float speed)
    {
        uiImage.color = Color.red;
        checkSize.value = 1f;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            float xOffset = Mathf.Sin(elapsed * speed) * magnitude;
            rectTransform.anchoredPosition = originalPosition + new Vector2(xOffset, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        rectTransform.anchoredPosition = originalPosition;
        uiImage.color = Color.white;
    }


    [Header("DBD WinAnim")]
    public Image uiImage2;
    public GameObject uiDBD2;
    public void PlayScaleAndFade(float duration = 0.75f)
    {
        uiDBD2.transform.localScale = Vector3.one;

        Color startColor = uiImage2.color;
        startColor.a = 1f;
        uiImage2.color = startColor;

        uiDBD2.SetActive(true);

        StartCoroutine(WinScaleAndFade(duration));
    }

    private IEnumerator WinScaleAndFade(float duration)
    {
        float elapsed = 0f;
        Vector3 startScale = Vector3.one;
        Vector3 targetScale = new Vector3(2f, 2f, 1f);

        Color currentColor = uiImage2.color;

        while (elapsed < duration)
        {
            float t = elapsed / duration;

            uiDBD2.transform.localScale = Vector3.Lerp(startScale, targetScale, t);

            currentColor.a = Mathf.Lerp(1f, 0f, t);
            uiImage2.color = currentColor;

            elapsed += Time.deltaTime;
            yield return null;
        }

        uiDBD2.transform.localScale = targetScale;
        currentColor.a = 0f;
        uiImage2.color = currentColor;

        uiDBD2.SetActive(false);
    }



    [Header("health positions")]
    public Transform[] defHealthPos;
    public Transform[] newHealthPos;
    private Vector3[] startingHeartPositions;

    public IEnumerator HeartBeat()
    {
        startingHeartPositions = new Vector3[lifeIndicator.Length];

        for (int i = 0; i < lifeIndicator.Length; i++)
        {
            if (lifeIndicator[i] == null || newHealthPos[i] == null)
            {
                startingHeartPositions = null;
                yield break;
            }

            startingHeartPositions[i] = lifeIndicator[i].transform.localPosition;
        }

        while (inPlay)
        {
            for (int i = 0; i < lifeIndicator.Length; i++)
            {
                yield return new WaitForSeconds(0.2f * Mathf.Max(1, lives));

                if (!inPlay)
                    break;

                lifeIndicator[i].transform.position = newHealthPos[i].position;
            }

            for (int i = 0; i < lifeIndicator.Length && inPlay; i++)
            {
                yield return new WaitForSeconds(0.2f * Mathf.Max(1, lives));

                if (!inPlay)
                    break;

                lifeIndicator[i].transform.localPosition = startingHeartPositions[i];
            }
        }

        ResetHeartPositions();
    }

    private void ResetHeartPositions()
    {
        if (startingHeartPositions == null || lifeIndicator == null)
            return;

        for (int i = 0; i < lifeIndicator.Length && i < startingHeartPositions.Length; i++)
        {
            if (lifeIndicator[i] != null)
                lifeIndicator[i].transform.localPosition = startingHeartPositions[i];
        }
    }

}
