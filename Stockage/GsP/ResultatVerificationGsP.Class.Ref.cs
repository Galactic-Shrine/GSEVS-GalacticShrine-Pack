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
using System.Collections.Generic;
using System.Linq;
using GalacticShrine.Enumeration.GsP;

namespace GalacticShrine.Stockage.GsP {

	/**
	 * <summary>
	 *   [FR] Résultat détaillé d'une vérification complète d'un paquet GsP.
	 *   [EN] Detailed result of a complete GsP package verification.
	 * </summary>
	 **/
	public sealed class ResultatVerificationGsP {

		private readonly List<AnomalieGsP> _Anomalies = [];

		/**
		 * <summary>
		 *   [FR] Chemin du paquet vérifié.
		 *   [EN] Verified package path.
		 * </summary>
		 **/
		public string CheminDuPaquet { get; }

		/**
		 * <summary>
		 *   [FR] Version détectée dans le paquet, si l'ouverture a réussi.
		 *   [EN] Version detected in the package, if opening succeeded.
		 * </summary>
		 **/
		public VersionPack VersionDetectee { get; internal set; } = VersionPack.Inconnue;

		/**
		 * <summary>
		 *   [FR] Nombre d'entrées trouvées dans l'index.
		 *   [EN] Number of entries found in the index.
		 * </summary>
		 **/
		public int NombreEntrees { get; internal set; }

		/**
		 * <summary>
		 *   [FR] Liste en lecture seule des anomalies détectées.
		 *   [EN] Read-only list of detected anomalies.
		 * </summary>
		 **/
		public IReadOnlyList<AnomalieGsP> Anomalies => _Anomalies;

		/**
		 * <summary>
		 *   [FR] Indique si le paquet est valide.
		 *   [EN] Indicates whether the package is valid.
		 * </summary>
		 **/
		public bool EstValide => !_Anomalies.Any(Anomalie => Anomalie.EstCritique);

		/**
		 * <summary>
		 *   [FR] Initialise un nouveau résultat de vérification.
		 *   [EN] Initializes a new verification result.
		 * </summary>
		 **/
		public ResultatVerificationGsP(string CheminDuPaquet) {
			this.CheminDuPaquet = CheminDuPaquet;
		}

		/**
		 * <summary>
		 *   [FR] Ajoute une anomalie au résultat.
		 *   [EN] Adds an anomaly to the result.
		 * </summary>
		 **/
		public void AjouterAnomalie(AnomalieGsP Anomalie) => _Anomalies.Add(Anomalie);
	}
}
