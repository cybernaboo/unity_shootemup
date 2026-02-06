#!/bin/bash

# 📍 Dossier actuel (là où tu te places dans le Terminal)
PROJECT_DIR="$(pwd)"

# 📂 Dossier parent du projet
PARENT_DIR="$(dirname "$PROJECT_DIR")"

# 📂 Dossiers temporaires et ZIP
TEMP_DIR="$PARENT_DIR/temp"
ZIP_DIR="$PARENT_DIR/zip"

# 📦 Nom du fichier ZIP
OUTPUT_ZIP="$ZIP_DIR/unity_export.zip"

echo "🔍 Recherche des fichiers Unity dans : $PROJECT_DIR"

# Création des dossiers (supprime l'ancien temp pour repartir propre)
rm -rf "$TEMP_DIR"
mkdir -p "$TEMP_DIR"
mkdir -p "$ZIP_DIR"

# Recherche et copie des fichiers utiles
find "$PROJECT_DIR" \( \
    -name "*.unity" -o \
    -name "*.prefab" -o \
    -name "*.cs" -o \
    -name "*.mat" -o \
    -name "*.anim" -o \
    -name "*.controller" \
\) | while IFS= read -r file; do
    # Recrée l'arborescence dans temp
    rel_path="${file#$PROJECT_DIR/}"
    mkdir -p "$TEMP_DIR/$(dirname "$rel_path")"
    cp "$file" "$TEMP_DIR/$rel_path"
done

# Création du ZIP
echo "📦 Création de l'archive ZIP..."
cd "$TEMP_DIR" || exit
zip -r "$OUTPUT_ZIP" . > /dev/null

echo "✅ Fichier ZIP créé : $OUTPUT_ZIP"

# Nettoyage
rm -rf "$TEMP_DIR"
echo "🧹 Dossier temporaire supprimé"
