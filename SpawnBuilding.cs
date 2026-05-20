using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SpawnBuilding : MonoBehaviour
{
    public static int killCount;

    [SerializeField] private float curHp;
    [SerializeField] private float maxHp;

    public Image healthBarFill;
    public TextMeshProUGUI killCountText;

    private float nextTimeCheck = 1;
    [SerializeField] private int updateTime = 5;

    [SerializeField] private StatManager statManager;


    

    void Start() {

        gameObject.SetActive(true);
        maxHp = CalculatedMaxHp();

        killCount = 0;
        curHp = maxHp;

        UpdateUi();

    }

    // --- ระบบวนลูปทำดาเมจ และตรวจจับการพังของสิ่งปลูกสร้าง ---
    private void Update() {
        
  
        if (nextTimeCheck < Time.timeSinceLevelLoad) {

            DamageBuilding(); // สั่งหักเลือดตึก

            // ถ้าบ้านพัง (HP ต่ำกว่าหรือเท่ากับ 0)
            if (curHp <= 0) {

                killCount++;       // เพิ่มจำนวนตึกที่พังได้
                curHp = maxHp;      // รีเซ็ตเลือดบ้านหลังใหม่ให้เต็มร้อย

                UpdateUi();     // อัปเดตข้อความบนหน้าจอ

            }

            nextTimeCheck = Time.timeSinceLevelLoad + 1f / updateTime;
        }

        // อัปเดตแถบเลือด (Health Bar) บน UI ตลอดเวลา
        healthBarFill.fillAmount = curHp / maxHp;
        maxHp = CalculatedMaxHp();  // อัปเดตค่า Max HP ปัจจุบัน เผื่อมีการอัปเกรด

    }

    // --- ระบบรับพลังโจมตี ---
    private void DamageBuilding() {

        // ดึงค่าพลังโจมตีที่คำนวณเสร็จแล้วจาก StatManager มาหักลบพลังชีวิต
        curHp -= statManager.DamageToBuilding();

    }

    private float CalculatedMaxHp() {

        float sum = 200 * (Mathf.Pow(1.02f, killCount));

        return sum;
    }


    // hide building when kill count reached
    public void OnBossEngaged(bool showBuilding) {

        gameObject.SetActive(showBuilding);
        killCountText.gameObject.SetActive(showBuilding);

    }

    private void UpdateUi() {

        killCountText.text = "Building : " + (killCount + 1).ToString();

    }
}
