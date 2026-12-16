# Let Slice! - Game Design Document

**Faculty of Digital Engineering**  
**Department of Computer Science**  
**Specialized in Software Engineering**  
**Final Project Game Design Document**

| Field | Details |
| :--- | :--- |
| **Student Name** | Khy Chhoungech, Hon Niza, Ly Sophearak, Long Sotheara |
| **Project Title** | Let Slice! |
| **Started Date** | 02/12/2026 |
| **Ended Date** | 23/12/2026 |

---

## Table of Contents

1. [Game Overview](#1-game-overview)
2. [Story & Setting](#2-story--setting)
3. [Game Structure](#3-game-structure)
4. [Core Gameplay](#4-core-gameplay)
5. [Gameplay Flow](#5-gameplay-flow)
6. [Art Direction](#6-art-direction)
7. [Audio](#7-audio)
8. [Technical Requirements](#8-technical-requirements)
9. [Scope](#9-scope)

---

## 1. Game Overview

* **Game Title:** Let's Slice! 3D
* **Game Genre:** 3D Arcade / Casual
* **Target Audience:** Casual players and players who enjoy simple, fast-paced arcade games.
* **Game Mode:** Single-player

---

## 2. Story & Setting

### Story
Let's Slice! 3D does not focus on a complex storyline. Instead, it provides a casual arcade experience where players challenge themselves to achieve the target score by slicing as many fruits as possible.

### Game Setting
The game takes place in a simple 3D environment where fruits and bombs are launched into the air. The background and play area will be designed to keep the player's attention focused on the objects being launched.

### Main Challenge
Players must slice fruits accurately while avoiding bombs. As the game progresses, objects move faster, making it increasingly difficult to react and avoid mistakes.

---

## 3. Game Structure

1. Control
2. Scoring

---

## 4. Core Gameplay

### Player Controls
* **Mouse Movement:** Move the mouse to control the slicing direction.
* **Mouse Click and Drag:** Create a slicing movement across the screen.
* **UI Buttons:** Start, restart, and navigate between game screens.

### Core Mechanics
1. **Fruit Spawning:** Fruits are randomly spawned from different positions near the bottom of the play area.
2. **Fruit Launching:** Fruits are launched upward at different angles and speeds.
3. **Fruit Slicing:** When the player's mouse swipe intersects a fruit, it is sliced into two halves.
4. **Scoring System:** Successfully slicing a fruit increases the player's score.
5. **Bomb Mechanic:** Bombs are spawned alongside fruits. Slicing or hitting a bomb immediately ends the game.
6. **Missed Fruit System:** Fruits that fall without being sliced count as missed fruits.
7. **Difficulty Progression:** The spawning pace or launch speed gradually increases as the player's score or game progress increases.

### Scoring System
* Each successfully sliced fruit awards points.
* The score increases based on the number of fruits sliced.
* The target score is **100 points**.
* The game is won when the player reaches the target score.

### Win and Lose Conditions
* **Win Condition:**
  * Reach a total score of 100 points.
* **Lose Conditions:**
  * Hit or slice a bomb.
  * Miss five fruits.

When the player wins or loses, the game displays an end screen showing the final score and an option to restart.

---

## 5. Gameplay Flow

The game follows a simple flow from the main menu to the gameplay and finally to the result screen.

### Game Flow

#### 1. Main Menu
* Display the game title.
* Provide a Play button.
* Provide an Exit button.

#### 2. Gameplay
* Start spawning fruits and bombs.
* Allow players to slice fruits using the mouse.
* Update the score when fruits are sliced.
* Track the number of missed fruits.
* Gradually increase the game difficulty.
* Check the win and lose conditions.

#### 3. End / Result Screen
* Display the final score.
* Display the result (Victory or Game Over).
* Provide a Restart button.
* Provide a Main Menu button.

### Gameplay Flow Diagram
* If the score reaches **100** → **Victory Screen**.
* If the player hits a bomb or misses five fruits → **Game Over Screen**.

Both result screens provide options to restart or return to the main menu.

---

## 6. Art Direction

### Visual Style
The game will use a colorful, clean, and simple 3D art style. Fruits should have recognizable shapes and colors as real fruits so players can easily identify them during gameplay.

### Main Visual Elements
* **Fruits:** Different fruit models, including apples, oranges, watermelons, bananas, and other fruit types.
* **Fruit Sliced:** Each fruit will split into two pieces when sliced.
* **Bombs:** Dark-colored bomb models with a visible fuse to distinguish them from fruits.
* **Slicing Effects:** Small juice splashes particle effects when fruits are sliced.
* **Background:** A wood image.
* **User Interface:** Clear score and missed-fruit indicators.

### Asset Requirements
* At least 5 different fruit models.
* Bomb 3D model.
* Sliced fruit models.
* Juice splash particle effects.
* Wood image as background environment.
* UI elements, including buttons, icons, and text.

> Free assets may be used to support development, provided they are suitable for the game's visual style.

---

## 7. Audio

*(Section pending details)*

---

## 8. Technical Requirements

* **Game Engine:** Unity (3D)
* **Target Platform:** Windows, Mac PC
* **Input Method:** Mouse movement and mouse click-and-drag

### Key Scripts

| Component | Description |
| :--- | :--- |
| **Game Manager** | Controls the overall game state, score, lives, and win/lose conditions. |
| **Object Spawner** | Spawns fruits and bombs at different positions and intervals. |
| **Fruit Controller** | Controls fruit movement, launching, and falling behavior. |
| **Slicing System** | Detects mouse swipes and determines whether objects are sliced. |
| **Scoring System** | Updates the player's score when fruits are sliced. |
| **Miss System** | Tracks fruits that fall without being sliced. |
| **Difficulty Manager** | Adjusts spawning pace or launch speed as the game progresses. |
| **UI Manager** | Updates the score, missed fruits, and game screens. |
| **Audio Manager** | Controls background music and sound effects. |

### Technical Considerations
* Use Unity's physics system to control object movement and gravity.
* Use collision detection to identify interactions between slicing movements and objects.
* Use prefabs to manage reusable fruit and bomb objects.
* Use particle systems for juice and explosion effects.
* Use Unity UI to display the score, missed fruits, and game results.

---

## 9. Scope

The project focuses on developing a playable 3D fruit-slicing arcade game with manageable mechanics that can be completed within the project timeline.

### Minimum Game Requirements
* *(Draft in progress: "this is why we have to impliment that")*
