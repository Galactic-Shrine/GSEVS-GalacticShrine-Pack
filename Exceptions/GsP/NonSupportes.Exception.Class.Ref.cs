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
	 *	[FR] Erreur GsP lorsqu’une fonctionnalité ou un mode n’est pas supporté.
	 *	[EN] GsP error when a feature or mode is not supported.
	 * </summary>
	 **/
	[Serializable]
	public sealed class GspNonSupportesException: GsNonSupportesException {

		/**
		 * <summary>
		 *	[FR] Initialise une nouvelle instance avec un message par défaut.
		 *	[EN] Initializes a new instance with a default message.
		 * </summary>
		 **/
		public GspNonSupportesException()
			: base() { }

		/**
		 * <summary>
		 *	[FR] Initialise une nouvelle instance avec un message personnalisé.
		 *	[EN] Initializes a new instance with a custom message.
		 * </summary>
		 **/
		public GspNonSupportesException(string Message)
			: base(Message) { }

		public GspNonSupportesException(string Message, Exception? ExceptionInterne)
			: base(Message, ExceptionInterne) { }

		[Obsolete()]
		GspNonSupportesException(SerializationInfo Info, StreamingContext Context)
			: base(Info, Context) { }
	}
}
