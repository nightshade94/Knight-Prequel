# Knight Prequel: A 2D RPG Game

## 📖 Project Overview
Knight Prequel is a 2D fantasy RPG developed as a capstone project for an Object-Oriented Programming course. The game demonstrates mastery of OOP principles, advanced design patterns, and AI-assisted development methodologies.

## 🎮 Gameplay Features
- **Dynamic Combat**: Engage in strategic battles with intelligent enemy AI.
- **Inventory Management**: Collect, use, and manage items effectively.
- **Exploration**: Navigate interconnected environments with immersive storytelling.

## 🏗️ Technical Features
- **Object-Oriented Design**: Comprehensive use of encapsulation, inheritance, polymorphism, and abstraction.
- **Design Patterns**: Implements Singleton, Observer, State, Strategy, Factory, and Component patterns.
- **AI Integration**: Leveraged AI tools for design, implementation, debugging, and optimization.

## 📁 Project Structure

<pre>
Frieren-Prequel/ 
├── .vscode/                # VSCode settings and launch configs
└── Assets/
    ├── Frieren_Prequel/
    │   ├── Animations/
    │   │   ├── Player/
    │   │   ├── NPCs/
    │   │   ├── Enemies/
    │   │   └── UI/
    │   ├── Audio/
    │   │   ├── Music/
    │   │   └── SFX/
    │   ├── Fonts/
    │   ├── Materials/
    │   ├── Prefabs/
    │   │   ├── Characters/ (Player, NPCs, Enemies, Bosses)
    │   │   ├── Environment/ (Props, Interactables)
    │   │   ├── UI/ (Buttons, Panels, HUD_Elements)
    │   │   └── FX/ (Visual Effects)
    │   ├── Resources/ (Chỉ dùng cho những gì BẮT BUỘC load bằng Resources.Load)
    │   ├── Scenes/
    │   │   ├── Gameplay/ (Tên các map game)
    │   │   ├── Menus/ (MainMenu, Options, Credits)
    │   │   └── _TestScenes/ (Các scene để test riêng lẻ tính năng)
    │   ├── Scripts/
    │   │   ├── Core/ (GameManager, AudioManager, SceneLoader)
    │   │   ├── Gameplay/ (PlayerController, EnemyAI, QuestSystem, DialogueManager, CombatSystem)
    │   │   ├── UI/ (MenuController, HUDController)
    │   │   └── Utilities/ (Các script tiện ích dùng chung)
    │   ├── Sprites/ (Hoặc Textures)
    │   │   ├── Characters/
    │   │   ├── Environment/
    │   │   ├── Items/
    │   │   └── UI/
    │   ├── Tilemaps/
    │       ├── Tiles/
    │       └── Palettes/
    ├── Editor/ (Các script mở rộng cho Unity Editor)
    ├── Plugins/ (Các plugin bên thứ ba)
    └── StreamingAssets/ (Dữ liệu cần truy cập trực tiếp từ file system sau khi build)
├── Packages/               # Unity package dependencies
├── .gitattributes          # Line ending and Git behaviour settings
├── .gitignore              # Files/folders ignored by Git
├── Frieren-Prequel.sln     # Visual Studio solution file (for Visual Studio's users)
├── Release                 # Built game, playable for Windows Player
└── README.md               # Project documentation
</pre>

### Four Layer:

1. Collision-Low: Objects collides with the player but renders lower than them.
2. Collision-High: Objects collides with the player but renders higher than them.
3. Non-Collision-Low: Background which is always under player.
4. Non-Collision-High: Objects that overlap the player than can be run through.

## 🚀 Getting Started

### Prerequisites
- **Unity 2022.3 LTS** or later
- **Visual Studio 2022** or **Visual Studio Code** with C# extension
- **Git** for version control

### Installation & Setup

1. **Clone the Repository**
   ```bash
   git clone https://github.com/YourUsername/Knight-Prequel.git
   cd Knight-Prequel
   ```

2. **Open in Unity**
   - Open Unity Hub
   - Click "Open" → Navigate to the cloned folder
   - Select the `Frieren-Prequel` folder
   - Unity will automatically import assets and set up the project

3. **First Run Setup**
   - Navigate to `Assets/Frieren_Prequel/Scenes/Gameplay/`
   - Open `State1.unity` (main starting scene)
   - Press **Play** button in Unity Editor to start the game

### Build Instructions

#### For Development (Play in Editor)
- Open any scene in `Assets/Frieren_Prequel/Scenes/Gameplay/`
- Press **Play** button in Unity Editor
- Use **WASD** for movement, **X** for attack, **C** for inventory

#### For Standalone Build
1. **Configure Build Settings**
   - Go to `File → Build Settings`
   - Add scenes from `Assets/Frieren_Prequel/Scenes/Gameplay/` to build
   - Select target platform (Windows, Mac, Linux)

2. **Build the Game**
   - Click `Build` or `Build and Run`
   - Choose output folder
   - Wait for compilation to complete

### Controls
- **WASD**: Movement
- **SPACE**: Attack
- **Q**: Toggle Stats Menu
- **E**: Toggle Skills Menu
- **Arrow Keys**: Alternative movement
- **Mouse**: UI interaction

## 🎮 Game Features

### Core Gameplay
- **2D RPG Mechanics**: Explore, fight, and level up in a fantasy world
- **Combat System**: Real-time combat with multiple enemy types
- **Character Progression**: Experience points and stat upgrades
- **Inventory Management**: Collect and use items with various effects
- **Multi-Map Exploration**: Seamless travel between different areas

### Technical Features
- **Object-Oriented Design**: Implements all 4 OOP principles comprehensively
- **Design Patterns**: 6+ patterns including Singleton, Observer, State, Strategy, Factory, Component
- **Performance Optimized**: Efficient caching and error handling systems
- **Extensible Architecture**: Easy to add new features and content

## 🏗️ Architecture Overview

This project demonstrates advanced OOP principles through:

### Design Patterns Implemented
1. **Singleton Pattern**: Manager classes (StatsManager, TeleportManager)
2. **Observer Pattern**: Event-driven systems (EXP, inventory, combat)
3. **State Pattern**: Enemy AI behavior management
4. **Strategy Pattern**: Different enemy types with shared infrastructure
5. **Factory Pattern**: ScriptableObject-based item creation
6. **Component Pattern**: Modular Unity component design

### System Architecture
- **4-Layer Design**: Presentation → Game Logic → Core Systems → Data
- **Manager-Based**: Centralized state management with singletons
- **Event-Driven**: Loose coupling through comprehensive event system
- **Component-Based**: Modular, reusable Unity components

## 📚 Documentation

- **[Report.md](Report.md)**: Comprehensive technical documentation with UML diagrams
- **[AI_LOG.md](AI_LOG.md)**: Complete AI collaboration log for academic requirements
- **[Requirement.md](Requirement.md)**: Original project requirements and specifications
- **Setup Guides**: Various markdown files with specific system setup instructions

## 🎓 Academic Compliance

This project fulfills all OOP Final Project requirements:
- ✅ Core OOP principles (Encapsulation, Inheritance, Polymorphism, Abstraction)
- ✅ Minimum 3 design patterns (implements 6+)
- ✅ Complete source code with documentation
- ✅ Comprehensive technical report
- ✅ AI collaboration log with detailed interactions
- ✅ Compilation and setup instructions

## 🤝 Contributing

This is an academic project. For educational purposes, please refer to the documentation and code structure as examples of professional game development practices.

---

**Project Type**: Object-Oriented Programming Final Project  
**Team**: Group 3 - 24C06  
**Technology**: Unity 2022.3 LTS, C#  
**Documentation**: Complete academic deliverables included
