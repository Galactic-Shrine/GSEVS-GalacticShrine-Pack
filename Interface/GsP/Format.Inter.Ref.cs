/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 *
 * This Source Code Form is subject to the terms of the Mozilla Public License, v. 2.0.
 * If a copy of the MPL was not distributed with this file, You can obtain one at https://mozilla.org/MPL/2.0/.
 * Modifications to this file must be shared under the same Mozilla Public License, v. 2.0.
 *
 * Cette Forme de Code Source est soumise aux termes de la Licence Publique Mozilla, version 2.0.
 * Si une copie de la MPL ne vous a pas été distribuée avec ce fichier, vous pouvez en obtenir une à l'adresse suivante : https://mozilla.org/MPL/2.0/.
 * Les modifications apportées à ce fichier doivent être partagées sous la même Licence Publique Mozilla, v. 2.0.
 **/

using System.Collections.Generic;
using System.IO;
using GalacticShrine.Enumeration.GsP;

namespace GalacticShrine.Interface.GsP {

	/**
   * <summary>
   *   [FR] Contrat interne pour un gestionnaire de format GSP (V1, V2, ...).  
   *   [EN] Internal contract for a GSP format handler (V1, V2, ...).
   * </summary>
   * <remarks>
   *   [FR] Chaque implémentation encapsule la logique propre à une version de format  
   *        (validation, layout binaire, pipeline compression/cryptage, etc.).  
   *   [EN] Each implementation encapsulates the logic for a specific format version  
   *        (validation, binary layout, compression/encryption pipeline, etc.).
   * </remarks>
   **/
	internal interface FormatInterface {

		/**
     * <summary>
     *   [FR] Version de format gérée par cette implémentation.  
     *   [EN] Format version handled by this implementation.
     * </summary>
     **/
		VersionPack Version { get; }

		/**
     * <summary>
     *   [FR] Ajoute un fichier à la liste d’attente pour la prochaine création de pack.  
     *   [EN] Adds a file to the pending list for the next pack creation.
     * </summary>
     **/
		void Ajouter(FichierReference Source, string NomInterne, string Meta);

		/**
     * <summary>
     *   [FR] Supprime un fichier de la liste des fichiers en attente.  
     *   [EN] Removes a file from the pending list.
     * </summary>
     **/
		bool SupprimerFichierEnAttente(string NomInterne);

		/**
     * <summary>
     *   [FR] Vide la liste des fichiers en attente.  
     *   [EN] Clears the list of pending files.
     * </summary>
     **/
		void ViderFichiersEnAttente();

		/**
     * <summary>
     *   [FR] Crée une archive GSP selon la version gérée.  
     *   [EN] Creates a GSP archive according to the handled version.
     * </summary>
     **/
		void Creer(FichierReference FichierArchive, string NomPack, string Createur, string MetaDonnees);

		/**
     * <summary>
     *   [FR] Ouvre une archive existante et charge ses métadonnées en mémoire.  
     *   [EN] Opens an existing archive and loads its metadata into memory.
     * </summary>
     **/
		void Ouvrir(FichierReference FichierArchive);

		/**
     * <summary>
     *   [FR] Ferme l’archive actuellement ouverte.  
     *   [EN] Closes the currently opened archive.
     * </summary>
     **/
		void Fermer();

		/**
     * <summary>
     *   [FR] Liste les fichiers présents dans l’archive ouverte.  
     *   [EN] Lists the files present in the opened archive.
     * </summary>
     **/
		IReadOnlyList<(string NomInterne, long TailleOriginale, long TailleCompressee)> Lister();

		/**
     * <summary>
     *   [FR] Lit en mémoire le contenu déchiffré/décompressé d’un fichier interne.  
     *   [EN] Reads the decrypted/decompressed content of an internal file into memory.
     * </summary>
     **/
		byte[] Lire(string NomInterne);

		/**
     * <summary>
     *   [FR] Lit en flux le contenu déchiffré/décompressé d’un fichier interne.  
     *   [EN] Reads the decrypted/decompressed content of an internal file as a stream.
     * </summary>
     **/
		Stream LireStream(string NomInterne);

		/**
     * <summary>
     *   [FR] Extrait un fichier interne vers une destination exacte.  
     *   [EN] Extracts an internal file to an exact destination file.
     * </summary>
     **/
		void Extraire(string NomInterne, FichierReference Destination);

		/**
     * <summary>
     *   [FR] Extrait un fichier interne vers un répertoire, en conservant son nom logique.  
     *   [EN] Extracts an internal file to a directory, keeping its logical name.
     * </summary>
     **/
		void Extraire(string NomInterne, DossierReference RepertoireDestination);

		/**
     * <summary>
     *   [FR] Copie le contenu d’un fichier interne vers un flux de destination.  
     *   [EN] Copies the content of an internal file to a destination stream.
     * </summary>
     **/
		void CopierDans(string NomInterne, Stream Destination);
	}
}
