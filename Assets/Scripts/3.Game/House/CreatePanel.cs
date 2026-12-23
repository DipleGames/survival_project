using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CreatePanel : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI itemName;
    [SerializeField] Image itemImage;
    [SerializeField] Transform itemMaterialSlot;
    [SerializeField] GameObject createMaterialSlotPrefab;
    [SerializeField] TextMeshProUGUI createCountText;
    [SerializeField] Transform createItemListParent;
    [SerializeField] GameObject createItemSlotPrefab;
    [SerializeField] GameObject CreateSuccessPanel;
    [SerializeField] InvenControl invenControl;
    ItemManager itemManager;

    Item item;

    int createCount = 1;
    bool canCreate = false;

    Acquisition acquisition;

    int createType = 0;

    private void Awake()
    {
        itemManager = ItemManager.Instance;
        createCountText.text = $"제작 개수:\t{createCount}";
    }

    private void OnEnable()
    {
        invenControl.isUIActive = true;
        createType = 0;

        UpdateCreateItemList(createType);
    }

    private void OnDisable()
    {
        invenControl.isUIActive = false;
    }
    public void SetCreateAcquisition(Acquisition acquisition)
    {
        this.acquisition = acquisition;
    }

    public void SelectCreateItemType(int num)
    {
        createType = num;

        UpdateCreateItemList(createType);
    }

    public void UpdateCreateItemList(int createType)
    {
        Item[] createItemList = itemManager.itemDatas
            .Where(x => x.AcquisitionList.Contains(acquisition) && x.NeedMaterials.Count > 0)
            .Where(x => GetCreateTab(x.Type) == createType)
            .ToArray();

        for (int i = 0; i < createItemListParent.childCount; i++)
            createItemListParent.GetChild(i).gameObject.SetActive(false);

        for (int i = 0; i < createItemList.Length; i++)
        {
            Item selected = createItemList[i];
            GameObject row = i < createItemListParent.childCount
                ? createItemListParent.GetChild(i).gameObject
                : Instantiate(createItemSlotPrefab, createItemListParent);

            row.SetActive(true);

            Button button = row.transform.Find("Button").GetComponent<Button>();
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() =>
            {
                item = selected;
                SetCreateItemPanelInfo();
            });

            row.transform.Find("ItemImage").GetComponent<Image>().sprite = ItemData.LoadIcon(selected.ImageId);
            row.transform.Find("ItemName").GetComponent<TextMeshProUGUI>().text = selected.ItemName;
        }

        item = createItemList.FirstOrDefault();
        SetCreateItemPanelInfo();
    }

    private static int GetCreateTab(ItemType type)
    {
        return type switch
        {
            ItemType.Weapon => 0,
            ItemType.Consumable => 1,
            ItemType.Tool => 2,
            _ => 3
        };
    }

    public void SetCreateItemPanelInfo()
    {
        if (item == null)
        {
            canCreate = false;
            itemName.text = "제작 가능한 아이템이 없습니다.";
            itemImage.sprite = null;
            itemImage.enabled = false;

            for (int i = 0; i < itemMaterialSlot.childCount; i++)
                itemMaterialSlot.GetChild(i).gameObject.SetActive(false);

            return;
        }

        itemImage.enabled = true;
        itemName.text = item.ItemName;
        itemImage.sprite = ItemData.LoadIcon(item.ImageId);

        canCreate = true;

        int index = 0;

        for(int i = 0; i< itemMaterialSlot.childCount; ++i)
            itemMaterialSlot.GetChild(i).gameObject.SetActive(false);

        foreach (var material in item.NeedMaterials)
        {
            GameObject materialPrefab = null;

            if (itemMaterialSlot.childCount <= index)
                materialPrefab = Instantiate(createMaterialSlotPrefab, itemMaterialSlot);
            else
            {
                materialPrefab = itemMaterialSlot.GetChild(index).gameObject;
                materialPrefab.SetActive(true);
            }

            materialPrefab.transform.Find("MatImage").GetComponent<Image>().sprite = ItemData.LoadIcon(ItemManager.Instance.idByMaterialType[material.Key]);
            TextMeshProUGUI countText = materialPrefab.transform.Find("Count").GetComponent<TextMeshProUGUI>();
            int haveItemAmount = !itemManager.haveItems.ContainsKey(itemManager.idByMaterialType[material.Key]) ? 0 : itemManager.haveItems[itemManager.idByMaterialType[material.Key]];
            countText.text = $"{material.Value * createCount} / {haveItemAmount}";
            countText.color = haveItemAmount < material.Value * createCount ? Color.red : Color.white;

            if (canCreate)
                canCreate = haveItemAmount >= material.Value * createCount;

            index++;
        }
    }

    public void UpDownCreateCount(int num)
    {
        createCount += num;

        if (createCount < 1)
        {
            createCount = 1;
            return;
        }

        SetCreateItemPanelInfo();
        createCountText.text = $"제작 개수:\t{createCount}";
    }

    public void CreateItem()
    {
        ItemActionController actions = GetComponentInParent<ItemActionController>(true);

        if (!canCreate || actions == null || !actions.TryCraft(item, createCount))
            return;

        SetCreateItemPanelInfo();

        CreateSuccessPanel.transform.Find("BackPanel/ItemImage").GetComponent<Image>().sprite = ItemData.LoadIcon(item.ImageId);
        CreateSuccessPanel.transform.Find("BackPanel/CreateCount").GetComponent<TextMeshProUGUI>().text = $"{item.ItemName}\n{createCount}개 제작";
        CreateSuccessPanel.SetActive(true);
    }

    public void CreateItem(Item item)
    {
        GetComponentInParent<ItemActionController>(true)?.TryCraft(item, 1);
    }
}
