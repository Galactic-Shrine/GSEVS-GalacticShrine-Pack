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
using GalacticShrine.Enumeration.Securite;

namespace GalacticShrine.Stockage.GsP {

	/**
	 * <summary>
	 *   [FR] Représente les informations officielles d'une signature globale GsP.
	 *   [EN] Represents the official information of a GsP global signature.
	 * </summary>
	 **/
	public sealed class InformationSignatureGlobaleGsP {

		/**
		 * <summary>
		 *   [FR] Mode de signature globale.
		 *   [EN] Global signature mode.
		 * </summary>
		 **/
		public SignatureGlobaleMode Mode { get; init; }

		/**
		 * <summary>
		 *   [FR] Algorithme de hachage utilisé.
		 *   [EN] Hash algorithm used.
		 * </summary>
		 **/
		public Hachage Algorithme { get; init; }

		/**
		 * <summary>
		 *   [FR] Nom lisible de la signature globale.
		 *   [EN] Human-readable global signature name.
		 * </summary>
		 **/
		public string Nom { get; init; } = string.Empty;

		/**
		 * <summary>
		 *   [FR] Longueur attendue de la signature binaire en octets.
		 *   [EN] Expected binary signature length in bytes.
		 * </summary>
		 **/
		public int Longueur { get; init; }

		/**
		 * <summary>
		 *   [FR] Indique si le mode utilise une clé HMAC.
		 *   [EN] Indicates whether the mode uses an HMAC key.
		 * </summary>
		 **/
		public bool UtiliseCle { get; init; }
	}
}
