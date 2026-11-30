using UnityEngine;
using UnityEngine.UI;

public class Presenter : MonoBehaviour
{
    [SerializeField] private Button purchaseButton;

    void Start()
    {
        purchaseButton.onClick.AddListener(() =>
        {
            int[] itemIds = new int[] { 1, 2, 3 };
            PurchaseConfirmPopupData data = new PurchaseConfirmPopupData(itemIds);
            PurchaseConfirmPopupUseCase.ShowPopup(data, () => Purchase(itemIds));
        });
    }

    private void Purchase(int[] itemIds)
    {
        // 購入処理
    }
}


