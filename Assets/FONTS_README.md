# Guide des Polices pour Style Arcade Spatial

## Polices recommandées (gratuites)

### 1. **Orbitron** ⭐ (Recommandé)

- **Style** : Futuriste, géométrique, parfait pour l'espace
- **Téléchargement** : https://fonts.google.com/specimen/Orbitron
- **License** : Open Font License (libre d'utilisation)

### 2. **Audiowide**

- **Style** : Bold, technologique, style années 80
- **Téléchargement** : https://fonts.google.com/specimen/Audiowide
- **License** : Open Font License

### 3. **Press Start 2P**

- **Style** : Pixel art, arcade classique
- **Téléchargement** : https://fonts.google.com/specimen/Press+Start+2P
- **License** : Open Font License

### 4. **Bungee**

- **Style** : Bold, street, moderne
- **Téléchargement** : https://fonts.google.com/specimen/Bungee
- **License** : Open Font License

## Installation dans Unity

### Méthode 1 : Import depuis Google Fonts

1. **Télécharger la police** :
   - Aller sur https://fonts.google.com/
   - Chercher "Orbitron" (ou autre)
   - Cliquer "Download family"
   - Extraire le fichier .zip

2. **Importer dans Unity** :
   - Créer un dossier `Assets/Fonts/`
   - Glisser le fichier `.ttf` dans ce dossier

3. **Créer un Font Asset TextMeshPro** :
   - Sélectionner le fichier .ttf
   - Menu : Window → TextMeshPro → Font Asset Creator
   - **Atlas Resolution** : 2048 x 2048
   - **Character Set** : ASCII (ou Custom Characters si besoin)
   - Ajouter : `0123456789` (chiffres) et lettres majuscules
   - Cliquer "Generate Font Atlas"
   - "Save" dans le dossier Assets/Fonts/

4. **Assigner à l'UIManager** :
   - Sélectionner UIManager dans la scène
   - Dans l'Inspector, glisser le Font Asset dans le champ "Arcade Font"

### Méthode 2 : Utiliser une police système (temporaire)

Sans télécharger, le script utilise la police par défaut de TextMeshPro avec :

- **Bold + Italic** pour le titre
- **Espacement des caractères** augmenté
- **Contour bleu cyan** pour effet néon
- **Couleur dorée** pour le high score

## Effets ajoutés automatiquement

✅ **Character Spacing** : Espacement arcade
✅ **Bold** : Texte épais et lisible
✅ **Outline** : Contour bleu sur le titre (effet néon)
✅ **Couleurs** : Blanc/doré pour contraste spatial

## Test rapide

Lancez le jeu pour voir les effets même sans police personnalisée. Pour un rendu optimal, importez **Orbitron** !
