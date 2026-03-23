# Lab-C9 – Unity Save/Load System
---

# 🧪 Lab 1 – Passing Data giữa Scene

## Mô tả

Sử dụng biến `static` để truyền dữ liệu (Score) từ Scene Menu sang Scene Game.

## Kết quả

* Dữ liệu được truyền thành công giữa 2 scene

## 📸 Minh chứng

<img width="1919" height="1015" alt="image" src="https://github.com/user-attachments/assets/17c699ab-1217-4dcd-8491-d434b1712c43" />

---

# 🧪 Lab 2 – DontDestroyOnLoad

## Mô tả

Sử dụng `DontDestroyOnLoad()` để giữ GameManager không bị xoá khi chuyển scene.

## Kết quả

* GameManager vẫn tồn tại sau khi chuyển scene

## 📸 Minh chứng

<img width="1919" height="1019" alt="image" src="https://github.com/user-attachments/assets/be788768-0114-47fc-90ce-15e573dd759a" />

---

# 🧪 Lab 3 – PlayerPrefs

## Mô tả

Sử dụng `PlayerPrefs` để lưu và đọc HighScore.

## Kết quả

* Dữ liệu vẫn giữ nguyên sau khi tắt game

## 📸 Minh chứng

<img width="1919" height="1017" alt="image" src="https://github.com/user-attachments/assets/dbc0bfda-2f08-4742-99b4-75a3709d0572" />

---

# 🧪 Lab 4 – JSON Serialization

## Mô tả

Chuyển object (PlayerData) thành JSON và ngược lại.

## Kết quả

* JSON được tạo và parse thành công

## 📸 Minh chứng

<img width="1919" height="1022" alt="image" src="https://github.com/user-attachments/assets/70209880-afc8-41a5-855d-63bce9f16ae7" />

---

# 🧪 Lab 5 – ScriptableObject

## Mô tả

Tạo ScriptableObject để lưu cấu hình game (playerSpeed, enemyCount).

## Kết quả

* Dữ liệu không bị reset khi chạy game

## 📸 Minh chứng

<img width="1919" height="1024" alt="image" src="https://github.com/user-attachments/assets/5d5617ea-1f94-418f-af95-cd698d8c796e" />

---

# 🧪 Lab 6 – File Save System

## Mô tả

Sử dụng JSON + System.IO để lưu dữ liệu vào file.

## Cách hoạt động

* Save: Object → JSON → File
* Load: File → JSON → Object

## Kết quả

* Dữ liệu được lưu và load thành công sau khi restart game

## 📸 Minh chứng

<img width="1919" height="1012" alt="image" src="https://github.com/user-attachments/assets/d10475d2-20b0-40e8-a1ef-b4e2e10c710d" />

---

