# Castle Architect 🏰

**Castle Architect** is an interactive 2D sandbox game and architectural tool that allows users to design and curate medieval castle interiors in real-time. Developed as a course project, it focuses on providing a meditative, creative experience through intuitive building mechanics.

<img width="1282" height="720" alt="screen" src="https://github.com/user-attachments/assets/d28ba14e-bb9d-4873-b83c-f5affe467d58" />

## 🚀 Core Features

* **Grid-Based Construction**: Create rooms of any shape by painting directly onto a tile-based grid.
* **Intelligent Wall System**: Features an automated algorithm that generates perimeter walls, handles room merging, and detects internal/external corners.
* **Dynamic Decoration**: Place, rotate, and swap variants of medieval furniture (thrones, benches, tables, pillars) with built-in collision checking.
* **Smooth Navigation**: Fully integrated camera controls for panning and zooming across a 100x100 tile workspace.
* **Modular UI**: A comprehensive settings and navigation system built on a standardized menu template.

## 🛠️ Tech Stack

* **Game Engine**: Godot Engine 4.5.
* **Programming Language**: C# (.NET 8.0) for core systems and GDScript for UI plugins.
* **IDE**: Microsoft Visual Studio 2022.
* **Design Patterns**: Utilizes a modular Manager-based architecture and the State pattern for editor tools.

## 🏗️ Technical Architecture

The project is built with high modularity in mind, separating data management from visual rendering:

* **`RoomBrush`**: The central coordinator that processes user input and manages the active editing state.
* **`ObjectManager`**: Handles the lifecycle and placement logic of interior decorations.
* **`RoomCollection`**: Manages the logical representation of all rooms, ensuring structural integrity during merging and carving.
* **`EditorManager`**: Implements an abstract tool system for seamless switching between `DrawMode`, `EraseMode`, and `PlaceMode`.

## 📂 Project Structure

```text
res://
├── Assets/          # Textures, Music, and UI Sprites
├── Scenes/          # Scene hierarchy for Game, UI, and Menus
├── Scripts/         # C# Backend logic
│   ├── data/        # Collections and state management
│   ├── editor/      # Logic for building tools
│   └── utils/       # Grid and Camera extensions
└── Resources/       # TileSets and ObjectPalettes
```
---
## 📜 Attribution & Credits
* **Core Logic**: Developed by O.O. Tkachenko.
* **UI Framework**: Leverages **`Maaack's Menus Template`** for standardized navigation and settings.
* **Engine**: Powered by Godot Engine (MIT License).
* **Assets**: Some graphics and textures used in this project are created by [Forgotten Adventures](https://www.forgotten-adventures.net/).
