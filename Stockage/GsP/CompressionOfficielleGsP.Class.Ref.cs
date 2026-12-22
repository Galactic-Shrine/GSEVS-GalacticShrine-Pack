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
using GalacticShrine.Enumeration.Compression;
using GalacticShrine.Exceptions.GsP;

namespace GalacticShrine.Stockage.GsP {

	/**
	 * <summary>
	 *   [FR] Centralise les algorithmes de compression officiellement supportés par GsP.
	 *   [EN] Centralizes compression algorithms officially supported by GsP.
	 * </summary>
	 **/
	public static class CompressionOfficielleGsP {

		private static readonly InformationCompressionGsP[] _AlgorithmesSupportes = new[] {
			new InformationCompressionGsP(Algorithmes.Aucun, 0, "Aucun", false),
			new InformationCompressionGsP(Algorithmes.GZip, 1, "GZip", true),
			new InformationCompressionGsP(Algorithmes.Deflate, 2, "Deflate", true),
			new InformationCompressionGsP(Algorithmes.Brotli, 3, "Brotli", true)
		};

		/**
		 * <summary>
		 *   [FR] Algorithme de compression recommandé par défaut pour GsP.
		 *   [EN] Default recommended compression algorithm for GsP.
		 * </summary>
		 **/
		public static Algorithmes AlgorithmeParDefaut => Algorithmes.GZip;

		/**
		 * <summary>
		 *   [FR] Algorithmes officiellement supportés.
		 *   [EN] Officially supported algorithms.
		 * </summary>
		 **/
		public static IReadOnlyList<InformationCompressionGsP> AlgorithmesSupportes => Array.AsReadOnly(_AlgorithmesSupportes);

		/**
		 * <summary>
		 *   [FR] Indique si l'algorithme est supporté officiellement.
		 *   [EN] Indicates whether the algorithm is officially supported.
		 * </summary>
		 **/
		public static bool EstSupporte(Algorithmes Algorithme) {

			foreach(InformationCompressionGsP Information in _AlgorithmesSupportes) {

				if(Information.Algorithme == Algorithme)
					return true;
			}

			return false;
		}

		/**
		 * <summary>
		 *   [FR] Indique si l'identifiant binaire est supporté officiellement.
		 *   [EN] Indicates whether the binary identifier is officially supported.
		 * </summary>
		 **/
		public static bool EstIdentifiantSupporte(byte Identifiant) {

			foreach(InformationCompressionGsP Information in _AlgorithmesSupportes) {

				if(Information.Identifiant == Identifiant)
					return true;
			}

			return false;
		}

		/**
		 * <summary>
		 *   [FR] Valide un algorithme de compression GsP.
		 *   [EN] Validates a GsP compression algorithm.
		 * </summary>
		 **/
		public static void ValiderAlgorithme(Algorithmes Algorithme) {

			if(!EstSupporte(Algorithme))
				throw new GspNonSupportesException($"Algorithme de compression GsP non supporté : {Algorithme} ({(byte)Algorithme}). / Unsupported GsP compression algorithm: {Algorithme} ({(byte)Algorithme}).");
		}

		/**
		 * <summary>
		 *   [FR] Valide un identifiant binaire de compression GsP.
		 *   [EN] Validates a GsP compression binary identifier.
		 * </summary>
		 **/
		public static void ValiderIdentifiant(byte Identifiant) {

			if(!EstIdentifiantSupporte(Identifiant))
				throw new GspNonSupportesException($"Identifiant de compression GsP non supporté : {Identifiant}. / Unsupported GsP compression identifier: {Identifiant}.");
		}

		/**
		 * <summary>
		 *   [FR] Obtient les informations officielles d'un algorithme.
		 *   [EN] Gets official information for an algorithm.
		 * </summary>
		 **/
		public static InformationCompressionGsP ObtenirInformation(Algorithmes Algorithme) {

			foreach(InformationCompressionGsP Information in _AlgorithmesSupportes) {

				if(Information.Algorithme == Algorithme)
					return Information;
			}

			throw new GspNonSupportesException($"Algorithme de compression GsP non supporté : {Algorithme} ({(byte)Algorithme}). / Unsupported GsP compression algorithm: {Algorithme} ({(byte)Algorithme}).");
		}

		/**
		 * <summary>
		 *   [FR] Obtient les informations officielles d'un identifiant binaire.
		 *   [EN] Gets official information for a binary identifier.
		 * </summary>
		 **/
		public static InformationCompressionGsP ObtenirInformation(byte Identifiant) {

			foreach(InformationCompressionGsP Information in _AlgorithmesSupportes) {

				if(Information.Identifiant == Identifiant)
					return Information;
			}

			throw new GspNonSupportesException($"Identifiant de compression GsP non supporté : {Identifiant}. / Unsupported GsP compression identifier: {Identifiant}.");
		}

		/**
		 * <summary>
		 *   [FR] Convertit un algorithme en identifiant binaire stable.
		 *   [EN] Converts an algorithm to a stable binary identifier.
		 * </summary>
		 **/
		public static byte ObtenirIdentifiant(Algorithmes Algorithme) => ObtenirInformation(Algorithme).Identifiant;

		/**
		 * <summary>
		 *   [FR] Convertit un identifiant binaire en algorithme.
		 *   [EN] Converts a binary identifier to an algorithm.
		 * </summary>
		 **/
		public static Algorithmes ConvertirIdentifiant(byte Identifiant) => ObtenirInformation(Identifiant).Algorithme;

		/**
		 * <summary>
		 *   [FR] Obtient le nom officiel de l'algorithme.
		 *   [EN] Gets the official algorithm name.
		 * </summary>
		 **/
		public static string ObtenirNom(Algorithmes Algorithme) => ObtenirInformation(Algorithme).Nom;
	}
}
