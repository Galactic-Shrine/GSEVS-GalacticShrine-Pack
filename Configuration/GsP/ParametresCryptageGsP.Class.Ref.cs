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
using GalacticShrine.Enumeration.Securite;
using GalacticShrine.Stockage.GsP;

namespace GalacticShrine.GsP.Configuration {

	/**
	 * <summary>
	 *   [FR] Paramètres officiels de cryptage pour le format GsP.
	 *   [EN] Official encryption settings for the GsP format.
	 * </summary>
	 **/
	public sealed class ParametresCryptageGsP {

		private readonly Parametres _Parametres;

		internal ParametresCryptageGsP(Parametres Parametres) {
			_Parametres = Parametres ?? throw new ArgumentNullException(nameof(Parametres));
		}

		/**
		 * <summary>
		 *   [FR] Indique si le cryptage est actif.
		 *   [EN] Indicates whether encryption is enabled.
		 * </summary>
		 **/
		public bool EstActif {
			get => _Parametres.TypeDeCryptage != CryptageType.Aucun;
			set {
				if(value) {
					if(_Parametres.TypeDeCryptage == CryptageType.Aucun) {
						_Parametres.TypeDeCryptage = CryptageType.CleApi;
						_Parametres.ModeDeCryptage = CryptageOfficielGsP.ModeParDefaut;
					}
				}
				else {
					_Parametres.TypeDeCryptage = CryptageType.Aucun;
				}
			}
		}

		/**
		 * <summary>
		 *   [FR] Type de cryptage utilisé.
		 *   [EN] Encryption type used.
		 * </summary>
		 **/
		public CryptageType Type {
			get => _Parametres.TypeDeCryptage;
			set {
				CryptageOfficielGsP.ValiderType(_Parametres.Version, value);
				_Parametres.TypeDeCryptage = value;
				if(value != CryptageType.Aucun && _Parametres.ModeDeCryptage == CryptageMode.Aucun)
					_Parametres.ModeDeCryptage = CryptageOfficielGsP.ModeParDefaut;
			}
		}

		/**
		 * <summary>
		 *   [FR] Mode de cryptage utilisé.
		 *   [EN] Encryption mode used.
		 * </summary>
		 **/
		public CryptageMode Mode {
			get => _Parametres.ModeDeCryptage;
			set {
				CryptageOfficielGsP.ValiderMode(_Parametres.TypeDeCryptage, value);
				_Parametres.ModeDeCryptage = value;
			}
		}

		/**
		 * <summary>
		 *   [FR] Nom officiel de la configuration de cryptage sélectionnée.
		 *   [EN] Official name of the selected encryption configuration.
		 * </summary>
		 **/
		public string Nom => CryptageOfficielGsP.ObtenirNom(_Parametres.Version, Type, Mode);

		/**
		 * <summary>
		 *   [FR] Indique si la configuration actuelle est officiellement supportée.
		 *   [EN] Indicates whether the current configuration is officially supported.
		 * </summary>
		 **/
		public bool EstSupporte => CryptageOfficielGsP.EstConfigurationSupportee(_Parametres.Version, Type, Mode);

		/**
		 * <summary>
		 *   [FR] Liste des configurations de cryptage officiellement supportées.
		 *   [EN] List of officially supported encryption configurations.
		 * </summary>
		 **/
		public IReadOnlyList<InformationCryptageGsP> ConfigurationsSupportees => CryptageOfficielGsP.ConfigurationsSupportees;

		/**
		 * <summary>
		 *   [FR] Liste des modes AES officiellement supportés.
		 *   [EN] List of officially supported AES modes.
		 * </summary>
		 **/
		public IReadOnlyList<CryptageMode> ModesAesSupportes => CryptageOfficielGsP.ModesAesSupportes;

		/**
		 * <summary>
		 *   [FR] Mot de passe utilisé par les modes compatibles.
		 *   [EN] Password used by compatible modes.
		 * </summary>
		 **/
		public string MotDePasse {
			get => _Parametres.MotDePasse;
			set => _Parametres.MotDePasse = value ?? string.Empty;
		}

		/**
		 * <summary>
		 *   [FR] Définit la clé API utilisée par les modes compatibles.
		 *   [EN] Defines the API key used by compatible modes.
		 * </summary>
		 **/
		public void DefinirCle(string NouvelleCle) => _Parametres.DefinirCle(NouvelleCle);

		/**
		 * <summary>
		 *   [FR] Réinitialise la clé API.
		 *   [EN] Resets the API key.
		 * </summary>
		 **/
		public void ReinitialiserCle() => _Parametres.ReinitialiserCle();

		/**
		 * <summary>
		 *   [FR] Configure un cryptage par clé API.
		 *   [EN] Configures API-key encryption.
		 * </summary>
		 **/
		public void UtiliserCleApi(string Cle, CryptageMode Mode = CryptageMode.AesGcm) {

			_Parametres.TypeDeCryptage = CryptageType.CleApi;
			this.Mode = Mode;
			DefinirCle(Cle);
		}

		/**
		 * <summary>
		 *   [FR] Configure un cryptage par mot de passe. Nécessite GsP V2.
		 *   [EN] Configures password encryption. Requires GsP V2.
		 * </summary>
		 **/
		public void UtiliserMotDePasse(string MotDePasse, CryptageMode Mode = CryptageMode.AesGcm) {

			_Parametres.Version = global::GalacticShrine.Enumeration.GsP.VersionPack.V2;
			_Parametres.TypeDeCryptage = CryptageType.MotDePasse;
			this.Mode = Mode;
			this.MotDePasse = MotDePasse;
		}

		/**
		 * <summary>
		 *   [FR] Configure un cryptage combiné clé API + mot de passe. Nécessite GsP V2.
		 *   [EN] Configures combined API-key + password encryption. Requires GsP V2.
		 * </summary>
		 **/
		public void UtiliserCombine(string Cle, string MotDePasse, CryptageMode Mode = CryptageMode.AesGcm) {

			_Parametres.Version = global::GalacticShrine.Enumeration.GsP.VersionPack.V2;
			_Parametres.TypeDeCryptage = CryptageType.Combine;
			this.Mode = Mode;
			DefinirCle(Cle);
			this.MotDePasse = MotDePasse;
		}
	}
}
