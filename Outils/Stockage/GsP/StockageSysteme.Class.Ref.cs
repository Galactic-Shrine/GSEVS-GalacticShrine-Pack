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

using System.IO;
using GalacticShrine.IO;
using GalacticShrine.Exceptions.GsP;
using GalacticShrine.Interface.GsP;

namespace GalacticShrine.Outils.Stockage.GsP {

	/**
   * <summary>
   *   [FR] Implémentation système de <see cref="StockageInterface"/> qui lit/écrit sur le disque.
   *        Si une <see cref="DossierReference"/> racine est fournie, les chemins relatifs y sont résolus.
   *   [EN] System implementation of <see cref="StockageInterface"/> that reads/writes to disk.
   *        If a root <see cref="DossierReference"/> is provided, relative paths are resolved against it.
   * </summary>
   **/
	internal sealed class StockageSysteme : StockageInterface {

		/**
		 * <summary>
		 *   [FR] Dossier racine pour les chemins relatifs (ou null pour le système de fichiers racine).
		 *   [EN] Root folder for relative paths (or null for the file system root).
		 * </summary>
		 **/
		private readonly DossierReference? _Racine;

		/**
     * <summary>
     *   [FR] Crée un stockage disque. Les chemins relatifs seront résolus depuis <paramref name="Racine"/> s’il est fourni.
     *   [EN] Creates a disk storage. Relative paths will be resolved from <paramref name="Racine"/> if provided.
     * </summary>
     **/
		public StockageSysteme(DossierReference? Racine = null) => _Racine = Racine;

		/**
     * <summary>
     *   [FR] Ouvre un flux en lecture sur un chemin (absolu ou relatif à la racine).
     *   [EN] Opens a read stream over a path (absolute or relative to the root).
     * </summary>
     **/
		public Stream OuvrirLecture(string Chemin) {

			if(string.IsNullOrWhiteSpace(value: Chemin))
				throw new GspArgumentException(Message: "Le chemin ne peut pas être vide. / Path cannot be empty.", Parametre: nameof(Chemin));

			string Plein = Resoudre(Localisation: Chemin);
			return new FileStream(path: Plein, mode: FileMode.Open, access: FileAccess.Read, share: FileShare.Read);
		}

		/**
     * <summary>
     *   [FR] Crée/remplace une ressource et retourne un flux en lecture/écriture.
     *   [EN] Creates/replaces a resource and returns a read/write stream.
     * </summary>
     **/
		public Stream OuvrirEcriture(string Chemin, bool Ecraser = true) {

			if(string.IsNullOrWhiteSpace(value: Chemin))
				throw new GspArgumentException(Message: "Le chemin ne peut pas être vide. / Path cannot be empty.", Parametre: nameof(Chemin));

			string Plein = Resoudre(Localisation: Chemin);

			// S’assure que le dossier existe
			string Dossier = Path.GetDirectoryName(path: Plein);
			if(!string.IsNullOrEmpty(value: Dossier) && !DossierReference.VerifieSiExiste(Localisation: new DossierReference(Chemins: Dossier)))
				Directory.CreateDirectory(Dossier);

			var Mode = Ecraser ? FileMode.Create : FileMode.CreateNew;
			return new FileStream(path: Plein, mode: Mode, access: FileAccess.ReadWrite, share: FileShare.None);
		}

		/**
     * <summary>
     *   [FR] Indique si une ressource existe au chemin résolu.
     *   [EN] Indicates whether a resource exists at the resolved path.
     * </summary>
     **/
		public bool Existe(string Chemin) {

			if(string.IsNullOrWhiteSpace(value: Chemin))
				return false;

			string Plein = Resoudre(Localisation: Chemin);
			return File.Exists(path: Plein);
		}

		/**
		 * <summary>
		 *   [FR] Résout un chemin absolu à partir d’un chemin donné (absolu ou relatif à la racine).
		 *   [EN] Resolves an absolute path from a given path (absolute or relative to the root).
		 * </summary>
		 **/
		private string Resoudre(string Localisation) {

			if(Path.IsPathRooted(path: Localisation))
				return Path.GetFullPath(path: Localisation);

			if(_Racine is null)
				return Path.GetFullPath(path: Localisation);

			return Path.GetFullPath(path: Chemin.Combiner(Chemin1: _Racine.NomComplet, Chemin2: Localisation));
		}
	}

}
