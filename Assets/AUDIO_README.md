# Configuration Audio

## Dossiers

- **Assets/Musics/** : Placez ici vos fichiers de musique de fond (.mp3, .wav, .ogg)
- **Assets/Sounds/** : Placez ici vos effets sonores

## Effets sonores requis

Placez dans le dossier `Assets/Sounds/` :

- `player_shoot.wav` : Son du tir du joueur
- `player_explosion.wav` : Son de l'explosion du joueur
- `enemy_explosion.wav` : Son de l'explosion des ennemis

## Configuration dans Unity

### 1. Créer l'AudioManager

1. Clic droit dans la Hierarchy → Create Empty
2. Nommez-le "AudioManager"
3. Ajoutez le script AudioManager

### 2. Assigner les musiques

Dans l'Inspector de l'AudioManager :

1. Section **Music Settings** :
   - **Music Tracks** : Définir la taille (nombre de musiques)
   - Glisser-déposer vos fichiers musicaux depuis Assets/Musics/
   - Cocher **Shuffle Music** pour activer la rotation aléatoire

### 3. Assigner les sons

Dans l'Inspector de l'AudioManager :

1. Section **Sound Effects** :
   - **Player Shoot Sound** : Glisser le fichier player_shoot
   - **Player Explosion Sound** : Glisser le fichier player_explosion
   - **Enemy Explosion Sound** : Glisser le fichier enemy_explosion

### 4. Ajuster les volumes (optionnel)

Les AudioSources sont créés automatiquement avec :

- Volume musique : 0.5 (50%)
- Volume effets : 0.7 (70%)

## Fonctionnement

- Une musique démarre automatiquement au lancement
- Les musiques changent automatiquement en boucle avec rotation
- Les sons se jouent aux actions : tir, explosion player, explosion enemy
- L'AudioManager persiste entre les scènes (DontDestroyOnLoad)
