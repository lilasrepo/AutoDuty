# AutoDuty（繁中服移植版）

自動完成副本，支援親信戰友、任務輔助、冒險者分隊、多變迷宮與一般副本。

這是 [erdelf/AutoDuty](https://github.com/erdelf/AutoDuty) 的非官方移植版，供繁體中文版 FFXIV 使用。所有插件的安裝方式和說明請看[插件總覽](https://github.com/lilasrepo/DalamudPlugins#readme)。

## 功能

- 自動尋路並完成整個副本
- 可設定重複次數
- 可在每輪之間處理修理、分解、僱員等雜務

## 搭配的插件

| 插件 | 用途 | 必要 |
|---|---|---|
| [Boss Mod](https://github.com/lilasrepo/ffxiv_bossmod) | 處理首領機制 | 是 |
| [vnavmesh](https://github.com/lilasrepo/ffxiv_navmesh) | 自動尋路 | 是 |
| [Wrath Combo](https://github.com/lilasrepo/WrathCombo) 或 Boss Mod 內建的自動循環 | 自動施放技能，擇一即可 | 是 |

## 安裝

1. 在遊戲內輸入 `/xlsettings`，切到「實驗性功能」分頁。
2. 在「自訂插件存放庫」貼上下面的網址，按 **+**，再儲存。

   ```
   https://raw.githubusercontent.com/lilasrepo/DalamudPlugins/main/pluginmaster.json
   ```

3. 輸入 `/xlplugins`，搜尋 **AutoDuty** 並安裝。

## 使用方式

先裝好需要搭配的插件，再輸入 `/ad` 開啟視窗，選擇副本後開始。

| 指令 | 說明 |
|---|---|
| `/ad` | 開啟主視窗（也可以用 `/autoduty`） |
| `/ad cfg` | 開啟設定 |
| `/ad start` | 人在副本裡時開始執行 |
| `/ad stop` | 全部停止 |
| `/ad pause` | 暫停 |
| `/ad resume` | 繼續 |
| `/ad overlay` | 開啟懸浮視窗 |

## 繁中版差異

- 「執行時停用 3D 渲染」選項沒有作用。
- 介面語言要在插件自己的設定裡選，不會跟著 Dalamud 切換：選「zh-TW」。

## 問題回報

請到 [DalamudPlugins 的 Issues](https://github.com/lilasrepo/DalamudPlugins/issues) 回報，**不要回報給原作者**。

## 原作者與授權

- 原作者：Herculezz、erdelf
- 原始 repo：[erdelf/AutoDuty](https://github.com/erdelf/AutoDuty)
- 授權依原始 repo 為準，著作權屬於原作者。
- 使用第三方插件可能違反遊戲規範，請自行評估並承擔風險。

---

**English**: Unofficial port of [erdelf/AutoDuty](https://github.com/erdelf/AutoDuty) for the Traditional Chinese FFXIV client. All original work belongs to its authors. Please report problems with this port [here](https://github.com/lilasrepo/DalamudPlugins/issues), not to the original authors.
