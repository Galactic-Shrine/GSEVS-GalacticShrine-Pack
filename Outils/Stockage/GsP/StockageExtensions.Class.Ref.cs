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

using System;
using System.IO;
using GalacticShrine.Interface.GsP;

namespace GalacticShrine.Outils.Stockage.GsP {

	/**
   * <summary>
   *   [FR] Méthodes d’extension pour utiliser directement <see cref="FichierReference"/> et <see cref="DossierReference"/>  
   *        avec <see cref="StockageInterface"/> dans le contexte GSP.  
   *   [EN] Extension methods to use <see cref="FichierReference"/> and <see cref="DossierReference"/> directly  
   *        with <see cref="StockageInterface"/> in the GSP context.
   * </summary>
   **/
	internal static class StockageExtensions {

		/**
     * <summary>
     *   [FR] Ouvre un flux en lecture pour le fichier donné via la couche <see cref="StockageInterface"/>.  
     *   [EN] Opens a read stream for the given file through the <see cref="StockageInterface"/> layer.
     * </summary>
     * <param name="Stockage">
     *   [FR] Implémentation de stockage à utiliser.  
     *   [EN] Storage implementation to use.
     * </param>
     * <param name="Fichier">
     *   [FR] Référence du fichier à ouvrir en lecture.  
     *   [EN] File reference to open for reading.
     * </param>
     * <returns>
     *   [FR] Flux lisible positionné au début du fichier.  
     *   [EN] Readable stream positioned at the beginning of the file.
     * </returns>
     * <exception cref="ArgumentNullException">
     *   [FR] Levée si <paramref name="Stockage"/> ou <paramref name="Fichier"/> est <c>null</c>.  
     *   [EN] Thrown if <paramref name="Stockage"/> or <paramref name="Fichier"/> is <c>null</c>.
     * </exception>
     **/
		public static Stream OuvrirLecture(this StockageInterface Stockage, FichierReference Fichier) {

			ArgumentNullException.ThrowIfNull(Stockage);

			ArgumentNullException.ThrowIfNull(Fichier);

			return Stockage.OuvrirLecture(Fichier.NomComplet);
		}

		/**
     * <summary>
     *   [FR] Ouvre un flux en écriture pour le fichier donné via la couche <see cref="StockageInterface"/>.  
     *   [EN] Opens a write stream for the given file through the <see cref="StockageInterface"/> layer.
     * </summary>
     * <param name="Stockage">
     *   [FR] Implémentation de stockage à utiliser.  
     *   [EN] Storage implementation to use.
     * </param>
     * <param name="Fichier">
     *   [FR] Référence du fichier à créer ou à écraser.  
     *   [EN] File reference to create or overwrite.
     * </param>
     * <param name="Ecraser">
     *   [FR] Indique s’il faut écraser le fichier existant (<c>true</c> par défaut).  
     *   [EN] Indicates whether to overwrite an existing file (<c>true</c> by default).
     * </param>
     * <returns>
     *   [FR] Flux inscriptible positionné au début du fichier.  
     *   [EN] Writable stream positioned at the beginning of the file.
     * </returns>
     * <exception cref="ArgumentNullException">
     *   [FR] Levée si <paramref name="Stockage"/> ou <paramref name="Fichier"/> est <c>null</c>.  
     *   [EN] Thrown if <paramref name="Stockage"/> or <paramref name="Fichier"/> is <c>null</c>.
     * </exception>
     **/
		public static Stream OuvrirEcriture(this StockageInterface Stockage, FichierReference Fichier, bool Ecraser = true) {

			ArgumentNullException.ThrowIfNull(Stockage);

			ArgumentNullException.ThrowIfNull(Fichier);

			return Stockage.OuvrirEcriture(Fichier.NomComplet, Ecraser);
		}

		/**
     * <summary>
     *   [FR] Indique si le fichier référencé existe via la couche <see cref="StockageInterface"/>.  
     *   [EN] Indicates whether the referenced file exists through the <see cref="StockageInterface"/> layer.
     * </summary>
     * <param name="Stockage">
     *   [FR] Implémentation de stockage à utiliser.  
     *   [EN] Storage implementation to use.
     * </param>
     * <param name="Fichier">
     *   [FR] Référence du fichier à tester.  
     *   [EN] File reference to test.
     * </param>
     * <returns>
     *   [FR] <c>true</c> si le fichier existe, sinon <c>false</c>.  
     *   [EN] <c>true</c> if the file exists, otherwise <c>false</c>.
     * </returns>
     * <exception cref="ArgumentNullException">
     *   [FR] Levée si <paramref name="Stockage"/> ou <paramref name="Fichier"/> est <c>null</c>.  
     *   [EN] Thrown if <paramref name="Stockage"/> or <paramref name="Fichier"/> is <c>null</c>.
     * </exception>
     **/
		public static bool Existe(this StockageInterface Stockage, FichierReference Fichier) {

			ArgumentNullException.ThrowIfNull(Stockage);

			ArgumentNullException.ThrowIfNull(Fichier);

			return Stockage.Existe(Fichier.NomComplet);
		}

		/**
     * <summary>
     *   [FR] Construit une nouvelle <see cref="FichierReference"/> à partir d’un dossier racine et de fragments de chemin.  
     *   [EN] Builds a new <see cref="FichierReference"/> from a root folder and path fragments.
     * </summary>
     * <param name="Racine">
     *   [FR] Dossier racine à partir duquel le chemin complet sera construit.  
     *   [EN] Root folder from which the full path will be built.
     * </param>
     * <param name="Fragments">
     *   [FR] Fragments de chemin (nom de sous-dossiers et/ou de fichier).  
     *   [EN] Path fragments (subfolder and/or file name components).
     * </param>
     * <returns>
     *   [FR] Nouvelle instance de <see cref="FichierReference"/> représentant le chemin combiné.  
     *   [EN] New <see cref="FichierReference"/> instance representing the combined path.
     * </returns>
     * <exception cref="ArgumentNullException">
     *   [FR] Levée si <paramref name="Racine"/> est <c>null</c>.  
     *   [EN] Thrown if <paramref name="Racine"/> is <c>null</c>.
     * </exception>
     **/
		public static FichierReference Combiner(this DossierReference Racine, params string[] Fragments) {

			ArgumentNullException.ThrowIfNull(Racine);

			return FichierReference.Combiner(Racine, Fragments);
		}
	}
}
