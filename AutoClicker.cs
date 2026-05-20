using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AutoClicker : MonoBehaviour {

    [Header("Components")]
    [SerializeField] private TextMeshProUGUI autoClickerLevel;
    [SerializeField] private TextMeshProUGUI autoClickerPrice;
    [SerializeField] private TextMeshProUGUI autoClickerIncomeInfo;
    public Button button;

    [Header("Auto Clickers Value")]
    public float upgradePriceMultiplier;
    public float upgradePricePlus;
    public float tierMultiplier;
    public float tierPlus;

    [Header("Game Manager")]
    public GameManager gameManager;
    [SerializeField] private StatManager statManager;

    private int level = 0;

    private void Start() {
        UpdateUI();
    }

    public int CalculatePrice() {
        int price = Mathf.RoundToInt((Mathf.Pow(level,2) * upgradePriceMultiplier) + upgradePricePlus);
        return price;
    }
    public float CalculateDnaPerSecound() {
        if(level <= 0) {
            return 0;
        } else {
            return ((tierMultiplier * level)*2) + tierPlus;
        }
        
    }
    public void ClickAction() {
        int price = CalculatePrice();
        bool purchaseSucess = gameManager.PurchaseAction(price);
        if (purchaseSucess) {
            level++;
            UpdateUI();
        }
    }

    public void UpdateUI() {

        autoClickerLevel.text = "lv. " + level.ToString();
        autoClickerPrice.text = CalculatePrice().ToString();
        autoClickerIncomeInfo.text = CalculateDnaPerSecound().ToString() + " /s";
        
        bool canAfford = GameManager.moneyCount >= CalculatePrice();
        button.interactable = canAfford;
    }
}
