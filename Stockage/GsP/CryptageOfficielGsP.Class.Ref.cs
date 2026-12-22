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
using GalacticShrine.Enumeration.GsP;
using GalacticShrine.Enumeration.Securite;
using GalacticShrine.Exceptions.GsP;

namespace GalacticShrine.Stockage.GsP {

	/**
	 * <summary>
	 *   [FR] Centralise les types et modes de cryptage officiellement supportés par GsP.
	 *   [EN] Centralizes encryption types and modes officially supported by GsP.
	 * </summary>
	 **/
	public static class CryptageOfficielGsP {

		private static readonly CryptageMode[] _ModesAesSupportes = new[] {
			CryptageMode.AesGcm,
			CryptageMode.AesCbc,
			CryptageMode.AesCfb,
			CryptageMode.AesCcm
		};

		private static readonly InformationCryptageGsP[] _ConfigurationsSupportees = new[] {
			new InformationCryptageGsP(CryptageType.Aucun, CryptageMode.Aucun, VersionPack.V1, "Aucun", false, false),

			new InformationCryptageGsP(CryptageType.CleApi, CryptageMode.AesGcm, VersionPack.V1, "CleApi AES-GCM", true, false),
			new InformationCryptageGsP(CryptageType.CleApi, CryptageMode.AesCbc, VersionPack.V1, "CleApi AES-CBC", true, false),
			new InformationCryptageGsP(CryptageType.CleApi, CryptageMode.AesCfb, VersionPack.V1, "CleApi AES-CFB", true, false),
			new InformationCryptageGsP(CryptageType.CleApi, CryptageMode.AesCcm, VersionPack.V1, "CleApi AES-CCM", true, false),

			new InformationCryptageGsP(CryptageType.MotDePasse, CryptageMode.AesGcm, VersionPack.V2, "MotDePasse AES-GCM", false, true),
			new InformationCryptageGsP(CryptageType.MotDePasse, CryptageMode.AesCbc, VersionPack.V2, "MotDePasse AES-CBC", false, true),
			new InformationCryptageGsP(CryptageType.MotDePasse, CryptageMode.AesCfb, VersionPack.V2, "MotDePasse AES-CFB", false, true),
			new InformationCryptageGsP(CryptageType.MotDePasse, CryptageMode.AesCcm, VersionPack.V2, "MotDePasse AES-CCM", false, true),

			new InformationCryptageGsP(CryptageType.Combine, CryptageMode.AesGcm, VersionPack.V2, "Combine AES-GCM", true, true),
			new InformationCryptageGsP(CryptageType.Combine, CryptageMode.AesCbc, VersionPack.V2, "Combine AES-CBC", true, true),
			new InformationCryptageGsP(CryptageType.Combine, CryptageMode.AesCfb, VersionPack.V2, "Combine AES-CFB", true, true),
			new InformationCryptageGsP(CryptageType.Combine, CryptageMode.AesCcm, VersionPack.V2, "Combine AES-CCM", true, true)
		};

		/**
		 * <summary>
		 *   [FR] Type de cryptage recommandé par défaut pour l'API publique GsP.
		 *   [EN] Recommended default encryption type for the public GsP API.
		 * </summary>
		 **/
		public static CryptageType TypeParDefaut => CryptageType.Aucun;

		/**
		 * <summary>
		 *   [FR] Mode de cryptage recommandé par défaut lorsque le cryptage est actif.
		 *   [EN] Recommended default encryption mode when encryption is active.
		 * </summary>
		 **/
		public static CryptageMode ModeParDefaut => CryptageMode.AesGcm;

		/**
		 * <summary>
		 *   [FR] Configurations de cryptage officiellement supportées.
		 *   [EN] Officially supported encryption configurations.
		 * </summary>
		 **/
		public static IReadOnlyList<InformationCryptageGsP> ConfigurationsSupportees => Array.AsReadOnly(_ConfigurationsSupportees);

		/**
		 * <summary>
		 *   [FR] Modes AES officiellement supportés par GsP.
		 *   [EN] AES modes officially supported by GsP.
		 * </summary>
		 **/
		public static IReadOnlyList<CryptageMode> ModesAesSupportes => Array.AsReadOnly(_ModesAesSupportes);

		/**
		 * <summary>
		 *   [FR] Indique si un type est supporté pour une version donnée.
		 *   [EN] Indicates whether a type is supported for a given version.
		 * </summary>
		 **/
		public static bool EstTypeSupporte(VersionPack Version, CryptageType Type) {

			if(Type == CryptageType.Aucun)
				return Version is VersionPack.V1 or VersionPack.V2;

			if(Type == CryptageType.CleApi)
				return Version is VersionPack.V1 or VersionPack.V2;

			if(Type is CryptageType.MotDePasse or CryptageType.Combine)
				return Version == VersionPack.V2;

			return false;
		}

		/**
		 * <summary>
		 *   [FR] Indique si un mode est supporté officiellement pour un type donné.
		 *   [EN] Indicates whether a mode is officially supported for a given type.
		 * </summary>
		 **/
		public static bool EstModeSupporte(CryptageType Type, CryptageMode Mode) {

			if(Type == CryptageType.Aucun)
				return true;

			foreach(CryptageMode ModeSupporte in _ModesAesSupportes) {

				if(ModeSupporte == Mode)
					return true;
			}

			return false;
		}

		/**
		 * <summary>
		 *   [FR] Indique si une configuration de cryptage est supportée officiellement.
		 *   [EN] Indicates whether an encryption configuration is officially supported.
		 * </summary>
		 **/
		public static bool EstConfigurationSupportee(VersionPack Version, CryptageType Type, CryptageMode Mode) {
			return EstTypeSupporte(Version, Type) && EstModeSupporte(Type, Mode);
		}

		/**
		 * <summary>
		 *   [FR] Valide un type de cryptage pour une version GsP.
		 *   [EN] Validates an encryption type for a GsP version.
		 * </summary>
		 **/
		public static void ValiderType(VersionPack Version, CryptageType Type) {

			if(!EstTypeSupporte(Version, Type))
				throw new GspNonSupportesException(
					$"Type de cryptage GsP non supporté pour {Version} : {Type} ({(int)Type}). / Unsupported GsP encryption type for {Version}: {Type} ({(int)Type})."
				);
		}

		/**
		 * <summary>
		 *   [FR] Valide un mode de cryptage GsP.
		 *   [EN] Validates a GsP encryption mode.
		 * </summary>
		 **/
		public static void ValiderMode(CryptageType Type, CryptageMode Mode) {

			if(!EstModeSupporte(Type, Mode))
				throw new GspNonSupportesException(
					$"Mode de cryptage GsP non supporté pour {Type} : {Mode} ({(int)Mode}). / Unsupported GsP encryption mode for {Type}: {Mode} ({(int)Mode})."
				);
		}

		/**
		 * <summary>
		 *   [FR] Valide une configuration officielle de cryptage GsP.
		 *   [EN] Validates an official GsP encryption configuration.
		 * </summary>
		 **/
		public static void ValiderConfiguration(VersionPack Version, CryptageType Type, CryptageMode Mode, byte[]? Cle = null, string? MotDePasse = null) {

			ValiderType(Version, Type);
			ValiderMode(Type, Mode);

			if(Type is CryptageType.CleApi or CryptageType.Combine) {

				if(Cle is null || Cle.Length != 32)
					throw new GspArgumentException(
						"La clé API GsP doit contenir exactement 32 octets pour ce mode de cryptage. / GsP API key must contain exactly 32 bytes for this encryption mode.",
						nameof(Cle)
					);
			}

			if(Type is CryptageType.MotDePasse or CryptageType.Combine) {

				if(string.IsNullOrEmpty(MotDePasse))
					throw new GspArgumentException(
						"Le mot de passe GsP ne peut pas être vide pour ce mode de cryptage. / GsP password cannot be empty for this encryption mode.",
						nameof(MotDePasse)
					);
			}
		}

		/**
		 * <summary>
		 *   [FR] Obtient les informations officielles d'une configuration.
		 *   [EN] Gets official information for a configuration.
		 * </summary>
		 **/
		public static InformationCryptageGsP ObtenirInformation(VersionPack Version, CryptageType Type, CryptageMode Mode) {

			ValiderType(Version, Type);
			ValiderMode(Type, Mode);

			if(Type == CryptageType.Aucun)
				return _ConfigurationsSupportees[0];

			foreach(InformationCryptageGsP Information in _ConfigurationsSupportees) {

				if(Information.Type == Type && Information.Mode == Mode && (int)Version >= (int)Information.VersionMinimale)
					return Information;
			}

			throw new GspNonSupportesException(
				$"Configuration de cryptage GsP non supportée : {Version} / {Type} / {Mode}. / Unsupported GsP encryption configuration: {Version} / {Type} / {Mode}."
			);
		}

		/**
		 * <summary>
		 *   [FR] Obtient le nom officiel d'une configuration.
		 *   [EN] Gets the official name of a configuration.
		 * </summary>
		 **/
		public static string ObtenirNom(VersionPack Version, CryptageType Type, CryptageMode Mode) => ObtenirInformation(Version, Type, Mode).Nom;
	}
}
