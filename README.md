# Sprout

> A cozy arcade game where you catch falling water drops to help a little plant grow before time runs out.

Name: Zehra Kemik · Student No: 240404029 · GitHub: ZehraKemik  
Unity version: 6000.3.13f1  
Figma board: https://www.figma.com/design/5H6s9V1fglz2SRLffcYekO/Untitled?node-id=0-1  

## 1. Concept
Sprout is a short, relaxing arcade game. A small plant sits at the bottom of the screen and water drops fall from the sky. The player moves a watering can left and right to catch the drops. Every drop makes the plant grow. Dirty drops must be avoided because they cost a life. The goal is to grow the plant into a flower before the timer ends.

## 2. Core Mechanic
- The player: moves a watering can left/right and catches falling water drops
- Win when: 20 clean drops are collected before the time runs out
- Lose when: the 60-second timer ends or lives reach 0 (3 lives, a dirty drop costs 1 life)

## 3. Controls
| Key / Input | Action |
|---------------|----------|
| A / D or Left / Right arrows | Move the watering can |
| ESC | Pause / Resume |
| Mouse click | Press UI buttons |

## 4. UI Vision
- **Feel:** calm, soft and friendly, with bouncy animations so every click feels good.
- **Inspiration:** *Stardew Valley* (warm, cozy colours and a wooden-panel feeling), *Alto's Odyssey* (clean HUD with very little text), *Cut the Rope* (playful, bouncy buttons and clear icons).
- **Helping the player:** the HUD shows score, time and lives with big icons, so the player understands the situation at a glance. The plant grows on screen as the score goes up, which shows progress without reading numbers.

## 5. Style Guide
| | |
|---|---|
| Font(s) | Fredoka (titles), Nunito (body text). Both support ç, ğ, ı, ö, ş, ü |
| Colours | #2F5D50 (background), #A8D5A2 (leaf green), #FFF4D6 (cream, panels), #F6B93B (buttons), #4A90B8 (water blue) |
| Button style | Rounded, 9-sliced, cream fill with a dark green outline |
| Reference resolution | 1920 × 1080, Match 0.5 |

## 6. Project Structure
```
Assets/
  Scenes/    Splash, MainMenu, Game
  Scripts/
  Art/UI/
  Fonts/
  Prefabs/
  Audio/
```

- Scenes in Build order: 0 Splash · 1 MainMenu · 2 Game
- Naming: PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_Play.png`, `PauseMenu.cs`)

## 7. Screen List
| # | Screen | What's on it | Goes to | Status |
|---|------------------|------------|----------|----------|
| 1 | Splash | Logo, loading bar | Main Menu (auto) | Done |
| 2 | Main Menu | Title, Play, Settings, Quit | Game, Settings | In Unity |
| 3 | Settings | Volume slider, music toggle, quality dropdown, Back | Main Menu / Pause | Done |
| 4 | Game HUD | Score, time, lives, Pause button | Pause, Game Over | Planned |
| 5 | Pause | Resume, Settings, Main Menu | Game, Settings, Main Menu | Planned |
| 6 | Game Over / Win | Result, score, Restart, Main Menu | Game, Main Menu | Planned |

Status: Planned / Wireframed / In Unity / Done

## 8. Juice List
| # | Where | Effect | Trigger | DOTween | Status |
|---|----------|---------|-----------|---------------|----------|
| 1 | Main Menu buttons | Punch scale | Click | DOPunchScale | Done |
| 2 | Title | Breathing | Always (loop) | DOScale + Yoyo | Done |
| 3 | Splash logo | Scale up + fade in | Scene start | DOScale (OutBack), DOFade | Done |
| 4 | Splash bar | Fill, then punch when full | After logo | DOFillAmount, DOPunchScale | Done |
| 5 | Splash screen | Fade out, then Main Menu opens | Bar full | DOFade | Done |
| 6 | Settings panel | Pop + fade in; faster fade/shrink on close | Settings / Back click | DOScale (OutBack, InQuad), DOFade | Done |
| 7 | Score text | Pop | Score changes | DOPunchScale | Planned |
| 8 | Game Over panel | Scale in + fade | Game ends | DOScale, DOFade | Planned |
| 9 | Lives icons | Shake | Life lost | DOShakePosition | Planned |

## 9. Playtest
I could not attend class on 17 December, so I ran the playtest remotely: I sent a screen recording of the game (Splash, Main Menu, Settings) to three classmates and asked for their feedback by message.

| Tester | What confused / bothered them | What they liked |
|---|---|---|
| Zeynep Akbayır | Did not like the orange and green colour mix on the loading screen | Loved the green colour |
| Beyza Özbek | Did not like that the loading bar moved in visible steps (pixel by pixel) | Liked it and found it successful |
| Ilgın Gülünay | Found nothing she disliked | Liked it overall |

What I changed after the test:
- Loading bar colours: the orange fill on a cream bar clashed with the green style. The fill is now leaf green (#A8D5A2) on a dark green track (#1F4036), matching the palette.
- Loading bar movement: the fill now uses a constant (Linear) speed instead of speeding up and slowing down, to look smoother.

## 10. AI Use
- Claude (Anthropic): helped with GitHub/Unity repository setup, drafted the first version of this README, drafted the DOTween scripts `ButtonPunch.cs` and `TitleBreathe.cs`, and wrote the Stage 2 scripts `SplashController.cs`, `SettingsPanel.cs`, `SceneLoader.cs` and the editor builder `SplashSettingsBuilder.cs`. The playtest feedback comes from my classmates; the fixes were applied with Claude's help.

## 11. Credits & Licences
- DOTween (Demigiant): https://dotween.demigiant.com/ , free version, used under the DOTween licence
- Fredoka font: https://fonts.google.com/specimen/Fredoka , SIL Open Font License 1.1
- Nunito font: https://fonts.google.com/specimen/Nunito , SIL Open Font License 1.1
- Moodboard references (screenshots used for study only, all rights belong to their owners): Stardew Valley (ConcernedApe), Alto's Odyssey (Snowman), Cut the Rope (ZeptoLab), Animal Crossing (Nintendo), mobile settings popup UI and pixel UI kit
