# HW8 – Cat Cloud Jump

## 專案介紹

本次作業使用 Unity 6 製作一個基於 Physics 的 2D
平台跳躍遊戲。玩家需要控制貓咪左右移動及跳躍，
利用不同高度的雲朵平台一路向上，最後抵達終點旗。

為了增加遊戲的挑戰性，每朵雲在玩家踩到後，
會於三秒後掉落，因此玩家必須在有限時間內
跳到下一個平台。如果玩家掉出畫面，遊戲會
自動重新開始。

## GitHub 連結

https://github.com/YICHING13/1151VR-HW8-414262363-wyc

## YouTube 影片連結



## 一、製作流程

1. 建立 Unity 2D 專案，匯入貓咪、雲朵、
   旗子及背景圖片等素材。

2. 建立遊戲場景，調整背景及角色的位置、
   大小與顯示順序。

3. 為玩家加入 Rigidbody 2D 與 Circle Collider 2D，
   將 Gravity Scale 設為 3，並限制 Z 軸旋轉，
   避免角色在碰撞時翻倒。

4. 撰寫 PlayerController.cs，利用 Rigidbody 2D
   控制角色左右移動，並使用 AddForce 實現跳躍，
   同時依照移動方向翻轉角色。

5. 為雲朵加入 Box Collider 2D、Rigidbody 2D
   及 Platform Effector 2D，使玩家可以從下方
   穿過雲朵，並從上方站在平台上。

6. 撰寫 FallingCloud.cs，讓雲朵在玩家碰撞後
   等待三秒，再將 Rigidbody 2D 的 Body Type
   從 Kinematic 改為 Dynamic，使雲朵自然掉落。

7. 複製雲朵並調整位置，建立八個不同高度的
   平台，形成完整的跳躍關卡。

8. 使用多張貓咪走路圖片建立 Walk Animation，
   並透過 Animator 控制角色移動時播放動畫。

9. 撰寫 CameraController.cs，使相機的 Y 軸
   座標跟隨玩家上升，並讓背景跟隨相機移動。

10. 在最高處設置終點旗，加入 Box Collider 2D
    並勾選 Is Trigger，當玩家碰到旗子時，
    自動切換至 ClearScene。

11. 建立過關畫面並撰寫 ClearController.cs，
    讓玩家點擊畫面後重新開始遊戲。

12. 進行遊戲測試，調整跳躍力、平台距離及
    碰撞設定，使遊戲操作更加順暢。

## 二、相關操作

- **左方向鍵（←）：** 向左移動。
- **右方向鍵（→）：** 向右移動。
- **Space：** 控制角色跳躍。
- **踩到雲朵：** 雲朵於三秒後自動掉落。
- **掉出畫面：** 自動重新開始遊戲。
- **碰到終點旗：** 進入過關畫面。
- **滑鼠左鍵：** 點擊過關畫面重新開始。

## 三、使用技術

- Unity 6
- C#
- Rigidbody 2D
- Circle Collider 2D
- Box Collider 2D
- Platform Effector 2D
- Animator
- Coroutine
- SceneManager
- TextMeshPro

## 四、AI 輔助說明

本次作業使用 ChatGPT 協助撰寫及修改 C# 程式碼，
並協助排除 Unity 中的程式錯誤與物理碰撞問題。
場景配置、素材匯入、物件設定及遊戲測試皆由本人
操作完成。
