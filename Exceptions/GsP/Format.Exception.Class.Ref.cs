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
using GalacticShrine.Pack.Properties;

namespace GalacticShrine.Exceptions.GsP {

	using System;

	/**
   * <summary>
   *   [FR] Erreur de format GSP (signature, header ou structure invalide).  
   *   [EN] GSP format error (invalid signature, header or structure).
   * </summary>
   **/
	[Serializable]
	public sealed class GspFormatException : GsFormatException {

		/**
     * <summary>
     *   [FR] Initialise une nouvelle instance avec un message par défaut.  
     *   [EN] Initializes a new instance with a default message.
     * </summary>
     **/
		public GspFormatException()
			: base(Resources.FormatPackageInvalide) { }

		/**
     * <summary>
     *   [FR] Initialise une nouvelle instance avec un message personnalisé.  
     *   [EN] Initializes a new instance with a custom message.
     * </summary>
     * <param name="Message">
     *   [FR] Message décrivant l’erreur de format.  
     *   [EN] Message describing the format error.
     * </param>
     **/
		public GspFormatException(string Message)
			: base(Message) { }

		/**
     * <summary>
     *   [FR] Initialise une nouvelle instance avec un message et une exception interne.  
     *   [EN] Initializes a new instance with a message and an inner exception.
     * </summary>
     * <param name="Message">
     *   [FR] Message décrivant l’erreur de format.  
     *   [EN] Message describing the format error.
     * </param>
     * <param name="ExceptionInterne">
     *   [FR] Exception interne ayant provoqué cette erreur.  
     *   [EN] The inner exception that caused this error.
     * </param>
     **/
		public GspFormatException(string Message, Exception? ExceptionInterne)
			: base(Message, ExceptionInterne) { }

		/**
     * <summary>
     *   [FR] Constructeur de sérialisation pour permettre la désérialisation de l’exception.  
     *   [EN] Serialization constructor to allow exception deserialization.
     * </summary>
     * <param name="Info">
     *   [FR] Données de sérialisation.  
     *   [EN] The serialization data.
     * </param>
     * <param name="Context">
     *   [FR] Contexte de la sérialisation.  
     *   [EN] The streaming context.
     * </param>
     **/
		[Obsolete()]
		GspFormatException(SerializationInfo Info, StreamingContext Context)
			: base(Info, Context) { }
	}
}
