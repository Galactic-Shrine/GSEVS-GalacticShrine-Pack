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
	 *   [FR] Exception de base pour toutes les erreurs spécifiques au module GalacticShrine.Cryptage.GSP.  
	 *   [EN] Base exception type for all GalacticShrine.Cryptage.GSP-specific errors.
	 * </summary>
	 **/
	[Serializable]
	public class GspCryptageException : GsCryptageException {

		/**
		 * <summary>
		 *   [FR] Initialise une nouvelle instance.  
		 *   [EN] Initializes a new instance.
		 * </summary>
		 **/
		public GspCryptageException() 
			: base() { }

		/**
		 * <summary>
		 *   [FR] Initialise une nouvelle instance avec un message personnalisé.  
		 *   [EN] Initializes a new instance with a custom message.
		 * </summary>
		 * <param name="Message">
		 *   [FR] Message décrivant l’erreur.  
		 *   [EN] Message describing the error.
		 * </param>
		 **/
		public GspCryptageException(string Message)
			: base(Message) { }

		/**
		 * <summary>
		 *   [FR] Initialise une nouvelle instance avec un message personnalisé et une exception interne.  
		 *   [EN] Initializes a new instance with a custom message and an inner exception.
		 * </summary>
		 * <param name="Message">
		 *   [FR] Message décrivant l’erreur.  
		 *   [EN] Message describing the error.
		 * </param>
		 * <param name="ExceptionInterne">
		 *   [FR] Exception interne ayant causé cette exception.  
		 *   [EN] Inner exception that caused this exception.
		 * </param>
		 **/
		public GspCryptageException(string Message, Exception? ExceptionInterne)
			: base(Message, ExceptionInterne) { }

		[Obsolete()]
		protected GspCryptageException(SerializationInfo Info, StreamingContext Context)
			: base(Info, Context) { }
	}
}
