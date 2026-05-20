using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dnaCountText;
    [SerializeField] private TextMeshProUGUI dnaPerSecText;
    [SerializeField] private AutoClicker[] autoClickerUpgrades;

    [SerializeField] private LabUpgrade labUpgrade;

    [SerializeField] private StatManager statManager;

    public static float dnaCount;
    public static float moneyCount;

    public int dnaPerClick = 10;
    private float nextTimeCheck = 1;
    private float lastIncomeValue;
    [SerializeField] private int updateTime = 5;

    private void Start() {
        UpdateUI();
    }

    private void Update() {
        if(nextTimeCheck < Time.timeSinceLevelLoad) {
            IdleCalculate();
            labUpgrade.UpdateUI();
            nextTimeCheck = Time.timeSinceLevelLoad + 1f/updateTime;
        }
    }

    // === ระบบทำเงินอัตโนมัติ (Idle / Auto Clicker) ===
    private void IdleCalculate() {
        float sum = 0;
        // วนลูปดึงรายได้จาก Auto Clicker ทุกตัวที่ผู้เล่นอัปเกรดไว้
        foreach (var autoClicker in autoClickerUpgrades) {
            sum += autoClicker.CalculateDnaPerSecound();
            autoClicker.UpdateUI();
        }
        lastIncomeValue = sum;
        dnaCount += sum / updateTime;
        UpdateUI();
    }

    // สั่งเพิ่ม DNA ทันทีเมื่อผู้เล่นกดคลิกที่หน้าจอ
    public void ClickAction() {
        dnaCount += labUpgrade.CalculateDnaPerClick();
        UpdateUI();
    }
    // ระบบส่วนกลางสำหรับตรวจสอบและหักเงินเมื่อผู้เล่นกดซื้อของ
    public bool PurchaseAction(int cost) {
        if(GameManager.moneyCount >= cost) {
            GameManager.moneyCount -= cost;   // หักเงินสำเร็จ
            UpdateUI();                       // สั่งอัปเดต UI หน้าหลัก
            statManager.UpdateUI();           // สั่งอัปเดต UI หน้าสถิติ
            return true;                      // ส่งสัญญาณกลับไปบอกร้านค้าว่า "ผ่าน"
        } else { 
            return false;                     // ส่งสัญญาณบอกว่า "เงินไม่พอ"
        }
    }

    public void UpdateUI() {
        dnaCountText.text = Mathf.RoundToInt(dnaCount).ToString();
        dnaPerSecText.text = lastIncomeValue.ToString() + " /sec"; 
    }

    public Image testTubePopUp;

    private void ClickPopUpAnimation() {

        Image.Instantiate(testTubePopUp);
    }
}
