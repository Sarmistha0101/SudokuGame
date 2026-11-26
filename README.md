# Sudoku Game (Unity)

A Sudoku puzzle game built with Unity 6 and C#.

## Features
- **3 levels:** 2x2 (4x4 grid), 2x3 (6x6 grid) and 3x3 (9x9 grid)
- **2 modes:** Normal (no time limit) and Timed (countdown)
- **Difficulty:** Easy, Medium, Hard, Expert, Master, or Auto, which gets harder as you win
- **Check button:** a correct board shows the Congratulations screen. A wrong board replays the same puzzle.
- **Games completed counter**
- **Restart and Quit** on the Congratulations screen
- Every puzzle has exactly one solution (a 9x9 Master puzzle may have fewer empty cells than requested for this reason)

## How to play
1. Choose a level, a mode and a difficulty, then press **Play**.
2. Type numbers into the empty cells. The grey cells are fixed.
3. Fill every row, column and box with each number once.
4. Press **Check** when you are done.

## Requirements
- Unity **6000.0.58f2** (Unity 6)
- Unity UI package (`com.unity.ugui`) and TextMeshPro essentials

## Getting started
1. Clone the repository: `git clone https://github.com/yourname/SudokuGame.git`
2. Open the folder in Unity Hub with **Add -> Add project from disk**.
3. If asked, import **TMP Essential Resources** (Window -> TextMeshPro).
4. Open `Assets/Scenes/SudokuScene.unity`.
5. Set the Game view to **9:16 Portrait** and press **Play**.

## Project structure
| Path | Contents |
|---|---|
| `Assets/Scripts/GameManager.cs` | Game flow, UI, timer and difficulty |
| `Assets/Scripts/SudokuGenerator.cs` | Puzzle generator |
| `Assets/Editor/SudokuSceneBuilder.cs` | Builds the scene from the Sudoku menu |
| `Assets/Scenes/SudokuScene.unity` | Main scene |
