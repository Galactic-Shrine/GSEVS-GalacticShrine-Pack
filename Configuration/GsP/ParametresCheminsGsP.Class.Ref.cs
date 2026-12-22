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
	 *   [FR] Paramètres officiels de chemins pour le format GsP.
	 *   [EN] Official path settings for the GsP format.
	 * </summary>
	 **/
	public sealed class ParametresCheminsGsP {

		private readonly Parametres _Parametres;

		internal ParametresCheminsGsP(Parametres Parametres) {
			_Parametres = Parametres ?? throw new ArgumentNullException(nameof(Parametres));
		}

		/**
		 * <summary>
		 *   [FR] Dossier de sortie par défaut.
		 *   [EN] Default output folder.
		 * </summary>
		 **/
		public DossierReference? Sortie {
			get => _Parametres.CheminDeSortie;
			set => _Parametres.CheminDeSortie = value;
		}

		/**
		 * <summary>
		 *   [FR] Dossier temporaire optionnel.
		 *   [EN] Optional temporary folder.
		 * </summary>
		 **/
		public DossierReference? Temporaire {
			get => _Parametres.RepertoireTemporaire;
			set => _Parametres.RepertoireTemporaire = value;
		}
	}
}
