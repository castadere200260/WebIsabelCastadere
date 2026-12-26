# Images du portfolio Isabel Castadere

Toutes les images publiques et optimisées du site sont placées ici, sous `wwwroot/images`.

## Arborescence

```text
wwwroot/images/
├── hero/
│   └── hero-home.webp
├── artist/
│   └── isabel-portrait.webp
├── collections/
│   ├── paysages.webp
│   ├── portraits.webp
│   ├── nature.webp
│   └── regards-artistiques.webp
└── gallery/
    ├── paysages/
    ├── portraits/
    ├── nature/
    └── regards-artistiques/
```

## Convention de nommage

- Utiliser des noms explicites, minuscules, sans espace ni accent.
- Préférer WebP pour les images web ; JPEG reste accepté pour les photographies.
- Utiliser des variantes optimisées pour le site (dimensions adaptées et compression).
- Garder les originaux haute résolution hors de `wwwroot` : tout fichier placé dans `wwwroot` est publiquement accessible.
- Utiliser des chemins relatifs au site dans la base de données, par exemple `/images/gallery/portraits/portrait-001.webp`.

## Images attendues

| Fichier | Utilisation |
|---|---|
| `hero/hero-home.webp` | Grande photo d'accueil |
| `artist/isabel-portrait.webp` | Portrait de l'artiste |
| `collections/paysages.webp` | Vignette de la collection Paysages |
| `collections/portraits.webp` | Vignette de la collection Portraits |
| `collections/nature.webp` | Vignette de la collection Nature |
| `collections/regards-artistiques.webp` | Vignette de la collection Regards artistiques |

Le fichier `css/site.css` référence déjà les chemins locaux indiqués ci-dessus. Ajoutez les photographies définitives avec ces noms dans les dossiers correspondants : tant que les fichiers image ne sont pas présents, les emplacements concernés ne peuvent pas afficher de photographie.
