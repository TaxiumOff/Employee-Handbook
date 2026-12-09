# 📋 Employee Handbook

> *Welcome to the company. Please read this handbook carefully. Your life may depend on it.*

**Employee Handbook** is a [Lethal Company](https://store.steampowered.com/app/1966720/Lethal_Company/) mod built to help **new players** survive their first days on the job. It gives you helpful tips as you play, and for those who want a gentler experience, it also includes an **Easy Mode** that makes the game much more forgiving.

![BepInEx](https://img.shields.io/badge/BepInEx-5.x-blue)
![Version](https://img.shields.io/badge/version-0.1.0-green)
![Game](https://img.shields.io/badge/game-Lethal%20Company-red)

---

## ✨ Features

### 💡 Tips for new players
Not sure what to do, what to avoid, or how the ship works? Employee Handbook offers in-game guidance so newcomers can learn the ropes without having to read a wiki or lose three crews first.

### 🟢 Easy Mode
Want to enjoy the game without the constant pressure? Easy Mode makes Lethal Company **significantly easier**, perfect for learning the basics, playing casually, or introducing friends to the game.

---

## 📦 Installation

### Mod manager (recommended)
1. Install [r2modman](https://thunderstore.io/package/ebkr/r2modman/) or the Thunderstore Mod Manager.
2. Create a profile for Lethal Company.
3. Search for **Employee Handbook** and click **Install**.
4. Launch the game from the manager.

### Manual installation
1. Install [BepInEx 5](https://github.com/BepInEx/BepInEx/releases) in your Lethal Company folder.
2. Download the latest release of Employee Handbook.
3. Place `employeeHandbook.dll` in `Lethal Company/BepInEx/plugins/`.
4. Launch the game.

---

## ⚙️ Configuration

Once you have launched the game with the mod at least once, a configuration file is generated in:

```
Lethal Company/BepInEx/config/
```

You can edit it to enable or disable features such as Easy Mode.

---

## 👥 Multiplayer

<!-- Fill in: does every player need the mod, or only the host? -->
For the best experience, make sure everyone in your lobby uses the same version of the mod.

---

## 🛠️ Building from source

Requirements: the [.NET SDK](https://dotnet.microsoft.com/download) and a copy of this repository.

```bash
git clone <repository-url>
cd employeeHandbook
dotnet build -c Release
```

The compiled plugin will be located in `bin/Release/netstandard2.1/employeeHandbook.dll`.

The project targets `netstandard2.1` and uses BepInEx 5 along with the Lethal Company game libraries.

---

## 🐛 Bug reports & suggestions

Found a bug or have an idea to make the handbook better? Please open an issue on the repository and include your game version, mod version, and the BepInEx log (`BepInEx/LogOutput.log`) if relevant.

---

## 📝 Changelog

### 0.1.0
- Initial release
- Tips for new players
- Easy Mode

---

## 📄 License

<!-- Add your license here (e.g. MIT) -->

---

*Stay safe out there, employee. The Company thanks you for your service.*
