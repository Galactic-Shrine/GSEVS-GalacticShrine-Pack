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

namespace GalacticShrine.Enumeration.GsP {

	/**
   * <summary>
   *   [FR] Étapes de progression émises par le module GSP.  
   *   [EN] Progress steps emitted by the GSP module.
   * </summary>
   **/
	public enum EtapeProgression : byte {

		/**
		 * <summary>
		 *   [FR] Début de l’opération.  
		 *   [EN] Start of the operation.
		 * </summary>
		 **/
		Debut = 0,
		/**
		 * <summary>
		 *   [FR] Parcours des fichiers avant traitement.  
		 *   [EN] Scanning files before processing.
		 * </summary>
		 **/
		ParcoursFichiers = 1,
		/**
		 * <summary>
		 *   [FR] Compression des données.  
		 *   [EN] Data compression.
		 * </summary>
		 **/
		Compression = 2,
		/**
		 * <summary>
		 *   [FR] Cryptage des données.  
		 *   [EN] Data encryption.
		 * </summary>
		 **/
		Cryptage = 3,
		/**
		 * <summary>
		 *   [FR] Calcul des hachages pour l’intégrité des blocs.  
		 *   [EN] Calculating hashes for block integrity.
		 * </summary>
		 **/
		Hachage = 4,
		/**
		 * <summary>
		 *   [FR] Écriture des blocs dans le pack.  
		 *   [EN] Writing blocks to the pack.
		 * </summary>
		 **/
		EcritureBloc = 5,
		/**
		 * <summary>
		 *   [FR] Écriture de l’index du pack.  
		 *   [EN] Writing the pack index.
		 * </summary>
		 **/
		PatchIndex = 6,
		/**
		 * <summary>
		 *   [FR] Finalisation du pack.  
		 *   [EN] Finalizing the pack.
		 * </summary>
		 **/
		Finalisation = 7,

		/**
		 * <summary>
		 *   [FR] Lecture du header du pack.  
		 *   [EN] Reading the pack header.
		 * </summary>
		 **/
		LectureHeader = 20,
		/**
		 * <summary>
		 *   [FR] Lecture de l’index du pack.  
		 *   [EN] Reading the pack index.
		 * </summary>
		 **/
		LectureIndex = 21,
		/**
		 * <summary>
		 *   [FR] Lecture d’un bloc de données.  
		 *   [EN] Reading a data block.
		 * </summary>
		 **/
		LectureBloc = 22,
		/**
		 * <summary>
		 *   [FR] Vérification du hachage pour l’intégrité des blocs.  
		 *   [EN] Verifying the hash for block integrity.
		 * </summary>
		 **/
		VerificationHash = 23,
		/**
		 * <summary>
		 *   [FR] Décompression des données.  
		 *   [EN] Data decompression.
		 * </summary>
		 **/
		Decompression = 24,
		/**
		 * <summary>
		 *   [FR] Décryptage des données.  
		 *   [EN] Data decryption.
		 * </summary>
		 **/
		Decryptage = 25,

		/**
		 * <summary>
		 *   [FR] Opération terminée.  
		 *   [EN] Operation completed.
		 * </summary>
		 **/
		Terminee = 255
	}
}
