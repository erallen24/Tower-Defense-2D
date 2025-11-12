using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class TowerManager : Singleton<TowerManager>
{
    public TowerBtn towerBtnPressed{get; set;}
    public Tower towers{get;}
    [SerializeField] private GameObject controlsBanner;
    [SerializeField] private GameObject sellBanner;
    [SerializeField] private Button cancelBtn;
    [SerializeField] private Button confirmBtn;
    [SerializeField] private Text sellBannerLbl;
    [SerializeField] private Text controlsBannerLbl;
    [SerializeField] private TowerBtn castleBtn;
    [SerializeField] private TowerBtn knightBtn;
    [SerializeField] private TowerBtn rockBtn;

    private SpriteRenderer spriteRenderer;

    private List<Tower> TowerList = new List<Tower>();
    private List<Collider2D> BuildList = new List<Collider2D>();
    private Collider2D buildTile;
    private Collider2D towerToSell;

    public List<Tower> towerlist 
    {
        get
        {
            return TowerList;
        }
    }

     public List<Collider2D> buildlist
    {
        get
        {
            return BuildList;
        }
    }

    public GameObject ControlsBanner
    {
        get
        {
            return controlsBanner;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        buildTile = GetComponent<Collider2D>();
        towerToSell = GetComponent<Collider2D>();
        spriteRenderer.enabled = false;
        controlsBanner.SetActive(false);
        sellBanner.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
       if (Input.GetMouseButtonDown(0))
       {
            Vector2 worldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero);
            
            if (hit.collider.tag == "BuildSite" && towerBtnPressed)
            {
                buildTile = hit.collider;
                buildTile.tag = "BuildSiteFull";
                RegisterBuildSite(buildTile);
                PlaceTower(hit);
            }

            if (hit.collider.tag == "CTower")
            {
                towerBtnPressed = castleBtn;
                towerToSell = hit.collider;
                sellBanner.SetActive(true);
                sellBannerLbl.text = "Sell for " + towerBtnPressed.SellPrice;
            }
            else if (hit.collider.tag == "KTower")
            {
                towerBtnPressed = knightBtn;
                towerToSell = hit.collider;
                sellBanner.SetActive(true);
                sellBannerLbl.text = "Sell for " + towerBtnPressed.SellPrice;
            }
            else if (hit.collider.tag == "RTower")
            {
                towerBtnPressed = rockBtn;
                towerToSell = hit.collider;
                sellBanner.SetActive(true);
                sellBannerLbl.text = "Sell for " + towerBtnPressed.SellPrice;
            }
        }
    
            
       
       if (spriteRenderer.enabled)
            {
                FollowMouse ();
            }
    }

    public void RegisterBuildSite(Collider2D buildTag)
    {
        BuildList.Add(buildTag);
    }

 
    public void RegisterTower(Tower tower)
    {
        TowerList.Add(tower);
    }


    public void RenameTagsBuildSites()
    {
        foreach (Collider2D buildTag in BuildList)
        {
            buildTag.tag = "BuildSite";
        }
        BuildList.Clear();
    }

    public void DestroyAllTowers()
    {
        foreach (Tower tower in TowerList)
        {
            Destroy(tower.gameObject);
        }
        TowerList.Clear();
    }

    public void PlaceTower (RaycastHit2D hit)
    {
        if (!EventSystem.current.IsPointerOverGameObject() && towerBtnPressed != null)
        {
        Tower newTower = Instantiate(towerBtnPressed.TowerObject);
        newTower.transform.position = hit.transform.position;
        BuyTower(towerBtnPressed.TowerPrice);
        GameManager.Instance.AudioSource.PlayOneShot(SoundManager.Instance.TowerBuilt);
        RegisterTower(newTower);
        DisableDragSprite ();
        controlsBanner.SetActive(false);
        }
    }

    public void SellBtnPressed()
    {
        sellBanner.SetActive(false);
        SellTower(towerBtnPressed.SellPrice);
        Destroy(towerToSell.gameObject);
        towerBtnPressed = null;

    }

    public void CancelBtnPressed()
    {
        sellBanner.SetActive(false);
        towerBtnPressed = null;
    }

    public void BuyTower(int price)
    {
        GameManager.Instance.SubtractMoney(price);
    }

    public void SellTower(int reward)
    {
        GameManager.Instance.AddMoney(reward);
    }

    public void SelectedTower(TowerBtn towerSelected)
    {
        if(towerSelected.TowerPrice <= GameManager.Instance.TotalMoney)
        {
        towerBtnPressed = towerSelected;
        EnableDragSprite(towerBtnPressed.DragSprite);
        controlsBanner.SetActive(true);
        controlsBannerLbl.text = "Press 'esc' to Cancel";
        }
    }

    public void FollowMouse ()
    {
        transform.position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = new Vector2(transform.position.x, transform.position.y);
    }

    public void EnableDragSprite (Sprite sprite)
    {
        spriteRenderer.enabled = true;
        spriteRenderer.sprite = sprite;
    }

    public void DisableDragSprite ()
    {
        spriteRenderer.enabled = false;
        towerBtnPressed = null;
    }
}
