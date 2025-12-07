# 🎮 Pair Master

> A polished puzzle game built with Unity featuring intelligent architecture, smooth animations, and adaptive difficulty progression.

---

## 📖 Overview

**Pair Master** is a modern puzzle game that challenges players' observation and pattern recognition skills across multiple difficulty levels. Built with production-ready architecture, the game showcases advanced Unity development practices including dependency injection, interface-based design, and responsive UI systems.

### ✨ Key Features

- 🎯 **Progressive Difficulty System** - 30 unique levels across Easy, Medium, and Hard modes
- 🏆 **Unlockable Features** - Earn special abilities and bonuses as you progress (Later on)
- 💫 **Smooth Animations** - DOTween-powered visual effects and transitions
- 📱 **Multi-Platform** - Runs seamlessly on Desktop, Android, and iOS
- 🎨 **Responsive Design** - Adaptive layouts for portrait and landscape orientations
- 💾 **Persistent Progress** - Save/load system tracks completed levels and high scores
- ⭐ **Star Rating System** - Performance-based scoring with combo multipliers
- ⏱️ **Time Challenges** - Optional time limits for advanced difficulty modes

---

## 🏗️ Architecture Highlights

This project demonstrates enterprise-level Unity development practices:

### Design Patterns
- **Dependency Injection** (Zenject) - Loose coupling and testable code
- **MVC Pattern** - Clear separation of concerns
- **Interface-Based Design** - 12+ interfaces for maximum flexibility
- **Factory Pattern** - Dynamic entity creation
- **State Machine** - Robust game flow management
- **Observer Pattern** - Event-driven communication

### Code Quality
- ✅ **SOLID Principles** compliance
- ✅ **Interface segregation** for all major systems
- ✅ **Clean Architecture** with 47 well-organized scripts
- ✅ **UniTask integration** for high-performance async operations
- ✅ **Comprehensive error handling**
- ✅ **Null-safety patterns** throughout

---

## 🚀 Getting Started

### Prerequisites

- **Unity 2021.3 LTS** or newer
- **DOTween** (via Package Manager or Asset Store)
- **Zenject** (Extenject via Package Manager)
- **UniTask** (via git URL)
- **TextMeshPro** (included with Unity)
- **Addressables** (via Package Manager)

### Installation

1. **Clone the repository:**
```bash
git clone https://github.com/Amir5-Tech/Pair-Master
cd pair-master
```

2. **Open in Unity:**
   - Launch Unity Hub
   - Click "Add" and select the project folder
   - Open with Unity 2021.3 LTS or newer

3. **Press Play!**

---

## 📂 Project Structure

```
Assets/
├── Scripts/
│   ├── Interfaces/           # 12 interfaces for loose coupling
│   │   ├── Core/            # Card, Factory interfaces
│   │   ├── Managers/        # Manager interfaces
│   │   └── Services/        # Service interfaces
│   ├── Core/                # Configuration & constants
│   ├── DI/                  # Zenject installers
│   ├── Managers/            # Game systems (8 managers)
│   ├── Controllers/         # Game flow controllers
│   ├── Views/               # UI and visual components
│   ├── Models/              # Data models
│   ├── Services/            # Game logic services
│   ├── Factories/           # Entity creation
│   └── Utilities/           # Helper classes
├── Scenes/
│   ├── MenuScene.unity      # Main menu & level selection
│   └── GameScene.unity      # Gameplay scene
├── Prefabs/                 # Reusable game objects
├── Resources/               # Config assets & installers
└── Addressables/            # Audio assets
```

---

## 🎮 Gameplay Features

### Difficulty Progression

| Level | Board Size | Features | Score Multiplier |
|-------|-----------|----------|------------------|
| **Easy** | 2x2 to 4x3 | No time limit, Relaxed play | 1.0x |
| **Medium** | 4x4 to 5x4 | Time challenges, Combo system | 1.5x |
| **Hard** | 5x6 to 6x6 | Tight time limits, Advanced scoring | 2.0x |

### Unlockable Features

Progress through levels to unlock special features:
- **Combo Bonus System** - Unlock at Easy Level 3
- **Time Challenge Mode** - Unlock at Medium Level 2
- **Hint System** - Unlock at Medium Level 5
- **Power-Ups** - Unlock at Hard Level 3
- **Leaderboard** - Unlock at Hard Level 5

### Scoring System

- **Base Score:** 10 points per match
- **Combo Multiplier:** +5 points per consecutive match
- **Difficulty Bonus:** 1.0x (Easy), 2x (Medium), 3.0x (Hard)
- **Time Bonus:** Extra points for completing time challenges quickly
- **Star Rating:** 1-3 stars based on performance

---

## 🛠️ Technical Features

### Responsive UI System
- **Safe Area Support** - Handles device notches and rounded corners
- **Orientation Detection** - Seamless portrait/landscape transitions
- **Dynamic Scaling** - Board adapts to any screen size
- **Smooth Animations** - DOTween-powered transitions

### Save System
- **JSON Serialization** - Efficient data storage
- **Progress Tracking** - Completed levels, scores, and unlocks
- **PlayerPrefs Integration** - Platform-agnostic persistence

### Audio System
- **Addressables** - Optimized audio loading
- **Audio Pooling** - Efficient sound playback
- **Volume Control** - User-adjustable settings

### Performance Optimizations
- **Object Pooling** - Reduced garbage collection
- **Async Operations** - UniTask for non-blocking code
- **Sprite Batching** - Optimized rendering
- **Addressables** - On-demand asset loading

---

## 🎯 Build Instructions

### Desktop (Windows/Mac/Linux)
```
1. File → Build Settings
2. Select PC, Mac & Linux Standalone
3. Choose target OS
4. Click Build
```

### Android
```
1. File → Build Settings → Android
2. Switch Platform
3. Player Settings:
   - Set minimum API level 21
   - Enable ARM64
4. Build APK or AAB
```

### iOS
```
1. File → Build Settings → iOS
2. Switch Platform
3. Player Settings:
   - Set Target SDK
   - Configure signing
4. Build Xcode project
5. Open in Xcode and build
```

---

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 📊 Project Stats

- **Total Scripts:** 47
- **Interfaces:** 12
- **Design Patterns:** 6+
- **Scenes:** 2
- **Levels:** 30
- **Lines of Code:** ~8,000
- **Development Time:** ~2 Days

---

## 🗺️ Roadmap

### Planned Features
- [ ] Online leaderboards
- [ ] Daily challenges
- [ ] Additional themes and visual styles
- [ ] Power-up system expansion
- [ ] Multiplayer mode
- [ ] Achievement system
- [ ] Custom level editor
- [ ] Social features (share scores)

---


**⭐ Star this repo if you find it helpful!**


