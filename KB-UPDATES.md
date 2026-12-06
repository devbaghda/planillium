# KB updates

Append only. Never edit or delete an entry. No secrets. The Obsidian session reads this file.
Format: `## YYYY-MM-DD title`, then Area, Before, After, Why, Secret changed.

## 6 Dec 2026 (2)
Area: Mac build. Before: app ad-hoc signed, Accessibility lost on every reinstall (window titles not recorded). After: tools/build-app.sh signs with the local Apple Development identity (falls back to ad-hoc with a warning). Why: permission is tied to the signature. Secret changed: none.

## 6 Dec 2026 (3)
Area: Mac Reports tables. Before: money figures clipped at the right. After: money columns wider. Why: Mac font is wider. Secret changed: none.

## 6 Dec 2026 (4)
Area: Mac app lifetime. Before: tray menu (Open/Pause/Quit), app gone after Quit. After: one click on the menu-bar icon opens the window; pause by clicking the status pill; LaunchAgent KeepAlive relaunches the app after quit/kill. To stop it: turn off start-at-login or use launchctl bootout. Secret changed: none.

## 6 Dec 2026 (5)
Area: Mac app. Before: Dock icon shown. After: menu-bar only (LSUIElement). Secret changed: none.

## 6 Dec 2026 (6)
Area: Mac Dock icon. Fix: activation policy set to Accessory at start-up (LSUIElement alone was overridden). Secret changed: none.

## 6 Dec 2026 (7)
Area: Mac menu-bar icon. Fix: one click opens the window (empty menu, Opening event; Avalonia never sends Clicked on Mac). Secret changed: none.
