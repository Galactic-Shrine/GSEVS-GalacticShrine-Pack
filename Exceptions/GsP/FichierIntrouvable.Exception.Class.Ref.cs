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
	 *   [FR] Exception GsP pour les fichiers introuvables.  
	 *   [EN] GsP exception for files not found.
	 * </summary>
	 **/
	[Serializable]
	public sealed class GspFichierIntrouvableException: GsFichierIntrouvableException {

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance avec un message par défaut.  
		 *   [EN] Creates a new instance with a default message.
		 * </summary>
		 **/
		public GspFichierIntrouvableException()
			: base("Le fichier est introuvable dans l’archive.") { }

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance avec un message personnalisé.  
		 *   [EN] Creates a new instance with a custom message.
		 * </summary>
		 **/
		public GspFichierIntrouvableException(string Message)
			: base(Message) { }

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance avec un message personnalisé et le nom du fichier.  
		 *   [EN] Creates a new instance with a custom message and the file name.
		 * </summary>
		 **/
		public GspFichierIntrouvableException(string Message, string? NomDeFichier)
				: base(Message, NomDeFichier) {
		}

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance avec un message personnalisé et une exception interne.  
		 *   [EN] Creates a new instance with a custom message and an inner exception.
		 * </summary>
		 **/
		public GspFichierIntrouvableException(string Message, Exception? ExceptionInterne)
			: base(Message, ExceptionInterne) { }

		/**
		 * <summary>
		 *   [FR] Initialise une nouvelle instance pour la sérialisation.  
		 *   [EN] Initializes a new instance for serialization.
		 * </summary>
		 **/
		[Obsolete()]
		GspFichierIntrouvableException(SerializationInfo info, StreamingContext context)
				: base(info, context) {
		}
	}
}
