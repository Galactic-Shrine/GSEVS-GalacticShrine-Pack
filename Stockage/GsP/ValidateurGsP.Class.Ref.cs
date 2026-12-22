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
using System.IO;
using GalacticShrine.Enumeration.Compression;
using GalacticShrine.Enumeration.GsP;
using GalacticShrine.Enumeration.Securite;
using GalacticShrine.Exceptions.GsP;

namespace GalacticShrine.Stockage.GsP {

	/**
	 * <summary>
	 *   [FR] Fournit les validations officielles communes du format GsP.
	 *   [EN] Provides common official validations for the GsP format.
	 * </summary>
	 **/
	public static class ValidateurGsP {

		/**
		 * <summary>
		 *   [FR] Valide qu'une version de format est supportée.
		 *   [EN] Validates that a format version is supported.
		 * </summary>
		 **/
		public static void ValiderVersionSupportee(VersionPack Version) {

			if(!ConstantesGsP.EstVersionSupportee(Version))
				throw new GspNonSupportesException(
					$"Version GsP non supportée : {Version}. / Unsupported GsP version: {Version}."
				);
		}

		/**
		 * <summary>
		 *   [FR] Valide le chemin d'un paquet GsP.
		 *   [EN] Validates the path of a GsP package.
		 * </summary>
		 **/
		public static void ValiderCheminPaquet(string CheminDuPaquet, bool ExtensionObligatoire = true) {

			if(string.IsNullOrWhiteSpace(CheminDuPaquet))
				throw new GspArgumentException("Le chemin du paquet GsP ne peut pas être vide.", nameof(CheminDuPaquet));

			if(Path.EndsInDirectorySeparator(CheminDuPaquet))
				throw new GspArgumentException("Le chemin du paquet GsP doit désigner un fichier, pas un dossier.", nameof(CheminDuPaquet));

			if(ExtensionObligatoire && !string.Equals(Path.GetExtension(CheminDuPaquet), ConstantesGsP.Extension, StringComparison.OrdinalIgnoreCase))
				throw new GspArgumentException(
					$"Le fichier paquet doit utiliser l'extension officielle {ConstantesGsP.Extension}.",
					nameof(CheminDuPaquet)
				);
		}

		/**
		 * <summary>
		 *   [FR] Valide le chemin d'un paquet GsP.
		 *   [EN] Validates the path of a GsP package.
		 * </summary>
		 **/
		public static void ValiderCheminPaquet(FichierReference FichierArchive, bool ExtensionObligatoire = true) {

			ArgumentNullException.ThrowIfNull(FichierArchive);
			ValiderCheminPaquet(FichierArchive.NomComplet, ExtensionObligatoire);
		}

		/**
		 * <summary>
		 *   [FR] Valide l'existence d'un paquet GsP à ouvrir.
		 *   [EN] Validates that a GsP package exists before opening.
		 * </summary>
		 **/
		public static void ValiderPaquetExiste(string CheminDuPaquet) {

			ValiderCheminPaquet(CheminDuPaquet);

			if(!File.Exists(CheminDuPaquet))
				throw new GspFichierIntrouvableException($"Paquet GsP introuvable : {CheminDuPaquet}.", CheminDuPaquet);
		}

		/**
		 * <summary>
		 *   [FR] Valide l'existence d'un paquet GsP à ouvrir.
		 *   [EN] Validates that a GsP package exists before opening.
		 * </summary>
		 **/
		public static void ValiderPaquetExiste(FichierReference FichierArchive) {

			ArgumentNullException.ThrowIfNull(FichierArchive);
			ValiderPaquetExiste(FichierArchive.NomComplet);
		}

		/**
		 * <summary>
		 *   [FR] Valide l'existence d'un fichier source.
		 *   [EN] Validates that a source file exists.
		 * </summary>
		 **/
		public static void ValiderFichierSourceExiste(string CheminSource) {

			if(string.IsNullOrWhiteSpace(CheminSource))
				throw new GspArgumentException("Le chemin du fichier source ne peut pas être vide.", nameof(CheminSource));

			if(!File.Exists(CheminSource))
				throw new GspFichierIntrouvableException($"Fichier source GsP introuvable : {CheminSource}.", CheminSource);
		}

		/**
		 * <summary>
		 *   [FR] Valide l'existence d'un fichier source.
		 *   [EN] Validates that a source file exists.
		 * </summary>
		 **/
		public static void ValiderFichierSourceExiste(FichierReference Source) {

			ArgumentNullException.ThrowIfNull(Source);
			ValiderFichierSourceExiste(Source.NomComplet);
		}

		/**
		 * <summary>
		 *   [FR] Valide l'existence d'un dossier source.
		 *   [EN] Validates that a source directory exists.
		 * </summary>
		 **/
		public static void ValiderDossierSourceExiste(string DossierSource) {

			if(string.IsNullOrWhiteSpace(DossierSource))
				throw new GspArgumentException("Le chemin du dossier source ne peut pas être vide.", nameof(DossierSource));

			if(!Directory.Exists(DossierSource))
				throw new GspFichierIntrouvableException($"Dossier source GsP introuvable : {DossierSource}.", DossierSource);
		}

		/**
		 * <summary>
		 *   [FR] Valide l'existence d'un dossier source.
		 *   [EN] Validates that a source directory exists.
		 * </summary>
		 **/
		public static void ValiderDossierSourceExiste(DossierReference DossierSource) {

			ArgumentNullException.ThrowIfNull(DossierSource);
			ValiderDossierSourceExiste(DossierSource.NomComplet);
		}

		/**
		 * <summary>
		 *   [FR] Valide les informations minimales du paquet à créer.
		 *   [EN] Validates minimal package metadata for creation.
		 * </summary>
		 **/
		public static void ValiderInformationsPaquet(string NomDuPaquet, string Createur) {

			if(string.IsNullOrWhiteSpace(NomDuPaquet))
				throw new GspArgumentException("Le nom du paquet GsP ne peut pas être vide.", nameof(NomDuPaquet));

			if(string.IsNullOrWhiteSpace(Createur))
				throw new GspArgumentException("Le créateur du paquet GsP ne peut pas être vide.", nameof(Createur));
		}

		/**
		 * <summary>
		 *   [FR] Normalise et valide un nom interne selon la version GsP.
		 *   [EN] Normalizes and validates an internal name according to the GsP version.
		 * </summary>
		 **/
		public static string NormaliserNomInterne(VersionPack Version, string NomInterne) {

			return Version switch {
				VersionPack.V1 => NormaliserNomInterneV1(NomInterne),
				VersionPack.V2 => NormaliserNomInterneV2(NomInterne),
				_ => throw new GspNonSupportesException($"Version GsP non supportée pour un nom interne : {Version}.")
			};
		}

		/**
		 * <summary>
		 *   [FR] Normalise et valide un nom interne V1, limité à la racine.
		 *   [EN] Normalizes and validates a V1 internal name, limited to the root.
		 * </summary>
		 **/
		public static string NormaliserNomInterneV1(string NomInterne) {

			string NomNormalise = NormaliserNomInterneCommun(NomInterne);

			if(NomNormalise.Contains('/'))
				throw new GspArgumentException(
					"En V1, le nom interne doit être à la racine (sans séparateur de répertoire). / In V1, internal names must be root-only (no directory separator).",
					nameof(NomInterne)
				);

			return NomNormalise;
		}

		/**
		 * <summary>
		 *   [FR] Normalise et valide un nom interne V2 hiérarchique.
		 *   [EN] Normalizes and validates a V2 hierarchical internal name.
		 * </summary>
		 **/
		public static string NormaliserNomInterneV2(string NomInterne) => NormaliserNomInterneCommun(NomInterne);

		/**
		 * <summary>
		 *   [FR] Valide un algorithme de compression GsP officiel.
		 *   [EN] Validates an official GsP compression algorithm.
		 * </summary>
		 **/
		public static void ValiderAlgorithmeCompression(Algorithmes Algorithme) {
			CompressionOfficielleGsP.ValiderAlgorithme(Algorithme);
		}

		/**
		 * <summary>
		 *   [FR] Valide un identifiant binaire de compression GsP officiel.
		 *   [EN] Validates an official GsP compression binary identifier.
		 * </summary>
		 **/
		public static void ValiderIdentifiantCompression(byte Identifiant) {
			CompressionOfficielleGsP.ValiderIdentifiant(Identifiant);
		}


		/**
		 * <summary>
		 *   [FR] Valide un type officiel de cryptage GsP pour une version donnée.
		 *   [EN] Validates an official GsP encryption type for a given version.
		 * </summary>
		 **/
		public static void ValiderTypeCryptage(VersionPack Version, CryptageType Type) {
			CryptageOfficielGsP.ValiderType(Version, Type);
		}

		/**
		 * <summary>
		 *   [FR] Valide un mode officiel de cryptage GsP.
		 *   [EN] Validates an official GsP encryption mode.
		 * </summary>
		 **/
		public static void ValiderModeCryptage(CryptageType Type, CryptageMode Mode) {
			CryptageOfficielGsP.ValiderMode(Type, Mode);
		}

		/**
		 * <summary>
		 *   [FR] Valide une configuration officielle de cryptage GsP.
		 *   [EN] Validates an official GsP encryption configuration.
		 * </summary>
		 **/
		public static void ValiderCryptage(VersionPack Version, CryptageType Type, CryptageMode Mode, byte[]? Cle = null, string? MotDePasse = null) {
			CryptageOfficielGsP.ValiderConfiguration(Version, Type, Mode, Cle, MotDePasse);
		}



		/**
		 * <summary>
		 *   [FR] Valide un mode officiel de signature globale GsP.
		 *   [EN] Validates an official GsP global signature mode.
		 * </summary>
		 **/
		public static void ValiderModeSignatureGlobale(SignatureGlobaleMode Mode) {
			SignatureGlobaleOfficielleGsP.ValiderMode(Mode);
		}

		/**
		 * <summary>
		 *   [FR] Valide un algorithme officiel de signature globale GsP.
		 *   [EN] Validates an official GsP global signature algorithm.
		 * </summary>
		 **/
		public static void ValiderAlgorithmeSignatureGlobale(Hachage Algorithme) {
			SignatureGlobaleOfficielleGsP.ValiderAlgorithme(Algorithme);
		}

		/**
		 * <summary>
		 *   [FR] Valide une configuration officielle de signature globale GsP.
		 *   [EN] Validates an official GsP global signature configuration.
		 * </summary>
		 **/
		public static void ValiderSignatureGlobale(SignatureGlobaleMode Mode, Hachage Algorithme, byte[]? Cle = null) {
			SignatureGlobaleOfficielleGsP.ValiderConfiguration(Mode, Algorithme, Cle);
		}

		private static string NormaliserNomInterneCommun(string NomInterne) {

			if(string.IsNullOrWhiteSpace(NomInterne))
				throw new GspArgumentException("Le nom interne ne peut pas être vide.", nameof(NomInterne));

			string NomNormalise = NomInterne.Trim().Replace('\\', '/');

			while(NomNormalise.StartsWith("/", StringComparison.Ordinal))
				NomNormalise = NomNormalise[1..];

			if(NomNormalise.Length == 0)
				throw new GspArgumentException(
					"Le nom interne ne peut pas être vide après normalisation. / Internal name cannot be empty after normalization.",
					nameof(NomInterne)
				);

			string[] Segments = NomNormalise.Split('/', StringSplitOptions.RemoveEmptyEntries);

			foreach(string Segment in Segments) {

				if(Segment is "." or "..")
					throw new GspArgumentException(
						"Le nom interne ne peut pas contenir les segments '.' ou '..'. / Internal name cannot contain '.' or '..' segments.",
						nameof(NomInterne)
					);

				if(Segment.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
					throw new GspArgumentException(
						$"Le segment de nom interne contient un caractère invalide : {Segment}.",
						nameof(NomInterne)
					);
			}

			return string.Join('/', Segments);
		}
	}
}
