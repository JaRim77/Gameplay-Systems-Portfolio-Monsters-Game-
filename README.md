# Unity Idle Clicker - Gameplay Modules

โปรเจคนี้เป็นผลงานการพัฒนาส่วน **Gameplay Mechanics** สำหรับเกม Idle Clicker โดยเน้นการสร้างระบบการจัดการ Object และสถานะพื้นฐานของเกม

##  ระบบที่ผมเป็นผู้พัฒนา (My Contributions)

ในโปรเจคนี้ ผมรับผิดชอบส่วนของ Gameplay Core ดังนี้:

### 1. Interaction & Input Handling
* **Click Action:** พัฒนาระบบรับ Input จากผู้เล่นเพื่อสั่งการทำงานของเกม (`ClickAction`)
* **Core Logic Controller:** เป็นตัวกลางในการอัปเดตสถานะเกมหลัก เพื่อให้ระบบอื่นๆ สามารถอ่านค่าสถานะไปใช้งานต่อได้

### 2. Spawn & Object Lifecycle Management
* **Dynamic Spawning:** พัฒนาระบบสุ่มเกิดของสิ่งปลูกสร้าง (Building Spawning) โดยใช้ `Random.Range` ร่วมกับระบบ Prefab ของ Unity
* **Spawn Control:** ควบคุมวงจรชีวิตของวัตถุ (Lifecycle) ตั้งแต่การ Spawn ไปจนถึงการลบหรือซ่อนวัตถุเมื่อเงื่อนไขครบ

### 3. Combat & State Management (Health System)
* **Health System:** พัฒนาระบบจัดการพลังชีวิตของสิ่งปลูกสร้าง (HP Management)
* **Real-time Feedback:** เชื่อมโยงระบบพลังชีวิตเข้ากับ UI Health Bar เพื่อให้ผู้เล่นเห็นสถานะที่เปลี่ยนแปลงแบบ Real-time
* **Trigger Events:** จัดการเงื่อนไขเมื่อวัตถุพัง (HP <= 0) เพื่อสั่งให้ระบบอื่นๆ ทำงานต่อ (เช่น เพิ่มจำนวนการทำลาย)

---

##  การใช้งาน
หากต้องการนำไปใช้งานต่อ สามารถเรียกใช้ Method หลักได้ทันที:
- `gameManager.PurchaseAction(int cost)`
- `spawnPoint.SpawnBuild()`

---
*หมายเหตุ: โค้ดส่วนนี้เป็นส่วนหนึ่งของระบบ Gameplay หลักที่พัฒนาขึ้นร่วมกับทีมงาน*
*Link FullProject: https://github.com/Ricebeater/Proj-Monster-Clicker *
