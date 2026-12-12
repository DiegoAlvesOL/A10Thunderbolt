# Playtest Notes: A-10 Thunderbolt

## Self-test session

| Field | Value |
|---|---|
| Tester | Diego Alves de Oliveira |
| Date | 11/12/2026 |
| Unity version | 6000.6.2f1 |
| Game view | 480x800 |

## Checklist

Result: PASS or FAIL. For each FAIL, write the bug number.

| # | Area | Check | Result |
|---|---|---|---|
| 1 | Menu | Play loads the Gameplay scene | PASS |
| 2 | Menu | How to Play opens and Back closes it | PASS |
| 3 | Menu | No text is cut off | PASS |
| 4 | Menu | Quit writes a message to the Console | PASS |
| 5 | Player | A moves left and D moves right | PASS |
| 6 | Player | The plane stops at both screen edges without shaking | PASS |
| 7 | Player | Auto fire works and bullets do not pile up in the Hierarchy | PASS |
| 8 | Background | The sea scrolls with no gaps or jumps | PASS |
| 9 | Enemies | Straight and zigzag discs move and shoot | PASS |
| 10 | Enemies | Zigzag discs stay inside the screen | PASS |
| 11 | Enemies | A disc that leaves the bottom returns to the top | PASS |
| 12 | Combat | A player bullet destroys a disc and disappears | PASS |
| 13 | Stamina | An enemy bullet removes 25% and the HUD updates | PASS |
| 14 | Stamina | Touching a disc ends the game | PASS |
| 15 | Pickup | G restores 25% and never goes above 100% | PASS |
| 16 | Waves | All 5 waves run and difficulty increases | PASS |
| 17 | Waves | A winning run lasts at least 5:00 | PASS |
| 18 | End | Victory screen appears after the last disc is destroyed | PASS |
| 19 | End | Game Over screen appears at 0% stamina | PASS |
| 20 | End | Movement, shooting and spawning stop on both end screens | PASS |
| 21 | Loop | Play Again starts with full stamina and wave 1 | PASS |
| 22 | Loop | Main Menu and Play again, 3 times in a row, with no leftover objects | PASS |
| 23 | Console | No red errors during a full victory run | PASS |
| 24 | Console | No red errors during a full defeat run | PASS |

## Bugs

Severity: Critical (crash, red error or blocks finishing the game), Minor (everything else).
Status: Open, Fixed or Won't fix.

| # | Description | Steps to reproduce | Severity | Status |
|---|---|---|---|---|
| 1 | The QUIT button did nothing in the first self-test: no message appeared in the Console | Open MainMenu, press Play, click QUIT, check the Console | Minor | Fixed |
| 2 | The How to Play screen did not say that A and D are keyboard keys, so the tester did not know how to move the plane | Open the game, read only How to Play, and try to move the plane | Minor | Fixed |

## External playtest

### Session 1: Laraine

| Field | Value |
|---|---|
| Tester | Laraine (a friend of mine) |
| Date | 11/12/2026 |
| Duration | [2 mins] |
| Setup | Played on the developer's Mac, in the Unity Editor, with only the How to Play screen as guidance |
| Media | None |

**What happened**

On her first run, Laraine did not know how to move the plane. The developer answered that the keys are on the keyboard, which goes against the rule of not explaining the game during the session.

**Quotes**

> "On the screen, where are A and D? What should I do?"

> "Ah, if that information was in How to Play, it would be better."

After the change, she read the new text and said it explains better.

**Problem found**

How to Play did not say that A and D are keyboard keys, so a first-time player could not tell how to control the plane.

**Change made**

The controls text in How to Play was changed from the old version to:

```
CONTROLS
On the keyboard, press the following keys:
A: move left
D: move right
```

See Bug 2.

### Session 2: David

| Field | Value |
|---|---|
| Tester | David (Laraine's son) |
| Date | 11/12/2026 |
| Duration | 4 minutes 37 seconds |
| Setup | Played on the developer's Mac, in the Unity Editor, with only the How to Play screen as guidance [old or new text] |
| Media | `Docs/playtest-media/session2-david`: photo of David playing (hands and laptop screen only, taken with permission) |

**What happened**

David had no trouble moving the plane and finished the game with a win.

**Quote**

> "Good fun and retro vibes."

**Feedback** (paraphrased, not a verbatim quote)

David suggested adding the word "Controls" as a heading before A and D, with a line below telling the player to press the A and D keys to move the plane.

**Change made**

The How to Play text already follows this structure: a CONTROLS heading followed by the keys (see Bug 2).

## Observations