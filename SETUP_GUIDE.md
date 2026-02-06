# Configuration du projet après clonage

## Problème : Écran vide sur Mac après clonage

Le projet nécessite plusieurs GameObjects dans la scène qui doivent être configurés manuellement.

## GameObjects requis dans la scène

### 1. **Main Camera** ✓ (déjà présent)

- Clear Flags: Solid Color
- Background: Noir (0, 0, 0)

### 2. **Canvas** (pour l'UI)

- Ajouter : Hierarchy → UI → Canvas
- Canvas Scaler : UI Scale Mode = "Scale With Screen Size"
- Reference Resolution : 1920 x 1080

### 3. **GameManager** ✓ (déjà présent)

- Script GameManager attaché
- Assigner Enemy Prefab (Assets/Enemy.prefab)
- Assigner Header Bar

### 4. **ScoreManager** ✓ (déjà présent)

- Script ScoreManager attaché

### 5. **Player**

- Créer un GameObject vide nommé "Player"
- Tag: "Player"
- Ajouter script PlayerController
- Ajouter SpriteRenderer (assigner sprite vaisseau)
- Ajouter Rigidbody2D (Gravity Scale = 0)
- Ajouter Collider2D (Is Trigger = true)
- Dans PlayerController Inspector :
  - Bullet Prefab: Assets/bullet.prefab
  - Fire Point: créer un enfant GameObject à la position de tir
  - Header Bar: référence au HeaderBar

### 6. **HeaderBar**

- Créer GameObject vide "HeaderBar"
- Ajouter script HeaderBar
- Header Height Percent: 15%

### 7. **LifeDisplay**

- Créer GameObject vide "LifeDisplay"
- Ajouter script LifeDisplay

### 8. **UIManager**

- Dans le Canvas, créer GameObject vide "UIManager"
- Ajouter script UIManager
- Assigner Life Display
- Assigner Header Bar
- Assigner Arcade Font (si vous en avez un dans Assets/Fonts/)

### 9. **MenuManager**

- Créer GameObject vide "MenuManager"
- Ajouter script MenuManager
- Assigner Arcade Font (optionnel)

### 10. **AudioManager**

- Créer GameObject vide "AudioManager"
- Ajouter script AudioManager
- Assigner les AudioClips :
  - Player Shoot Sound (Assets/Sounds/)
  - Player Explosion Sound
  - Enemy Explosion Sound
  - Music Tracks (Assets/Musics/)

### 11. **BackgroundManager**

- Créer GameObject vide "BackgroundManager"
- Ajouter script BackgroundManager
- Number Of Stars: 150
- Min/Max Speed: 1-3
- Min/Max Size: 0.05-0.15

## Assignations croisées importantes

1. **GameManager** → Header Bar (référence HeaderBar)
2. **PlayerController** → Header Bar (référence HeaderBar)
3. **UIManager** → Header Bar (référence HeaderBar)
4. **UIManager** → Life Display (référence LifeDisplay)
5. **MenuManager** → Arcade Font (optionnel, dans Assets/Fonts/)

## Build Settings

1. File → Build Settings
2. Ajouter la scène : "Scenes/SampleScene"
3. S'assurer qu'elle est cochée et en position 0

## Solution rapide

Si trop complexe, la meilleure solution est de :

1. Créer une scène vide sur Mac avec Unity
2. Ajouter tous les GameObjects ci-dessus
3. Sauvegarder la scène
4. Commit et push depuis le Mac

Ou demander à ce que la scène complète soit versionnée depuis le PC Windows.
