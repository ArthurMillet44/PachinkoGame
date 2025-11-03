# Les Dé de la Mer — Pachinko (Unity)

Un petit jeu de Pachinko réalisé dans le cadre de mes études pour explorer les fondamentaux d'Unity (physiques 3D, Input System, UI, VFX/SFX, scènes, sauvegarde locale…).

• Jouer en ligne sur itch.io : https://amillet.itch.io/les-d-de-la-mer


## Aperçu rapide

- Moteur: Unity 6 (6000.2.6f2), rendu URP
- Saisie: Unity Input System (clavier/manette)
- Plateformes ciblées: WebGL (itch.io) et Windows


## Gameplay

- Déposez des « dés/boules » depuis le haut du plateau (limite: 10 par manche).
- Les obstacles/plots réagissent physiquement: rebonds, petites impulsions, effets de particules et sons au contact.
- Des zones de score ajoutent des points lorsque la boule les traverse.
- Caméra à 3 modes: suivi de la dernière boule, vue spéciale, vue initiale.
- Léger « nudge » du plateau possible pour influencer subtilement les trajectoires.
- Fin de manche quand toutes les boules sont consommées: un panneau affiche le score et compare au meilleur score local.
- Le meilleur score est sauvegardé avec PlayerPrefs.

Objectifs/Challenges intégrés (affichés in‑game):
- Améliorer votre meilleur score
- Atteindre un palier de score (ex: 200 points)
- Réaliser un palier en moins de 5 boules
- Atteindre le score maximal (500)


## Commandes

Les actions sont configurées via l'Input System (voir `Assets/InputSystem_Actions.inputactions`). Les bindings exacts peuvent être ajustés dans l'éditeur; in‑game, un panneau d'aide aux commandes peut être affiché/masqué.

- Déposer une boule: action « Drop »
- Basculer la caméra (cycle des 3 vues): action « ToggleCamera »
- Nudge du plateau: action « Nudge »
- Quitter l'application (build desktop): action « Exit »
- Afficher/Masquer le panneau des commandes: bouton UI dédié

Astuce: la caméra suit automatiquement la dernière boule lâchée.


## Comment lancer le projet en local

Prérequis: Unity 6 (6000.2.6f2) ou version compatible.

1. Cloner le dépôt dans un dossier local.
2. Ouvrir le dossier dans Unity Hub puis lancer l'éditeur.
3. Laisser Unity importer les packages (URP, Input System, TextMeshPro…).
4. Ouvrir la scène `Assets/Scenes/FirstScene.unity` (menu) puis `Play`, ou lancer directement `Assets/Scenes/GameScene.unity`.


## Export/Build

Les scènes `FirstScene` et `GameScene` sont déjà listées dans Build Settings.

- WebGL (recommandé pour itch.io)
  - File > Build Settings > WebGL > Switch Platform
  - Vérifier « Scenes In Build » puis Build
  - Uploader le dossier de build sur itch.io (template WebGL)

- Windows
  - File > Build Settings > Windows > Build


## Périmètre technique

Packages principaux (extrait `Packages/manifest.json`):
- Universal Render Pipeline: 17.2.0
- Input System: 1.14.2
- TextMeshPro (UGUI): 2.0.0
- Test Framework, Timeline, Visual Scripting…

Fonctionnalités implémentées (extraits de scripts dans `Assets/Scripts/`):
- `DropBall`: instancie une boule et met à jour le suivi caméra et le compteur
- `UpdateScore`: ajoute les points lors de l'entrée dans les zones de score
- `DestroyBallOnTrigger`: détruit la boule, gère fin de manche et objectifs, met à jour le meilleur score
- `FollowBall`: 3 modes caméra (suivi, vue spéciale, vue initiale)
- `BoardNudge` (nudge du plateau): petite impulsion physique sur les boules
- `PlayAudioOnCollision` / `PlayAudioOnTrigger`: feedback sonore
- `PlayParticleOnCollision` / `PlayParticleOnTrigger`: feedback visuel
- `RestartGameUI`: réinitialisation de l'UI et de la caméra depuis le panneau de fin
- `SetBestScoreAtStart`: chargement du meilleur score via PlayerPrefs
- `SceneSwitcher`: navigation entre scènes (menu/jeu)


## Structure du projet

- `Assets/Scenes/` — scènes du projet (`FirstScene`, `GameScene`)
- `Assets/Scripts/` — logique de jeu (inputs, score, caméra, feedback VFX/SFX…)
- `Assets/Prefabs/` — boules, zones de score, effets
- `Assets/Materials/`, `Assets/PhysicsMaterial/` — matériaux et réglages de physique
- `Assets/FreeAssets/` — assets tiers (skybox, audio, textures…)
- `Assets/TextMesh Pro/` — ressources TMP


## Crédits & assets

- Skybox: « Fantasy Skybox FREE »
- Audio/Textures/Char: dossiers `Assets/FreeAssets/*`
- Icônes/Images: `Assets/FreeImages/*`

Les assets tiers conservent leurs licences respectives. Merci aux auteurs pour leurs ressources.

## Liens

- Page itch.io: https://amillet.itch.io/les-d-de-la-mer
- Unity: https://unity.com
