# Test des boutons de manette

Pour tester quel bouton de manette fonctionne pour la pause, ajoutez temporairement ce code dans MenuManager.Update() :

```csharp
// Code de test - à retirer après
for (int i = 0; i < 20; i++)
{
    if (Input.GetKeyDown(KeyCode.JoystickButton0 + i))
    {
        Debug.Log($"Bouton joystick {i} pressé !");
    }
}
```

## Boutons communs :

### Xbox Controller :

- Bouton 6 : Back/Select
- Bouton 7 : Start
- Bouton 8 : Left Stick Click
- Bouton 9 : Right Stick Click

### PlayStation Controller :

- Bouton 6 : Select/Share
- Bouton 7 : Start/Options
- Bouton 8 : L3
- Bouton 9 : R3

### Steam Deck :

- Bouton 4 : View (Select)
- Bouton 6 : Menu (Start)

## Solution actuelle :

Le code teste maintenant **4 boutons différents** (6, 7, 8, 9) pour maximiser la compatibilité avec différentes manettes.

## Vérification dans Unity :

1. Edit → Project Settings → Input Manager
2. Chercher "Submit" ou "Cancel" - ces inputs sont souvent mappés aux boutons Start/Select
3. Vous pouvez aussi utiliser `Input.GetButtonDown("Cancel")` qui est généralement mappé au bouton Back/Select
