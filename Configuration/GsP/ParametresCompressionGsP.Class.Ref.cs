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
using GalacticShrine.Stockage.GsP;

namespace GalacticShrine.GsP.Configuration {

	/**
	 * <summary>
	 *   [FR] Paramètres officiels de compression pour le format GsP.
	 *   [EN] Official compression settings for the GsP format.
	 * </summary>
	 **/
	public sealed class ParametresCompressionGsP {

		private readonly Parametres _Parametres;

		internal ParametresCompressionGsP(Parametres Parametres) {
			_Parametres = Parametres ?? throw new ArgumentNullException(nameof(Parametres));
		}

		/**
		 * <summary>
		 *   [FR] Indique si la compression est active.
		 *   [EN] Indicates whether compression is enabled.
		 * </summary>
		 **/
		public bool EstActive {
			get => _Parametres.ModeDeCompression != Algorithmes.Aucun;
			set {
				if(value) {
					if(_Parametres.ModeDeCompression == Algorithmes.Aucun)
						_Parametres.ModeDeCompression = CompressionOfficielleGsP.AlgorithmeParDefaut;
				}
				else {
					_Parametres.ModeDeCompression = Algorithmes.Aucun;
				}
			}
		}

		/**
		 * <summary>
		 *   [FR] Algorithme de compression utilisé.
		 *   [EN] Compression algorithm used.
		 * </summary>
		 **/
		public Algorithmes Algorithme {
			get => _Parametres.ModeDeCompression;
			set {
				CompressionOfficielleGsP.ValiderAlgorithme(value);
				_Parametres.ModeDeCompression = value;
			}
		}

		/**
		 * <summary>
		 *   [FR] Identifiant binaire stable de l'algorithme de compression sélectionné.
		 *   [EN] Stable binary identifier of the selected compression algorithm.
		 * </summary>
		 **/
		public byte Identifiant => CompressionOfficielleGsP.ObtenirIdentifiant(Algorithme);

		/**
		 * <summary>
		 *   [FR] Nom officiel de l'algorithme de compression sélectionné.
		 *   [EN] Official name of the selected compression algorithm.
		 * </summary>
		 **/
		public string Nom => CompressionOfficielleGsP.ObtenirNom(Algorithme);

		/**
		 * <summary>
		 *   [FR] Indique si l'algorithme actuel est officiellement supporté.
		 *   [EN] Indicates whether the current algorithm is officially supported.
		 * </summary>
		 **/
		public bool EstSupportee => CompressionOfficielleGsP.EstSupporte(Algorithme);

		/**
		 * <summary>
		 *   [FR] Liste des algorithmes de compression officiellement supportés.
		 *   [EN] List of officially supported compression algorithms.
		 * </summary>
		 **/
		public IReadOnlyList<InformationCompressionGsP> AlgorithmesSupportes => CompressionOfficielleGsP.AlgorithmesSupportes;

		/**
		 * <summary>
		 *   [FR] Configure la compression avec un algorithme officiel.
		 *   [EN] Configures compression with an official algorithm.
		 * </summary>
		 **/
		public void Utiliser(Algorithmes Algorithme) {
			this.Algorithme = Algorithme;
		}

		/**
		 * <summary>
		 *   [FR] Mode d'exécution de la compression.
		 *   [EN] Compression execution mode.
		 * </summary>
		 **/
		public ModeExecution ModeExecution {
			get => _Parametres.ModeExecution;
			set => _Parametres.ModeExecution = value;
		}
	}
}
