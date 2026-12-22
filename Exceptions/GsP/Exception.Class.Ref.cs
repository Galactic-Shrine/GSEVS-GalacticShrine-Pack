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
   *   [FR] Exception de base pour toutes les erreurs spécifiques au module GSP.  
   *   [EN] Base exception type for all GSP-specific errors.
   * </summary>
   * <remarks>
   *   [FR] Permet de capturer toutes les erreurs GSP via un seul type (<c>GspException</c>) tout en conservant  
   *        des exceptions spécialisées (format, validation, chiffrement, etc.).  
   *   [EN] Allows catching all GSP errors via a single type (<c>GspException</c>) while keeping  
   *        specialized exceptions (format, validation, encryption, etc.).
   * </remarks>
   **/
	[Serializable]
	public class GspException : GsException {

		/**
     * <summary>
     *   [FR] Crée une nouvelle instance avec un message par défaut.  
     *   [EN] Creates a new instance with a default message.
     * </summary>
     **/
		public GspException() 
      : base() { }

		/**
     * <summary>
     *   [FR] Crée une nouvelle instance avec un message personnalisé.  
     *   [EN] Creates a new instance with a custom message.
     * </summary>
     **/
		public GspException(string Message)
			: base(Message) { }

		/**
     * <summary>
     *   [FR] Crée une nouvelle instance avec un message et une exception interne.  
     *   [EN] Creates a new instance with a message and an inner exception.
     * </summary>
     **/
		public GspException(string Message, Exception? ExceptionInterne)
			: base(Message, ExceptionInterne) { }

		/**
     * <summary>
     *   [FR] Constructeur de sérialisation pour la désérialisation de l’exception.  
     *   [EN] Serialization constructor for exception deserialization.
     * </summary>
     **/
		[Obsolete()]
		protected GspException(SerializationInfo Info, StreamingContext Context)
			: base(Info, Context) { }
	}
}
