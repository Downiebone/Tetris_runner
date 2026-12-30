using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ItemPlacerManager : MonoBehaviour
{
    public CellarBoundsManager[] boundsManager;
    [SerializeField] private CellarAlienBehavior cellAlien;

    public CellarPlacableObj[] PlacableObj;
    public CellarPlacableObj[] PlacableObj_wallpapers;
    public CellarPlacableObj[] PlacableObj_lights;
    public CellarPlacableObj[] PlacableObj_misc;
    private List<CellarPlacableObj> ItemsPlacedInWorld = new List<CellarPlacableObj>();

    public GameObject UI_PreviewButtons;
    [Header("Scroll views")]
    public GameObject UI_PlacableCellarItem;
    public GameObject UI_PlacableCellarItem_wallpapers;
    public GameObject UI_PlacableCellarItem_lights;
    public GameObject UI_PlacableCellarItem_misc;
    private GameObject UI_lastSelectedScroll_area;
    [Space]
    public GameObject UI_Categories_Main_Part;
    public GameObject UI_Categories_PlacablesPart;
    public GameObject UI_Categories_AreasPart;
    [Space]
    public GameObject UI_MenuStart;
    [Space]
    public Transform UI_CellarItemsHolder;
    public Transform UI_CellarItemsHolder_wallpaper;
    public Transform UI_CellarItemsHolder_lights;
    public Transform UI_CellarItemsHolder_misc;
    [Space]
    public GameObject UI_cellarItem_Prefab;
    public CanvasGroup PreviewCanvasGroup;
    public GameObject PreviewButton;
    public GameObject VisualsForAltering_previewBoxSize;
    [Tooltip("8, 16, 32, 64")] public float[] GreenBoxProportions;

    [Space]

    public float smoothSpeed = 5;
    public GameObject HighlightPortion;
    public GameObject HighlightPortion_visuals;
    public GameObject HighlightPortion_visuals_ForDisabling;
    public SpriteRenderer HighlightObjectSpriterend;
    public SpriteRenderer HighlightObjectSpriterend_Box;

    private int DiamondAmmount = 0;
    public TMP_Text diamonds_Text;

    Camera main_cam;
    private bool PreviewingItem = false;
    private bool CanPlacePreviewItem = false;
    private Vector2 MovingToPosition;
    private CellarPlacableObj currentlyPreviewedCellarObj;
    //actual bool to control when we turn off ui for previewing
    private bool PrieviewingItemUI = false;


    [Space]
    [Header("PreviewMenu")]

    public TMP_Text PreviewPriceText;
    public Image PreviewPriceImage;

    private GameObject Preview_PlacedObj;

    public GameObject GemSparkle_medium;
    public GameObject GemSparkle_bigger;
    public GameObject GemSparkle_huge;

    //should return true if the cellar is nice enough
    //nice enough should maybe mean a light source and somewhere it can sit
    public bool isCellarLivable()
    {
        bool HaslightSource = false;
        bool hasSittable = false;
        for (int i = 0; i < ItemsPlacedInWorld.Count; i++)
        {
            if(HaslightSource == false && ItemsPlacedInWorld[i].Objects_properties == CellarPlacableObj.ObjectProperties.LightSource)
            {
                HaslightSource = true;
                continue;
            }
            if (hasSittable == false && ItemsPlacedInWorld[i].Objects_properties == CellarPlacableObj.ObjectProperties.Sittable)
            {
                hasSittable = true;
            }
            if(HaslightSource && hasSittable)
            {
                break;
            }
        }
        return (HaslightSource && hasSittable) == true;
    }

    private Vector2 touch_offset;

    void Start()
    {
        touch_offset = new Vector2(PlayerPrefs.GetFloat("X_off"), PlayerPrefs.GetFloat("Y_off"));

        DiamondAmmount = PlayerPrefs.GetInt("Diamonds") + 256;
        updateDiamondTextUI();

        main_cam = Camera.main;

        fillCellarShopItems();

        fillBoughtItems_FromPlayerprefs();

        //make sure it starts after placer
        cellAlien.DelayedStart();
    }

    public float GetRandom_X_pos_In_CurrentBounds(Vector2 alienPos)
    {
        return boundsManager[0].GetRandom_X_value_inCurrentRoom(alienPos);
    }

    private void updateDiamondTextUI()
    {
        diamonds_Text.text = "x " + DiamondAmmount.ToString();
    }

    private void fillBoughtItems_FromPlayerprefs()
    {
        PlaceListItems(PlacableObj);
        PlaceListItems(PlacableObj_wallpapers);
        PlaceListItems(PlacableObj_lights);
        PlaceListItems(PlacableObj_misc);
    }
    void PlaceListItems(CellarPlacableObj[] objects)
    {
        for (int i = 0; i < objects.Length; i++)
        {
            string I_playerprefNem = objects[i].getPlayerPrefName();
            int ammountOfThisItem = PlayerPrefs.GetInt(I_playerprefNem);

            for (int x = 0; x < ammountOfThisItem; x++)
            {
                float itemX = PlayerPrefs.GetFloat(I_playerprefNem + "_x" + "_" + (x + 1).ToString());
                float itemY = PlayerPrefs.GetFloat(I_playerprefNem + "_y" + "_" + (x + 1).ToString());

                bool isFlip = PlayerPrefs.GetInt(I_playerprefNem + "_Rot") == 0? false : true; //0 false, 1 true

                GameObject GO = Instantiate(objects[i].PrefabToUse, new Vector3(itemX, itemY, 0), Quaternion.identity);
                GO.transform.localScale = new Vector3(isFlip==true?-1 : 1, 1,0); //do flipping
                ItemsPlacedInWorld.Add(objects[i]);
            }
        }
    }

    private void fillCellarShopItems()
    {
        for (int i = 0; i < PlacableObj.Length; i++)
        {
            GameObject GO = Instantiate(UI_cellarItem_Prefab, Vector3.zero, Quaternion.identity, UI_CellarItemsHolder);
            GO.GetComponent<cellarUIPlacableOjb>().SetupObject(PlacableObj[i], this);
        }
        for (int i = 0; i < PlacableObj_wallpapers.Length; i++)
        {
            GameObject GO = Instantiate(UI_cellarItem_Prefab, Vector3.zero, Quaternion.identity, UI_CellarItemsHolder_wallpaper);
            GO.GetComponent<cellarUIPlacableOjb>().SetupObject(PlacableObj_wallpapers[i], this);
        }
        for (int i = 0; i < PlacableObj_lights.Length; i++)
        {
            GameObject GO = Instantiate(UI_cellarItem_Prefab, Vector3.zero, Quaternion.identity, UI_CellarItemsHolder_lights);
            GO.GetComponent<cellarUIPlacableOjb>().SetupObject(PlacableObj_lights[i], this);
        }
        for (int i = 0; i < PlacableObj_misc.Length; i++)
        {
            GameObject GO = Instantiate(UI_cellarItem_Prefab, Vector3.zero, Quaternion.identity, UI_CellarItemsHolder_misc);
            GO.GetComponent<cellarUIPlacableOjb>().SetupObject(PlacableObj_misc[i], this);
        }
    }

    void HoldDown_placingObject(Vector2 clicking_or_touching_point)
    {
        HighlightPortion.transform.position = clicking_or_touching_point;

        if (boundsManager[0].IsObjectInBounds(clicking_or_touching_point, currentlyPreviewedCellarObj))
        {

            HighlightObjectSpriterend_Box.color = Color.green;
            CanPlacePreviewItem = true;

            if (currentlyPreviewedCellarObj.KindaObject == CellarPlacableObj.ObjectType.PlacableOnFloor)
            {
                float moveDownDistance = boundsManager[0].GetDistanceToMoveDownGroundObj(clicking_or_touching_point, currentlyPreviewedCellarObj);
                MovingToPosition = new Vector2(clicking_or_touching_point.x, clicking_or_touching_point.y - moveDownDistance);
                //HighlightPortion_visuals.transform.position = new Vector2(worldPosition.x, worldPosition.y - moveDownDistance);
                //HighlightPortion_visuals.transform.position = Vector3.Lerp(HighlightPortion_visuals.transform.position, new Vector2(worldPosition.x, worldPosition.y - moveDownDistance), smoothSpeed * Time.deltaTime);
            }
            if (currentlyPreviewedCellarObj.KindaObject == CellarPlacableObj.ObjectType.PlacableOnCeiling)
            {
                float moveUpDistance = boundsManager[0].GetDistanceToMoveUpCeilingObj(clicking_or_touching_point, currentlyPreviewedCellarObj);
                MovingToPosition = new Vector2(clicking_or_touching_point.x, clicking_or_touching_point.y + moveUpDistance);
                //HighlightPortion_visuals.transform.position = new Vector2(worldPosition.x, worldPosition.y - moveDownDistance);
                //HighlightPortion_visuals.transform.position = Vector3.Lerp(HighlightPortion_visuals.transform.position, new Vector2(worldPosition.x, worldPosition.y - moveDownDistance), smoothSpeed * Time.deltaTime);
            }

        }
        else
        {
            HighlightObjectSpriterend_Box.color = Color.red;
            CanPlacePreviewItem = false;

            //HighlightPortion_visuals.transform.position = worldPosition;
            HighlightPortion_visuals.transform.position = Vector3.Lerp(HighlightPortion_visuals.transform.position, clicking_or_touching_point, smoothSpeed * Time.deltaTime);
        }
    }

    void LateUpdate()
    {
        if(PreviewingItem == false) { return; }
        if(PrieviewingItemUI == true) { return; } //cant move around item while previewing it
#if UNITY_ANDROID && !UNITY_EDITOR
        if (Input.touchCount <= 0) { return; }

        Touch touch_0 = Input.GetTouch(0);

        if (touch_0.phase == TouchPhase.Began && EventSystem.current.IsPointerOverGameObject(touch_0.fingerId))
        {
            return;
        }

        Vector2 worldPosition = main_cam.ScreenToWorldPoint(touch_0.position) + (Vector3)touch_offset;

        if (CanPlacePreviewItem)
        {
            HighlightPortion_visuals.transform.position = Vector3.Lerp(HighlightPortion_visuals.transform.position, MovingToPosition, smoothSpeed * Time.deltaTime);
        }

        if (touch_0.phase == TouchPhase.Moved || touch_0.phase == TouchPhase.Stationary)
        {
            HoldDown_placingObject(worldPosition);
        }
#else
        if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()) return; //return if we click on UI

        Vector2 screenPosition = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
        Vector2 worldPosition = main_cam.ScreenToWorldPoint(screenPosition) + (Vector3)touch_offset;

        worldPosition = new Vector2(Mathf.Round(worldPosition.x * 16) / 16, Mathf.Round(worldPosition.y * 16) / 16);

        if (CanPlacePreviewItem)
        {
            HighlightPortion_visuals.transform.position = Vector3.Lerp(HighlightPortion_visuals.transform.position, MovingToPosition, smoothSpeed * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.Mouse0))
        {
            HoldDown_placingObject(worldPosition);
        }
        if (Input.GetKeyUp(KeyCode.Mouse0))
        {
            //boundsManager[0].IsObjectInBounds(worldPosition, currentlyPreviewedCellarObj);
        }
#endif
    }

    public RectTransform flipButtonHolder;
    bool PreviewItem_IsFlipped = false;
    public void FlipPreviewItem()
    {
        PreviewItem_IsFlipped = !PreviewItem_IsFlipped;
        flipButtonHolder.localScale = new Vector3((PreviewItem_IsFlipped == false) ? 1 : -1, 1,0);

        HighlightObjectSpriterend.flipX = PreviewItem_IsFlipped;
    }
    public void testPreviewItem_Toggle()
    {
        PrieviewingItemUI = !PrieviewingItemUI;

        if (PrieviewingItemUI) //enter preview
        {
            startpreview();
        }
        else // end preview
        {
            endPreview();
        }
    }
    private void startpreview()
    {

        PreviewCanvasGroup.alpha = 0;
        PreviewCanvasGroup.interactable = false;

        PreviewButton.transform.Rotate(Vector3.forward, (float)180);

        Preview_PlacedObj = Instantiate(currentlyPreviewedCellarObj.PrefabToUse, HighlightPortion_visuals.transform.position, Quaternion.identity);

        HighlightPortion_visuals_ForDisabling.SetActive(false);
    }
    private void endPreview()
    {

        PreviewCanvasGroup.alpha = 1;
        PreviewCanvasGroup.interactable = true;

        PreviewButton.transform.Rotate(Vector3.forward, (float)180);

        if (Preview_PlacedObj != null)
        {
            Destroy(Preview_PlacedObj);
            Preview_PlacedObj = null;
        }
        HighlightPortion_visuals_ForDisabling.SetActive(true);
    }
    public void BuyPreviewItem()
    {
        //if you cant afford, dont do anything
        if(DiamondAmmount < currentlyPreviewedCellarObj.CellarPrize) { return; }
        //cant buy item if you cant place it
        if(CanPlacePreviewItem == false) { return; }

        DiamondAmmount = DiamondAmmount - currentlyPreviewedCellarObj.CellarPrize;
        PlayerPrefs.SetInt("Diamonds", DiamondAmmount);
        updateDiamondTextUI();
        SpawnSparkeParticles(currentlyPreviewedCellarObj.CellarPrize, HighlightPortion_visuals.transform.position);

        string playerPrefName = currentlyPreviewedCellarObj.getPlayerPrefName();

        int lastAmmountBought = PlayerPrefs.GetInt(playerPrefName); //last ammount bought
        int newAmmount = lastAmmountBought + 1;

        PlayerPrefs.SetInt(playerPrefName, newAmmount); //add one

        PlayerPrefs.SetFloat(playerPrefName + "_x" + "_" + newAmmount, HighlightPortion_visuals.transform.position.x);
        PlayerPrefs.SetFloat(playerPrefName + "_y" + "_" + newAmmount, HighlightPortion_visuals.transform.position.y);
        PlayerPrefs.SetInt(playerPrefName + "_Rot", PreviewItem_IsFlipped == false? 0 : 1);

        //spawn actual object
        GameObject GO = Instantiate(currentlyPreviewedCellarObj.PrefabToUse, HighlightPortion_visuals.transform.position, Quaternion.identity);
        ItemsPlacedInWorld.Add(currentlyPreviewedCellarObj); // add to list that knows of all spawned items

        GO.transform.localScale = new Vector3(PreviewItem_IsFlipped == true ? -1 : 1, 1, 0); //do flipping

        if (currentlyPreviewedCellarObj.Objects_properties == CellarPlacableObj.ObjectProperties.Sittable)
        {
            //right now default is that items face right. So when flipped is false itws facing right
            GO.GetComponent<CellarSitObj>().FacingRight = !PreviewItem_IsFlipped;
        }

        PreviewingItem = false;
        CanPlacePreviewItem = false;

        //stop preview visuals
        if(PrieviewingItemUI != false)
        {
            PrieviewingItemUI = false;
            endPreview();
        }
        

        HighlightPortion.transform.position = new Vector2(-25, -25); //hide obj
        HighlightPortion_visuals.transform.localPosition = Vector2.zero;

        UI_PreviewButtons.SetActive(false);
        UI_lastSelectedScroll_area.SetActive(true);

        //tell alien we placed a block
        cellAlien.PlacedItemCall();
    }

    private void SpawnSparkeParticles(int ObjectPrize, Vector3 aposition)
    {
        if(ObjectPrize >= 100)
        {
            Instantiate(GemSparkle_huge, aposition, Quaternion.identity);
        }
        else if(ObjectPrize >= 20)
        {
            Instantiate(GemSparkle_bigger, aposition, Quaternion.identity);
        }
        else
        {
            Instantiate(GemSparkle_medium, aposition, Quaternion.identity);
        }
    }

    public void CancelPreview()
    {
        CanPlacePreviewItem = false;
        PreviewingItem = false;

        //stop preview visuals
        if (PrieviewingItemUI != false)
        {
            PrieviewingItemUI = false;
            endPreview();
        }

        HighlightPortion.transform.position = new Vector2(-25, -25);
        HighlightPortion_visuals.transform.localPosition = Vector2.zero;

        UI_PreviewButtons.SetActive(false);
        UI_lastSelectedScroll_area.SetActive(true); //scroll view
    }

    //when you first click an item in the shop
    public void startPreivewItem(CellarPlacableObj itemToPreview)
    {
        //reset flipping
        PreviewItem_IsFlipped = false;
        flipButtonHolder.localScale = new Vector3(1,1,0);
        HighlightObjectSpriterend.flipX = false;

        HighlightObjectSpriterend.sprite = itemToPreview.SpriteAndVariance[0]; //change to accomidate varriance later

        currentlyPreviewedCellarObj = itemToPreview;

        PreviewingItem = true;

        CanPlacePreviewItem = false;
        HighlightObjectSpriterend_Box.color = Color.red;

        setGreenPreviewBoxSize(itemToPreview.Objects_size);

        HighlightPortion.transform.position = new Vector3(Camera.main.transform.position.x, Camera.main.transform.position.y, 0);

        //#####################################   Preview UI  ###################################################################

        PreviewPriceText.text = itemToPreview.CellarPrize.ToString() + "<sprite=6>";
        PreviewPriceImage.sprite = itemToPreview.SpriteAndVariance[0]; //change to accomidate varriance later

        UI_PreviewButtons.SetActive(true);
        UI_lastSelectedScroll_area.SetActive(false); //scroll view
    }

    private void setGreenPreviewBoxSize(CellarPlacableObj.ObjectSize newSize)
    {
        float newSizeToSet = 1.1f;

        switch (newSize)
        {
            case CellarPlacableObj.ObjectSize.is_8_8:
                newSizeToSet = GreenBoxProportions[0];
                break;
            case CellarPlacableObj.ObjectSize.is_16_16:
                newSizeToSet = GreenBoxProportions[1];
                break;
            case CellarPlacableObj.ObjectSize.is_32_32:
                newSizeToSet = GreenBoxProportions[2];
                break;
            case CellarPlacableObj.ObjectSize.is_64_64:
                newSizeToSet = GreenBoxProportions[3];
                break;

        }

        VisualsForAltering_previewBoxSize.transform.localScale = new Vector3(newSizeToSet, newSizeToSet, 1);
    }

    public void OpenCategoriesMenu()
    {
        UI_MenuStart.SetActive(false);
        UI_Categories_Main_Part.SetActive(true);
    }
    public void backToCategories()
    {
        UI_Categories_Main_Part.SetActive(true); //back to main part

        UI_PlacableCellarItem.SetActive(false);
        UI_PlacableCellarItem_wallpapers.SetActive(false);
        UI_PlacableCellarItem_lights.SetActive(false);
        UI_PlacableCellarItem_misc.SetActive(false);
    }
    public void backToStartMenu()
    {
        UI_MenuStart.SetActive(true);

        UI_Categories_Main_Part.SetActive(false);
    }

    public void OpenScrollViewItems(GameObject whichView)
    {
        whichView.SetActive(true); //open scroll
        UI_Categories_Main_Part.SetActive(false); //close categories

        UI_lastSelectedScroll_area = whichView;
    }

    [SerializeField] private Animator UI_Fade_Animator;

    IEnumerator waitforMenuLoad(string sceneName)
    {
        UI_Fade_Animator.SetTrigger("Fade");

        yield return new WaitForSeconds(1.3f);

        SceneManager.LoadScene(sceneName);
    }

    public void loadMenu()
    {
        StartCoroutine(waitforMenuLoad("Menu"));
    }
}
