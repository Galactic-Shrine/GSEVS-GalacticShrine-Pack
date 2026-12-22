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
using GalacticShrine.GsP;
using GalacticShrine.Interface.GsP;

namespace GalacticShrine.GsP.Configuration {

	/**
	 * <summary>
	 *   [FR] Paramètres officiels de journalisation pour le format GsP.
	 *   [EN] Official logging settings for the GsP format.
	 * </summary>
	 **/
	public sealed class ParametresJournalisationGsP {

		internal ParametresJournalisationGsP() {
		}

		/**
		 * <summary>
		 *   [FR] Indique si la journalisation GsP est active.
		 *   [EN] Indicates whether GsP logging is enabled.
		 * </summary>
		 **/
		public bool EstActive { get; set; }

		/**
		 * <summary>
		 *   [FR] Fournisseur de journalisation Galactic-Shrine standard à adapter pour GsP.
		 *   [EN] Standard Galactic-Shrine journalization provider to adapt for GsP.
		 * </summary>
		 **/
		public Journalisation? Fournisseur { get; set; }

		/**
		 * <summary>
		 *   [FR] Journal avancé déjà compatible avec l'ancien moteur GsP.
		 *   [EN] Advanced journal already compatible with the legacy GsP engine.
		 * </summary>
		 **/
		public JournalInterface? Journal { get; set; }

		/**
		 * <summary>
		 *   [FR] Indique si un journal utilisable est configuré.
		 *   [EN] Indicates whether a usable journal is configured.
		 * </summary>
		 **/
		public bool EstConfigure => Journal is not null || Fournisseur is not null;
	}
}
