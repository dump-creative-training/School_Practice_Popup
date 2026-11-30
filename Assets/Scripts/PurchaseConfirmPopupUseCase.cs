using System;
using UnityEngine;

public static class PurchaseConfirmPopupUseCase
{
    public static void ShowPopup(PurchaseConfirmPopupData data, Action onConfirm)
    {
        GameObject prefab = ResourceManager.Instance.Load<GameObject>("ConfirmPurchase");
        GameObject obj = GameObject.Instantiate(prefab);
        PurchaseConfirmPopup popup = obj.GetComponent<PurchaseConfirmPopup>();
        popup.Show(data, onConfirm);
    }
}


