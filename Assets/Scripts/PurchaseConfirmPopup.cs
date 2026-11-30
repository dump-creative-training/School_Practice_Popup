using System;
using UnityEngine;
using UnityEngine.UI;

public class PurchaseConfirmPopup : MonoBehaviour
{
    [SerializeField] private Button okButton;
    [SerializeField] private Button cancelButton;

    public void Show(PurchaseConfirmPopupData data, Action onConfirm)
    {
        // Dataに応じたUIの更新処理

        okButton.onClick.AddListener(() =>
        {
            onConfirm?.Invoke();
            Hide();
        });

        cancelButton.onClick.AddListener(Hide);
    }

    private void Hide()
    {
        Destroy(gameObject);
    }
}


