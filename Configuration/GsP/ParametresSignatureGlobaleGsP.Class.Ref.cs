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
using GalacticShrine.Enumeration.Securite;
using GalacticShrine.Stockage.GsP;

namespace GalacticShrine.GsP.Configuration {

	/**
	 * <summary>
	 *   [FR] Paramètres officiels de signature globale pour le format GsP.
	 *   [EN] Official global signature settings for the GsP format.
	 * </summary>
	 **/
	public sealed class ParametresSignatureGlobaleGsP {

		private readonly Parametres _Parametres;

		internal ParametresSignatureGlobaleGsP(Parametres Parametres) {
			_Parametres = Parametres ?? throw new ArgumentNullException(nameof(Parametres));
		}

		/**
		 * <summary>
		 *   [FR] Indique si la signature globale est active.
		 *   [EN] Indicates whether the global signature is enabled.
		 * </summary>
		 **/
		public bool EstActive {
			get => _Parametres.ActiverSignatureGlobale;
			set {
				_Parametres.ActiverSignatureGlobale = value;
				if(value && _Parametres.ModeSignatureGlobale == SignatureGlobaleMode.Aucune)
					_Parametres.ModeSignatureGlobale = SignatureGlobaleMode.Hash;
				if(!value)
					_Parametres.ModeSignatureGlobale = SignatureGlobaleMode.Aucune;
			}
		}

		/**
		 * <summary>
		 *   [FR] Mode de signature globale.
		 *   [EN] Global signature mode.
		 * </summary>
		 **/
		public SignatureGlobaleMode Mode {
			get => _Parametres.ModeSignatureGlobale;
			set {
				_Parametres.ModeSignatureGlobale = value;
				_Parametres.ActiverSignatureGlobale = value != SignatureGlobaleMode.Aucune;
			}
		}

		/**
		 * <summary>
		 *   [FR] Algorithme utilisé par la signature globale.
		 *   [EN] Algorithm used by the global signature.
		 * </summary>
		 **/
		public Hachage Algorithme {
			get => _Parametres.AlgorithmeSignatureGlobale;
			set => _Parametres.AlgorithmeSignatureGlobale = value;
		}


		/**
		 * <summary>
		 *   [FR] Indique si la configuration actuelle de signature globale est supportée.
		 *   [EN] Indicates whether the current global signature configuration is supported.
		 * </summary>
		 **/
		public bool EstSupportee => SignatureGlobaleOfficielleGsP.EstModeSupporte(Mode) && (Mode == SignatureGlobaleMode.Aucune || SignatureGlobaleOfficielleGsP.EstAlgorithmeSupporte(Algorithme));

		/**
		 * <summary>
		 *   [FR] Nom officiel de la signature globale configurée.
		 *   [EN] Official name of the configured global signature.
		 * </summary>
		 **/
		public string Nom => SignatureGlobaleOfficielleGsP.ObtenirNom(Mode, Algorithme);

		/**
		 * <summary>
		 *   [FR] Longueur attendue de la signature binaire en octets.
		 *   [EN] Expected binary signature length in bytes.
		 * </summary>
		 **/
		public int Longueur => Mode == SignatureGlobaleMode.Aucune ? 0 : SignatureGlobaleOfficielleGsP.ObtenirLongueurSignature(Algorithme);

		/**
		 * <summary>
		 *   [FR] Modes officiellement supportés.
		 *   [EN] Officially supported modes.
		 * </summary>
		 **/
		public IReadOnlyList<SignatureGlobaleMode> ModesSupportes => SignatureGlobaleOfficielleGsP.ModesSupportes;

		/**
		 * <summary>
		 *   [FR] Algorithmes officiellement supportés.
		 *   [EN] Officially supported algorithms.
		 * </summary>
		 **/
		public IReadOnlyList<Hachage> AlgorithmesSupportes => SignatureGlobaleOfficielleGsP.AlgorithmesSupportes;

		/**
		 * <summary>
		 *   [FR] Clé utilisée par le mode HMAC.
		 *   [EN] Key used by the HMAC mode.
		 * </summary>
		 **/
		public byte[] Cle {
			get => (byte[])_Parametres.CleSignatureGlobale.Clone();
			set => _Parametres.CleSignatureGlobale = value is null ? [] : (byte[])value.Clone();
		}
	}
}
