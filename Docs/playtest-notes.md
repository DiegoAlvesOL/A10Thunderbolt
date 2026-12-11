# Playtest Notes: A-10 Thunderbolt

## Self-test session

| Field | Value |
|---|---|
| Tester | Diego Alves de Oliveira |
| Date | 11/12/2026|
| Unity version | 6000.6.2f1 |
| Game view | 480x800 |

## Checklist

Result: PASS or FAIL. For each FAIL, write the bug number.

| # | Area | Check | Result |
|---|---|---|---|
| 1 | Menu | Play loads the Gameplay scene | PASS|
| 2 | Menu | How to Play opens and Back closes it | PASS|
| 3 | Menu | No text is cut off | PASS|
| 4 | Menu | Quit writes a message to the Console | FAIL (bug 1)|
| 5 | Player | A moves left and D moves right | PASS|
| 6 | Player | The plane stops at both screen edges without shaking | PASS|
| 7 | Player | Auto fire works and bullets do not pile up in the Hierarchy | PASS|
| 8 | Background | The sea scrolls with no gaps or jumps | PASS|
| 9 | Enemies | Straight and zigzag discs move and shoot | PASS|
| 10 | Enemies | Zigzag discs stay inside the screen | PASS|
| 11 | Enemies | A disc that leaves the bottom returns to the top | PASS|
| 12 | Combat | A player bullet destroys a disc and disappears | PASS|
| 13 | Stamina | An enemy bullet removes 25% and the HUD updates | PASS|
| 14 | Stamina | Touching a disc ends the game | PASS|
| 15 | Pickup | G restores 25% and never goes above 100% | PASS|
| 16 | Waves | All 5 waves run and difficulty increases | PASS|
| 17 | Waves | A winning run lasts at least 5:00 | PASS|
| 18 | End | Victory screen appears after the last disc is destroyed | PASS|
| 19 | End | Game Over screen appears at 0% stamina | PASS|
| 20 | End | Movement, shooting and spawning stop on both end screens | PASS|
| 21 | Loop | Play Again starts with full stamina and wave 1 | PASS|
| 22 | Loop | Main Menu and Play again, 3 times in a row, with no leftover objects | PASS|
| 23 | Console | No red errors during a full victory run | PASS|
| 24 | Console | No red errors during a full defeat run | PASS|

## Bugs

Severity: Critical (crash, red error or blocks finishing the game), Minor (everything else).
Status: Open, Fixed or Won't fix.

| # | Description | Steps to reproduce | Severity | Status |
|---|---|---|---|---|
| 1 | The QUIT button does nothing: no message appears in the Console and the game does not close | Open MainMenu, press Play, click QUIT, check the Console | Minor | Open |

## Observations

Anything that felt strange, unfair or confusing, even if it is not a bug.