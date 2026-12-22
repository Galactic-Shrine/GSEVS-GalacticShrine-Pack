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

using GalacticShrine.Exceptions.GsP;

namespace GalacticShrine.Stockage.GsP {

	/**
	 * <summary>
	 *   [FR] Représente une anomalie détectée pendant la vérification d'un paquet GsP.
	 *   [EN] Represents an anomaly detected during GsP package verification.
	 * </summary>
	 **/
	public sealed class AnomalieGsP {

		/**
		 * <summary>
		 *   [FR] Type officiel de l'anomalie.
		 *   [EN] Official anomaly type.
		 * </summary>
		 **/
		public TypeAnomalieGsP Type { get; }

		/**
		 * <summary>
		 *   [FR] Code stable de l'anomalie.
		 *   [EN] Stable anomaly code.
		 * </summary>
		 **/
		public string Code { get; }

		/**
		 * <summary>
		 *   [FR] Message descriptif de l'anomalie.
		 *   [EN] Descriptive anomaly message.
		 * </summary>
		 **/
		public string Message { get; }

		/**
		 * <summary>
		 *   [FR] Nom interne concerné, si applicable.
		 *   [EN] Related internal name, if applicable.
		 * </summary>
		 **/
		public string? NomInterne { get; }

		/**
		 * <summary>
		 *   [FR] Exception source capturée pendant la vérification, si applicable.
		 *   [EN] Source exception captured during verification, if applicable.
		 * </summary>
		 **/
		public Exception? Exception { get; }

		/**
		 * <summary>
		 *   [FR] Indique si l'anomalie rend le paquet invalide.
		 *   [EN] Indicates whether the anomaly makes the package invalid.
		 * </summary>
		 **/
		public bool EstCritique { get; }

		/**
		 * <summary>
		 *   [FR] Initialise une nouvelle anomalie GsP.
		 *   [EN] Initializes a new GsP anomaly.
		 * </summary>
		 **/
		public AnomalieGsP(TypeAnomalieGsP Type, string Code, string Message, string? NomInterne = null, Exception? Exception = null, bool EstCritique = true) {

			this.Type = Type;
			this.Code = string.IsNullOrWhiteSpace(Code) ? "GSP-ANOMALIE" : Code;
			this.Message = string.IsNullOrWhiteSpace(Message) ? "Anomalie GsP." : Message;
			this.NomInterne = NomInterne;
			this.Exception = Exception;
			this.EstCritique = EstCritique;
		}
	}
}
