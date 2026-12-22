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

using GalacticShrine.Enumeration;

namespace GalacticShrine.Interface.GsP {

	/**
	 * <summary>
	 *   [FR] Contrat minimal de journalisation injectée (hook) utilisable par GSP.  
	 *   [EN] Minimal logging contract (hook) that GSP can call into.
	 * </summary>
	 **/
	public interface JournalInterface {

		/**
		 * <summary>
		 *   [FR] Enregistre un message de journalisation.  
		 *   [EN] Logs a journal message.
		 * </summary>
		 * <param name="Niveau">
		 *   [FR] Niveau de journalisation.  
		 *   [EN] Logging level.
		 * </param>
		 * <param name="Message">
		 *   [FR] Message à enregistrer.  
		 *   [EN] Message to log.
		 * </param>
		 * <param name="TypePersonnalise">
		 *   [FR] Type personnalisé du message (optionnel).  
		 *   [EN] Custom type of the message (optional).
		 * </param>
		 * <param name="SousNiveau">
		 *   [FR] Sous-niveau de journalisation (optionnel).  
		 *   [EN] Sub-level of logging (optional).
		 * </param>
		 **/
		void Message(Journalisations Niveau, string Message, string TypePersonnalise = null, string SousNiveau = null);

		/**
		 * <summary>
		 *   [FR] Enregistre un message de journalisation de type Autre.  
		 *   [EN] Logs a journal message of type Other.
		 * </summary>
		 * <param name="Message">
		 *   [FR] Message à enregistrer.  
		 *   [EN] Message to log.
		 * </param>
		 **/
		void Autre(string Message);

		/**
		 * <summary>
		 *   [FR] Enregistre un message de journalisation de type Avertissement.  
		 *   [EN] Logs a journal message of type Warning.
		 * </summary>
		 * <param name="Message">
		 *   [FR] Message à enregistrer.  
		 *   [EN] Message to log.
		 * </param>
		 **/
		void Avertissement(string Message);

		/**
		 * <summary>
		 *   [FR] Enregistre un message de journalisation de type Information.  
		 *   [EN] Logs a journal message of type Information.
		 * </summary>
		 * <param name="Message">
		 *   [FR] Message à enregistrer.  
		 *   [EN] Message to log.
		 * </param>
		 **/
		void Info(string Message);

		/**
		 * <summary>
		 *   [FR] Enregistre un message de journalisation de type Erreur.  
		 *   [EN] Logs a journal message of type Error.
		 * </summary>
		 * <param name="Message">
		 *   [FR] Message à enregistrer.  
		 *   [EN] Message to log.
		 * </param>
		 **/
		void Erreur(string Message);

		/**
		 * <summary>
		 *   [FR] Enregistre un message de journalisation de type Succès.  
		 *   [EN] Logs a journal message of type Success.
		 * </summary>
		 * <param name="Message">
		 *   [FR] Message à enregistrer.  
		 *   [EN] Message to log.
		 * </param>
		 **/
		void Succes(string Message);

		/**
		 * <summary>
		 *   [FR] Enregistre un message de journalisation de type Personnalisé.  
		 *   [EN] Logs a journal message of type Custom.
		 * </summary>
		 * <param name="TypePersonnalise">
		 *   [FR] Type personnalisé du message.  
		 *   [EN] Custom type of the message.
		 * </param>
		 * <param name="Message">
		 *   [FR] Message à enregistrer.  
		 *   [EN] Message to log.
		 * </param>
		 **/
		void Personnalise(string TypePersonnalise, string Message);

		/**
		 * <summary>
		 *   [FR] Enregistre un message de journalisation avec un sous-niveau.  
		 *   [EN] Logs a journal message with a sub-level.
		 * </summary>
		 * <param name="SousNiveau">
		 *   [FR] Sous-niveau de journalisation.  
		 *   [EN] Sub-level of logging.
		 * </param>
		 * <param name="Message">
		 *   [FR] Message à enregistrer.  
		 *   [EN] Message to log.
		 * </param>
		 **/
		void Avertissement(string SousNiveau, string Message);

		/**
		 * <summary>
		 *   [FR] Enregistre un message de journalisation de type Information avec un sous-niveau.  
		 *   [EN] Logs a journal message of type Information with a sub-level.
		 * </summary>
		 * <param name="SousNiveau">
		 *   [FR] Sous-niveau de journalisation.  
		 *   [EN] Sub-level of logging.
		 * </param>
		 * <param name="Message">
		 *   [FR] Message à enregistrer.  
		 *   [EN] Message to log.
		 * </param>
		 **/
		void Info(string SousNiveau, string Message);

		/**
		 * <summary>
		 *   [FR] Enregistre un message de journalisation de type Erreur avec un sous-niveau.  
		 *   [EN] Logs a journal message of type Error with a sub-level.
		 * </summary>
		 * <param name="SousNiveau">
		 *   [FR] Sous-niveau de journalisation.  
		 *   [EN] Sub-level of logging.
		 * </param>
		 * <param name="Message">
		 *   [FR] Message à enregistrer.  
		 *   [EN] Message to log.
		 * </param>
		 **/
		void Erreur(string SousNiveau, string Message);

		/**
		 * <summary>
		 *   [FR] Enregistre un message de journalisation de type Succès avec un sous-niveau.  
		 *   [EN] Logs a journal message of type Success with a sub-level.
		 * </summary>
		 * <param name="SousNiveau">
		 *   [FR] Sous-niveau de journalisation.  
		 *   [EN] Sub-level of logging.
		 * </param>
		 * <param name="Message">
		 *   [FR] Message à enregistrer.  
		 *   [EN] Message to log.
		 * </param>
		 **/
		void Succes(string SousNiveau, string Message);

		/**
		 * <summary>
		 *   [FR] Enregistre un message de journalisation de type Personnalisé avec un sous-niveau.  
		 *   [EN] Logs a journal message of type Custom with a sub-level.
		 * </summary>
		 * <param name="TypePersonnalise">
		 *   [FR] Type personnalisé du message.  
		 *   [EN] Custom type of the message.
		 * </param>
		 * <param name="SousNiveau">
		 *   [FR] Sous-niveau de journalisation.  
		 *   [EN] Sub-level of logging.
		 * </param>
		 * <param name="Message">
		 *   [FR] Message à enregistrer.  
		 *   [EN] Message to log.
		 * </param>
		 **/
		void Personnalise(string TypePersonnalise, string SousNiveau, string Message);
	}
}
