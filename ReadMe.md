# Crédits

Alexander Rayner-Barcelli
Interactivité ludique | 2026
Techniques d'intégration multimédias, Collège Montmorency

## Sons et musiques

- Modern city 1154AM 220611_0395 by klankbeeld -- https://freesound.org/s/685700/ -- License: Attribution 4.0
- garage door closing.wav by Mighael -- https://freesound.org/s/593757/ -- License: Attribution 3.0
- Sparkle Burst by Qvantor -- https://freesound.org/s/880771/ -- License: Creative Commons 0
- Magic Fireflies by IENBA -- https://freesound.org/s/875330/ -- License: Creative Commons 0
- Sound Effect by DRAGON-STUDIO from Pixabay -- https://pixabay.com/sound-effects/open-door-stock-sfx-454246/
- Sound Effect by freesound_community from Pixabay -- https://pixabay.com/sound-effects/film-special-effects-poof-of-smoke-87381/
- VEHSirn_Police Car Siren.Synthesized.Dry 1_EM.wav by newlocknew -- https://freesound.org/s/692524/ -- License: Attribution 4.0
- Car Crash (with Glass) by magnuswaker -- https://freesound.org/s/592388/ -- License: Creative Commons 0
- Sound Effect by Universfield from Pixabay -- https://pixabay.com/sound-effects/film-special-effects-fail-trumpet-02-383962/
- Sound Effect by freesound_community from Pixabay -- https://pixabay.com/sound-effects/film-special-effects-air-conditioner-with-rattle-62293/
- Sound Effect by Youssef Mizani from Pixabay Sound Effect by Youssef Mizani from Pixabay
- Sound Effect by "https://pixabay.com/users/freesound_community-46691455/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=71156"freesound_community"https://pixabay.com/sound-effects//?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=71156" Pixabay
- Sound Effect by freesound_community from Pixabay https://pixabay.com/sound-effects/nature-bubbling-6184/
- Sound Effect by freesound_community from Pixabay https://pixabay.com/sound-effects/nature-052256-cracking-earthquake-cracking-soil-cracking-stone-86770/
- Sound Effect by Zeno Waves from Pixabay https://pixabay.com/sound-effects/film-special-effects-reverse-air-suction-627575/
- Sound Effect by Stylianos Danezis from Pixabay https://pixabay.com/sound-effects/film-special-effects-deep-low-end-reverse-whoosh-3-592502/
- Sound Effect by DRAGON-STUDIO from Pixabay https://pixabay.com/sound-effects/household-doorbell-chime-sfx-free-482878/

## visuels

- "Billboard low poly" (https://skfb.ly/o6tpK) by margaux.laurier is licensed under Creative Commons Attribution (http://creativecommons.org/licenses/by/4.0/).
- "Free Low Poly Vehicles Pack" (https://sketchfab.com/3d-models/free-low-poly-vehicles-pack-cb7640039e7a40679a53be705ebff50e) by RgsDev
- "Mail Icon" (https://sketchfab.com/3d-models/mail-icon-b9133b28050d43aeb973aa0f08f86441) by : AnshiNoWara
- Synty Studios : Polygon Adventure (https://assetstore.unity.com/packages/3d/environments/fantasy/polygon-adventure-pack-art-by-synty-80585)
- Kenney Assets (https://kenney.nl/assets)
- Delivery van (Alexander Rayner-Barcelli)
- Cardboard boxes pack (https://thefamousrat.itch.io/cardboard-boxes-pack) by : TheFamousRat

## Police

Luckiest Guy (https://fonts.google.com/specimen/Luckiest+Guy?preview.script=Latn)

## Scripts 

- FadeTrigger.cs : Fait un fondu au noir puis revient à l'image lorsque le joueur entre dans une zone de déclenchement.
- FloatingKey.cs : Fait flotter un objet, comme une clé, de haut en bas tout en le faisant tourner.
- FootstepController.cs : Joue des sons aléatoires de marche, de course et de saut selon les mouvements du joueur.
- GameManager.cs : Gère le déroulement du jeu (intro, décompte, partie, collision, arrivée), la vitesse, la distance, les colis et l'interface temporaire à l'écran.
- IntroSequence.cs : Conduit la camionnette en douceur de l'entrée de cour jusqu'à la route, puis lance le décompte.
- LaneInput.cs : Lit les touches du clavier et les glissements tactiles pour changer de voie et recommencer.
- OkBye.cs : Quitte le jeu à partir d'un bouton, qui est masqué dans les versions WebGL.
- PasserAuCredit.cs : Charge la scène des crédits lorsque sa méthode est appelée, généralement par un bouton.
- PauseMenu.cs : Met le jeu en pause et le reprend avec la touche Échap, et permet de retourner au menu principal ou de quitter.
- policeSiren.cs : Fait briller en alternance les matériaux rouge et bleu de la sirène.
- ProgressBarUI.cs : Met à jour votre barre de progression personnalisée, l'icône de la camionnette et le pourcentage à mesure que vous avancez sur la route.
- RoadPath.cs : Construit un trajet routier lisse avec des voies à partir de points placés dans la scène.
- rotate_globe.cs : Fait tourner continuellement le globe autour de son axe Y.
- rotate_ring.cs : Fait tourner continuellement l'anneau autour de son axe Y, dans le sens inverse du script du globe.
- SceneTrigger.cs : Charge une scène choisie après un délai lorsque le joueur entre dans une zone de déclenchement.
- Spawner.cs : Place des rangées d'obstacles le long de la route en laissant toujours une voie libre.
- SplineRoadBehaviour.cs : Garde la zone de collision d'une route générée par spline synchronisée avec son maillage.
- VanController.cs : Déplace la camionnette le long de la route et gère les changements de voie, l'inclinaison, les collisions et la collecte des colis.
- VanEvents.cs : Expose les moments clés du jeu (départ, collision, arrivée, changement de voie) sous forme d'événements configurables dans l'Inspector.
- WorldObject.cs : Définit les obstacles, les colis et le décor, y compris leurs déplacements et leur suppression.
- CameraRig.cs : Maintient un plan d'ouverture pendant l'intro, glisse derrière la camionnette pendant le décompte, puis la suit le long de la route.
- CanvasCursorHandler.cs : Affiche le curseur à l'ouverture d'un Canvas et, si l'option est cochée, le masque et le verrouille à sa fermeture.
- CommencerJeu.cs : Charge le premier niveau lorsque sa méthode est appelée, généralement par un bouton.
- CursorController.cs : Masque le curseur au démarrage et permet de l'afficher ou de le masquer au besoin.
- DialogueController.cs : Affiche des lignes de dialogue une à une avec des fondus d'apparition et de disparition.





- "https://www.vecteezy.com/free-png/white-triangle" White Triangle PNGs by Vecteezy