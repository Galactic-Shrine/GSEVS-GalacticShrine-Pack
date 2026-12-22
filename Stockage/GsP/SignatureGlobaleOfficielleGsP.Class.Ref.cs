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
using System;
using System.Collections.Generic;
using System.Linq;
using GalacticShrine.Enumeration.Compression;
using GalacticShrine.Enumeration.Securite;
using GalacticShrine.Exceptions.GsP;

namespace GalacticShrine.Stockage.GsP {

	/**
	 * <summary>
	 *   [FR] Fournit le registre officiel des signatures globales GsP.
	 *   [EN] Provides the official registry of GsP global signatures.
	 * </summary>
	 **/
	public static class SignatureGlobaleOfficielleGsP {

		private static readonly IReadOnlyList<Hachage> _AlgorithmesSupportes = new[] {
			Hachage.MD5,
			Hachage.SHA1,
			Hachage.SHA256,
			Hachage.SHA384,
			Hachage.SHA512
		};

		private static readonly IReadOnlyList<SignatureGlobaleMode> _ModesSupportes = new[] {
			SignatureGlobaleMode.Aucune,
			SignatureGlobaleMode.Hash,
			SignatureGlobaleMode.Hmac
		};

		/**
		 * <summary>
		 *   [FR] Algorithme officiel par défaut pour la signature globale.
		 *   [EN] Official default algorithm for the global signature.
		 * </summary>
		 **/
		public static Hachage AlgorithmeParDefaut => Hachage.SHA256;

		/**
		 * <summary>
		 *   [FR] Mode officiel par défaut quand la signature globale est activée.
		 *   [EN] Official default mode when global signature is enabled.
		 * </summary>
		 **/
		public static SignatureGlobaleMode ModeParDefaut => SignatureGlobaleMode.Hash;

		/**
		 * <summary>
		 *   [FR] Modes officiellement supportés.
		 *   [EN] Officially supported modes.
		 * </summary>
		 **/
		public static IReadOnlyList<SignatureGlobaleMode> ModesSupportes => _ModesSupportes;

		/**
		 * <summary>
		 *   [FR] Algorithmes officiellement supportés.
		 *   [EN] Officially supported algorithms.
		 * </summary>
		 **/
		public static IReadOnlyList<Hachage> AlgorithmesSupportes => _AlgorithmesSupportes;

		/**
		 * <summary>
		 *   [FR] Retourne true si le mode est supporté.
		 *   [EN] Returns true if the mode is supported.
		 * </summary>
		 **/
		public static bool EstModeSupporte(SignatureGlobaleMode Mode) => _ModesSupportes.Contains(Mode);

		/**
		 * <summary>
		 *   [FR] Retourne true si l'algorithme est supporté.
		 *   [EN] Returns true if the algorithm is supported.
		 * </summary>
		 **/
		public static bool EstAlgorithmeSupporte(Hachage Algorithme) => _AlgorithmesSupportes.Contains(Algorithme);

		/**
		 * <summary>
		 *   [FR] Valide un mode officiel de signature globale.
		 *   [EN] Validates an official global signature mode.
		 * </summary>
		 **/
		public static void ValiderMode(SignatureGlobaleMode Mode) {
			if(!EstModeSupporte(Mode))
				throw new GspNonSupportesException($"Mode de signature globale GsP non supporté : {Mode} ({(byte)Mode}). / Unsupported GsP global signature mode: {Mode} ({(byte)Mode}).");
		}

		/**
		 * <summary>
		 *   [FR] Valide un algorithme officiel de signature globale.
		 *   [EN] Validates an official global signature algorithm.
		 * </summary>
		 **/
		public static void ValiderAlgorithme(Hachage Algorithme) {
			if(!EstAlgorithmeSupporte(Algorithme))
				throw new GspNonSupportesException($"Algorithme de signature globale GsP non supporté : {Algorithme} ({(int)Algorithme}). / Unsupported GsP global signature algorithm: {Algorithme} ({(int)Algorithme}).");
		}

		/**
		 * <summary>
		 *   [FR] Valide une configuration complète de signature globale.
		 *   [EN] Validates a complete global signature configuration.
		 * </summary>
		 **/
		public static void ValiderConfiguration(SignatureGlobaleMode Mode, Hachage Algorithme, byte[]? Cle = null) {
			ValiderMode(Mode);

			if(Mode == SignatureGlobaleMode.Aucune)
				return;

			ValiderAlgorithme(Algorithme);

			if(Mode == SignatureGlobaleMode.Hmac && (Cle is null || Cle.Length == 0))
				throw new GspArgumentException(
					"La clé HMAC de signature globale ne peut pas être vide. / The global signature HMAC key cannot be empty.",
					nameof(Cle)
				);
		}

		/**
		 * <summary>
		 *   [FR] Retourne la longueur binaire attendue pour un algorithme.
		 *   [EN] Returns the expected binary length for an algorithm.
		 * </summary>
		 **/
		public static int ObtenirLongueurSignature(Hachage Algorithme) {
			ValiderAlgorithme(Algorithme);

			return Algorithme switch {
				Hachage.MD5 => 16,
				Hachage.SHA1 => 20,
				Hachage.SHA256 => 32,
				Hachage.SHA384 => 48,
				Hachage.SHA512 => 64,
				_ => throw new GspNonSupportesException($"Algorithme de signature globale GsP non supporté : {Algorithme}.")
			};
		}

		/**
		 * <summary>
		 *   [FR] Retourne le nom officiel d'une signature globale.
		 *   [EN] Returns the official name of a global signature.
		 * </summary>
		 **/
		public static string ObtenirNom(SignatureGlobaleMode Mode, Hachage Algorithme) {
			ValiderMode(Mode);

			if(Mode == SignatureGlobaleMode.Aucune)
				return "Aucune";

			ValiderAlgorithme(Algorithme);
			return Mode == SignatureGlobaleMode.Hmac ? $"HMAC-{Algorithme}" : Algorithme.ToString();
		}

		/**
		 * <summary>
		 *   [FR] Crée une description officielle de la signature globale.
		 *   [EN] Creates an official global signature description.
		 * </summary>
		 **/
		public static InformationSignatureGlobaleGsP ObtenirInformation(SignatureGlobaleMode Mode, Hachage Algorithme) {
			ValiderMode(Mode);

			if(Mode == SignatureGlobaleMode.Aucune) {
				return new InformationSignatureGlobaleGsP {
					Mode = Mode,
					Algorithme = Algorithme,
					Nom = "Aucune",
					Longueur = 0,
					UtiliseCle = false
				};
			}

			ValiderAlgorithme(Algorithme);
			return new InformationSignatureGlobaleGsP {
				Mode = Mode,
				Algorithme = Algorithme,
				Nom = ObtenirNom(Mode, Algorithme),
				Longueur = ObtenirLongueurSignature(Algorithme),
				UtiliseCle = Mode == SignatureGlobaleMode.Hmac
			};
		}
	}
}
