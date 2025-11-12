using UnityEngine;

public class TowerBtn : MonoBehaviour
{
   [SerializeField] private Tower towerObject;
   [SerializeField] private Sprite dragSprite;
   [SerializeField] private int towerPrice;
   [SerializeField] private int sellPrice;

   public int TowerPrice
   {
    get
    {
        return towerPrice;
    }
   }

    public int SellPrice
    {
    get
    {
        return sellPrice;
    }
    }
    
   public Sprite DragSprite
   {
    get
    {
        return dragSprite;
    }
   }

   public Tower TowerObject
   {
    get
    {
        return towerObject;
    }
   }
}


