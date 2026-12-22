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

#nullable enable
using GalacticShrine.Enumeration.Compression;

namespace GalacticShrine.Stockage.GsP {

	/**
	 * <summary>
	 *   [FR] Décrit un algorithme de compression officiellement supporté par le format GsP.
	 *   [EN] Describes a compression algorithm officially supported by the GsP format.
	 * </summary>
	 **/
	public sealed class InformationCompressionGsP {

		/**
		 * <summary>
		 *   [FR] Algorithme logique.
		 *   [EN] Logical algorithm.
		 * </summary>
		 **/
		public Algorithmes Algorithme { get; }

		/**
		 * <summary>
		 *   [FR] Identifiant binaire stable écrit dans l'index GsP.
		 *   [EN] Stable binary identifier written in the GsP index.
		 * </summary>
		 **/
		public byte Identifiant { get; }

		/**
		 * <summary>
		 *   [FR] Nom officiel lisible de l'algorithme.
		 *   [EN] Official human-readable algorithm name.
		 * </summary>
		 **/
		public string Nom { get; }

		/**
		 * <summary>
		 *   [FR] Indique si l'algorithme compresse réellement les données.
		 *   [EN] Indicates whether the algorithm actually compresses data.
		 * </summary>
		 **/
		public bool EstCompresseur { get; }

		internal InformationCompressionGsP(Algorithmes Algorithme, byte Identifiant, string Nom, bool EstCompresseur) {
			this.Algorithme = Algorithme;
			this.Identifiant = Identifiant;
			this.Nom = Nom;
			this.EstCompresseur = EstCompresseur;
		}
	}
}
