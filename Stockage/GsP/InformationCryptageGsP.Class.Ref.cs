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
using GalacticShrine.Enumeration.GsP;
using GalacticShrine.Enumeration.Securite;

namespace GalacticShrine.Stockage.GsP {

	/**
	 * <summary>
	 *   [FR] Décrit une configuration de cryptage officiellement supportée par le format GsP.
	 *   [EN] Describes an encryption configuration officially supported by the GsP format.
	 * </summary>
	 **/
	public sealed class InformationCryptageGsP {

		/**
		 * <summary>
		 *   [FR] Type logique de cryptage.
		 *   [EN] Logical encryption type.
		 * </summary>
		 **/
		public CryptageType Type { get; }

		/**
		 * <summary>
		 *   [FR] Mode technique de cryptage.
		 *   [EN] Technical encryption mode.
		 * </summary>
		 **/
		public CryptageMode Mode { get; }

		/**
		 * <summary>
		 *   [FR] Version minimale du format GsP nécessaire.
		 *   [EN] Minimum GsP format version required.
		 * </summary>
		 **/
		public VersionPack VersionMinimale { get; }

		/**
		 * <summary>
		 *   [FR] Nom officiel lisible.
		 *   [EN] Official human-readable name.
		 * </summary>
		 **/
		public string Nom { get; }

		/**
		 * <summary>
		 *   [FR] Indique si une clé API est nécessaire.
		 *   [EN] Indicates whether an API key is required.
		 * </summary>
		 **/
		public bool NecessiteCleApi { get; }

		/**
		 * <summary>
		 *   [FR] Indique si un mot de passe est nécessaire.
		 *   [EN] Indicates whether a password is required.
		 * </summary>
		 **/
		public bool NecessiteMotDePasse { get; }

		internal InformationCryptageGsP(CryptageType Type, CryptageMode Mode, VersionPack VersionMinimale, string Nom, bool NecessiteCleApi, bool NecessiteMotDePasse) {

			this.Type = Type;
			this.Mode = Mode;
			this.VersionMinimale = VersionMinimale;
			this.Nom = Nom;
			this.NecessiteCleApi = NecessiteCleApi;
			this.NecessiteMotDePasse = NecessiteMotDePasse;
		}
	}
}
