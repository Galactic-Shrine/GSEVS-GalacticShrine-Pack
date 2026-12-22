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
   *   [FR] Exception d’argument pour les erreurs spécifiques au module GSP.  
   *   [EN] Argument exception type for GSP-specific errors.
   * </summary>
   * <remarks>
   *   [FR] Permet de signaler les erreurs liées à un paramètre invalide tout en conservant  
   *        le nom du paramètre concerné.  
   *   [EN] Used to signal errors related to an invalid argument while preserving  
   *        the name of the offending parameter.
   * </remarks>
   **/
	[Serializable]
	public sealed class GspArgumentException : GsArgumentException {

		/**
     * <summary>
     *   [FR] Nom du paramètre à l’origine de l’erreur.  
     *   [EN] Nom of the parameter that caused the error.
     * </summary>
     **/
		public new string? Parametre { get; }

		/**
     * <summary>
     *   [FR] Crée une nouvelle instance avec un message par défaut.  
     *   [EN] Creates a new instance with a default message.
     * </summary>
     **/
		public GspArgumentException() 
      : base() { }

		/**
     * <summary>
     *   [FR] Crée une nouvelle instance avec un message personnalisé.  
     *   [EN] Creates a new instance with a custom message.
     * </summary>
     **/
		public GspArgumentException(string Message)
			: base(Message) {
		}

		/**
     * <summary>
     *   [FR] Crée une nouvelle instance avec un message et le nom du paramètre en erreur.  
     *   [EN] Creates a new instance with a message and the name of the invalid parameter.
     * </summary>
     * <param name="Message">
     *   [FR] Message décrivant l’erreur.  
     *   [EN] Message that describes the error.
     * </param>
     * <param name="Parametre">
     *   [FR] Nom du paramètre à l’origine de l’erreur.  
     *   [EN] Nom of the parameter that caused the error.
     * </param>
     **/
		public GspArgumentException(string Message, string Parametre)
			: base(Message) {
			this.Parametre = Parametre;
		}

		/**
     * <summary>
     *   [FR] Crée une nouvelle instance avec un message et une exception interne.  
     *   [EN] Creates a new instance with a message and an inner exception.
     * </summary>
     **/
		public GspArgumentException(string Message, Exception? ExceptionInterne)
			: base(Message, ExceptionInterne) {
		}

		/**
     * <summary>
     *   [FR] Crée une nouvelle instance avec un message, le nom du paramètre et une exception interne.  
     *   [EN] Creates a new instance with a message, parameter name and an inner exception.
     * </summary>
     * <param name="Message">
     *   [FR] Message décrivant l’erreur.  
     *   [EN] Message that describes the error.
     * </param>
     * <param name="Parametre">
     *   [FR] Nom du paramètre à l’origine de l’erreur.  
     *   [EN] Nom of the parameter that caused the error.
     * </param>
     * <param name="ExceptionInterne">
     *   [FR] Exception à l’origine de l’erreur actuelle.  
     *   [EN] The exception that is the cause of the current exception.
     * </param>
     **/
		public GspArgumentException(string Message, string Parametre, Exception? ExceptionInterne)
			: base(Message, ExceptionInterne) {

			this.Parametre = Parametre;
		}

		/**
     * <summary>
     *   [FR] Constructeur de sérialisation pour la désérialisation de l’exception.  
     *   [EN] Serialization constructor for exception deserialization.
     * </summary>
     **/
		[Obsolete()]
		GspArgumentException(SerializationInfo Info, StreamingContext Context)
			: base(Info, Context) {

			Parametre = Info.GetString(nameof(Parametre));
		}

		/**
     * <summary>
     *   [FR] Sérialise les données personnalisées de l’exception, y compris le paramètre.  
     *   [EN] Serializes custom exception data, including the parameter name.
     * </summary>
     **/
		[Obsolete()]
		public override void GetObjectData(SerializationInfo Info, StreamingContext Context) {

			Info.AddValue(nameof(Parametre), Parametre);
			base.GetObjectData(Info, Context);
		}

		/**
     * <summary>
     *   [FR] Retourne le message d’erreur complété avec le nom du paramètre, s’il est disponible.  
     *   [EN] Returns the error message completed with the parameter name, if available.
     * </summary>
     **/
		public override string Message {

			get {

				if(string.IsNullOrEmpty(Parametre))
					return base.Message;

				// Exemple : "La valeur fournie est invalide. (Paramètre : nomDuParam)"
				return base.Message + " (Paramètre : " + Parametre + ")";
			}
		}
	}
}
