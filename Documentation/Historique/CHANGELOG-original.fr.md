# Changelog

Toutes les modifications notables du dépôt `GSEVS-GalacticShrine-Pack` doivent être documentées dans ce fichier.

Format inspiré de [Keep a Changelog](https://keepachangelog.com/fr/1.1.0/).
Ce projet utilise une logique de versionnement alignée sur les versions d'assembly du projet `.csproj`.

---

## [1.0.0.61] - 2026-07-12

### Modifié

- Simplification et normalisation des clés de traduction selon une convention courte et explicite en `PascalCase`.
- Suppression des préfixes et formulations redondants tels que `MessageException`, les articles grammaticaux et le suffixe `AvecVars`.
- Mise à jour des ressources de toutes les cultures, des classes `Resources.Designer.cs` et de toutes les références C#.


## [1.0.0.60] - 2026-07-12

### Corrigé

- Révision des traductions de toutes les cultures prises en charge.
- Normalisation de la ponctuation et conservation des paramètres de format.
- Correction des contresens, artefacts de traduction et termes techniques protégés.
- Déclaration explicite du français comme langue neutre de l’assembly.

## [1.0.0.59] - 2026-07-12

### Corrigé

- Conversion des erreurs de déchiffrement de la DLL `GalacticShrine.Securite` en `GspValidationException` dans les lecteurs GsP V1 et V2.
- Conversion d’une extension de paquet non officielle en anomalie `CheminPaquet` lors d’une vérification complète, au lieu de laisser remonter `GspArgumentException`.

## [1.0.0.58] - 2026-07-12

### Modifié

- Utilisation des ressources localisées pour la création, la liste, la validation et l’extraction des paquets GsP.
- Localisation des messages de version non prise en charge, de signature invalide et de somme de contrôle.
- Ajout de la journalisation localisée des fichiers ajoutés, trouvés et extraits.

### Supprimé

- Suppression de la clé redondante `FichierGspInvalide`, remplacée par le message plus précis `LeFichierGspNEstPasConformeAuFormatAttendu`.

## [1.0.0.56] - 2026-07-04

### Résumé

Cette version initialise la DLL dédiée au format `.GsP` / Galactic-Shrine Package. Elle regroupe création, ouverture, extraction, validation, manifeste, compression, cryptage, signature globale, streaming et progression.

### Dépôt

- Projet `GalacticShrine.Pack` : dépôt `GSEVS-GalacticShrine-Pack`.
- Modèle cible : une DLL = un dépôt GitHub dédié.

### Dépendances projet

- `GalacticShrine.Compression`
- `GalacticShrine.Securite`
- `GalacticShrine`

### Ajouté

- Ajout du point d’entrée `GsP` et de `ArchiveGsP`.
- Ajout des services de format `Version1` et `Version2`.
- Ajout des paramètres GsP : chemins, compression, cryptage, hachage, journalisation, manifeste, progression, signature globale et streaming.
- Ajout du manifeste, de l’en-tête, de l’index, des entrées, anomalies et résultats de vérification.
- Ajout des exceptions GsP spécialisées.
- Ajout des interfaces de format, journalisation, progression et stockage.
- Ajout du support de compression, cryptage, signature globale, validation et streaming.

### Notes

- Première entrée de changelog créée à partir de l’état réel de l’archive récente.
- Les changements antérieurs éventuels ne sont pas détaillés dans ce dépôt.
