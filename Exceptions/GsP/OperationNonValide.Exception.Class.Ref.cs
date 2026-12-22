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

using System.Runtime.Serialization;

namespace GalacticShrine.Exceptions.GsP {

	using System;

	/**
	 * <summary>
	 *   [FR] Exception pour les opérations non valides.  
	 *   [EN] Exception for invalid operations.
	 * </summary>
	 **/
	[Serializable]
	public sealed class GspOperationNonValideException : GsOperationNonValideException {

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance avec un message par défaut.  
		 *   [EN] Creates a new instance with a default message.
		 * </summary>
		 **/
		public GspOperationNonValideException()
			: base() { }

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance avec un message personnalisé.  
		 *   [EN] Creates a new instance with a custom message.
		 * </summary>
		 **/
		public GspOperationNonValideException(string Message)
			: base(Message) { }

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance avec un message personnalisé et une exception interne.  
		 *   [EN] Creates a new instance with a custom message and an inner exception.
		 * </summary>
		 **/
		public GspOperationNonValideException(string Message, Exception? ExceptionInterne)
			: base(Message, ExceptionInterne) { }

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance lors de la désérialisation.  
		 *   [EN] Creates a new instance during deserialization.
		 * </summary>
		 **/
		[Obsolete()]
		GspOperationNonValideException(SerializationInfo info, StreamingContext context)
				: base(info, context) {
		}
	}
}
