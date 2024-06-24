# Shah Mat

Shah Mat est un jeu RPG 2D où vous contrôlez différentes pièces d'échecs pour vaincre le roi adverse. L'objectif est de naviguer à travers les niveaux, éviter les ennemis et utiliser stratégiquement les capacités uniques de chaque pièce d'échecs pour toucher le roi adverse sans se faire attraper par les pièces ennemies.

## Présentation du Gameplay

- **Objectif**: Toucher le roi adverse pour remporter le niveau.
- **Condition de Défaite**: Collision avec une pièce ennemie, ce qui entraîne le redémarrage du niveau.
- **Transformation**: Vous pouvez vous transformer en différentes pièces d'échecs en utilisant les touches de 1 à 5, chacune ayant ses propres caractéristiques de mouvement et capacités.

## Transformations des Pièces d'Échecs

1. **Pion**
   - **Mouvement**: Se déplace horizontalement ou verticalement.
   - **Vitesse**: Lente.
   - **Taille**: Petite.
   - **Vie**: 1
   - **Dégat**: 1

2. **Fou**
   - **Mouvement**: Se déplace en diagonale (nécessite d'appuyer sur deux touches simultanément).
   - **Vitesse**: Très rapide.
   - **Taille**: Moyenne.
   - **Vie**: 2
   - **Dégat**: 1

3. **Cavalier**
   - **Mouvement**: Téléporte de 3 unités dans n'importe quelle direction.
   - **Vitesse**: None.
   - **Taille**: Moyenne.
   - **Vie**: 2
   - **Dégat**: 1

4. **Tour**
   - **Mouvement**: Se déplace horizontalement ou verticalement.
   - **Vitesse**: Plus rapide que le Pion.
   - **Taille**: Moyenne.
   - **Vie**: 5
   - **Dégat**: 1

5. **Reine**
   - **Mouvement**: Se déplace dans toutes les directions (comme une combinaison de Fou et Tour).
   - **Vitesse**: Rapide.
   - **Taille**: Grande.
   - **Vie**: 3
   - **Dégat**: 2

## Ennemies

- **Roi adverse**: Touchez-le pour passer au niveau suivant (ou précédent attention), rien de plus simple.
- **Reine adverse**: Elle se balade sur la carte avec ses copines. Avec sa carrure de reine, elle a 50% de vous infliger 1 point de dégat - elle n'a pas été élevée pour la guerre -, et vous avez 50% de chance de lui en infliger - mais elle est tenace avec ses 9 points de vie. Elle est très rapide et si elle vous voit, fuyez, elle risque de vous pousser dans l'eau, elle sait se défendre !

## Stratégie

Pour réussir dans les 4 niveaux du jeu, vous devrez vous transformer stratégiquement en différentes pièces d'échecs pour tirer parti de leurs capacités uniques :

- Utilisez le **Pion** pour naviguer dans des passages étroits grâce à sa petite taille.
- Utilisez le **Fou** pour traverser rapidement la carte en utilisant le mouvement diagonal (une bonne alternative à la Reine).
- Employez le **Cavalier** pour se téléporter au-delà des obstacles ou des ennemis.
- Choisissez la **Tour** pour un équilibre entre vitesse et résistance contre les attaques ennemies.
- Utilisez la **Reine** pour un mouvement polyvalent et une durabilité permettant de résister aux rencontres avec les ennemis.

## Contrôles

- **1**: Se transformer en Pion
- **2**: Se transformer en Fou
- **3**: Se transformer en Cavalier
- **4**: Se transformer en Tour
- **5**: Se transformer en Reine
- **zqsd ou flèches directionnelles**: Pour se déplacer