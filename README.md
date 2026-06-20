# Machine-learning-agent-target-chase

Projet Unity basé sur ML-Agents.

## Description

Ce projet contient une scène 3D dans laquelle un agent apprend à se déplacer vers une cible `Bone` tout en évitant les obstacles `wall`.

L'environnement utilise:
- Unity 2022.3
- ML-Agents
- Starter Assets pour le personnage et la caméra
- URP pour le rendu

## Objectif

Le but est d'entraîner un agent de renforcement à:
- observer sa position et celle de la cible
- se déplacer sur les axes X/Z
- recevoir une récompense quand il atteint la cible
- être pénalisé en cas de collision avec les murs

## Contenu principal

- `Assets/Scripts/MovingToTarget.cs`
- `Assets/Scripts/MovingToTarget1.cs`
- `Assets/Scenes/SampleScene.unity`
- `Assets/Scripts/My Behavior.onnx`

## Remarque

Le projet contient déjà un modèle ONNX pour l'inférence et des assets de décor/personnage pour la scène de démonstration.

