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

namespace GalacticShrine.GsP.Configuration {

	/**
	 * <summary>
	 *   [FR] Paramètres officiels de streaming pour les opérations GsP.
	 *   [EN] Official streaming settings for GsP operations.
	 * </summary>
	 **/
	public sealed class ParametresStreamingGsP {

		/**
		 * <summary>
		 *   [FR] Taille de tampon par défaut utilisée pour les copies de flux.
		 *   [EN] Default buffer size used for stream copies.
		 * </summary>
		 **/
		public const int TailleTamponParDefaut = 81920;

		private int _TailleTampon = TailleTamponParDefaut;

		/**
		 * <summary>
		 *   [FR] Indique si la couche de streaming officielle est active.
		 *   [EN] Indicates whether the official streaming layer is enabled.
		 * </summary>
		 **/
		public bool EstActif { get; set; } = true;

		/**
		 * <summary>
		 *   [FR] Taille du tampon utilisé pour copier les flux.
		 *   [EN] Size of the buffer used to copy streams.
		 * </summary>
		 **/
		public int TailleTampon {
			get => _TailleTampon;
			set {

				if(value <= 0)
					throw new ArgumentOutOfRangeException(nameof(value), value, "La taille du tampon de streaming doit être strictement positive. / The streaming buffer size must be strictly positive.");

				_TailleTampon = value;
			}
		}

		/**
		 * <summary>
		 *   [FR] Indique si le streaming officiel est actif avec un tampon valide.
		 *   [EN] Indicates whether official streaming is enabled with a valid buffer.
		 * </summary>
		 **/
		public bool EstConfigure => EstActif && TailleTampon > 0;
	}
}
