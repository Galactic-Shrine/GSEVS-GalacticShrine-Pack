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

using System;
using GalacticShrine.GsP;
using GalacticShrine.Enumeration;
using GalacticShrine.Interface.GsP;

namespace GalacticShrine.Adapter.GsP {

	/**
   * <summary>
   *   [FR] Adaptateur pour utiliser <see cref="Enregistrement.Journalisation"/> via <see cref="JournalInterface"/>.  
   *   [EN] Adapter to use <see cref="Enregistrement.Journalisation"/> behind <see cref="JournalInterface"/>.
   * </summary>
   **/
	public sealed class JournalisationAdapter : JournalInterface {

		/** 
		 * <summary>
		 *   [FR] Instance de journalisation sous-jacente.  
		 *   [EN] Underlying logging instance.
		 * </summary>
		 **/
		private readonly Journalisation _Journal;

		/** 
		 * <summary>
		 *   [FR] Initialise une nouvelle instance de la classe <see cref="JournalisationAdapter"/>.  
		 *   [EN] Initializes a new instance of the <see cref="JournalisationAdapter"/> class.
		 * </summary>
		 * 
		 * <param name="Journalisation">
		 *   [FR] Instance de journalisation à utiliser.  
		 *   [EN] Logging instance to use.
		 * </param>
		 **/
		public JournalisationAdapter(Journalisation Journalisation)
			=> _Journal = Journalisation ?? throw new ArgumentNullException(nameof(Journalisation));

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
		 *   [FR] Type de message personnalisé (optionnel).  
		 *   [EN] Custom message type (optional).
		 * </param>
		 * <param name="SousNiveau">
		 *   [FR] Sous-niveau de journalisation (optionnel).  
		 *   [EN] Sub-level of logging (optional).
		 * </param>
		 **/
		public void Message(Journalisations Niveau, string Message, string TypePersonnalise = null, string SousNiveau = null)
			=> _Journal.Message(Niveau, Message, TypePersonnalise, SousNiveau);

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
		public void Autre(string Message) => _Journal.Autre(Message);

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
		public void Avertissement(string Message) => _Journal.Avertissement(Message);

		/** 
		 * <summary>
		 *   [FR] Enregistre un message de journalisation de type Info.  
		 *   [EN] Logs a journal message of type Info.
		 * </summary>
		 * <param name="Message">
		 *   [FR] Message à enregistrer.  
		 *   [EN] Message to log.
		 * </param>
		 **/
		public void Info(string Message) => _Journal.Info(Message);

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
		public void Erreur(string Message) => _Journal.Erreur(Message);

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
		public void Succes(string Message) => _Journal.Succes(Message);

		/** 
		 * <summary>
		 *   [FR] Enregistre un message de journalisation de type Personnalisé.  
		 *   [EN] Logs a journal message of type Custom.
		 * </summary>
		 * <param name="TypePersonnalise">
		 *   [FR] Type de message personnalisé.  
		 *   [EN] Custom message type.
		 * </param>
		 * <param name="Message">
		 *   [FR] Message à enregistrer.  
		 *   [EN] Message to log.
		 * </param>
		 **/
		public void Personnalise(string TypePersonnalise, string Message) => _Journal.Personnalise(TypePersonnalise, Message);

		/** 
		 * <summary>
		 *   [FR] Enregistre un message de journalisation de type Avertissement avec sous-niveau.  
		 *   [EN] Logs a journal message of type Warning with sub-level.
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
		public void Avertissement(string SousNiveau, string Message) => _Journal.Avertissement(SousNiveau, Message);

		/** 
		 * <summary>
		 *   [FR] Enregistre un message de journalisation de type Info avec sous-niveau.  
		 *   [EN] Logs a journal message of type Info with sub-level.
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
		public void Info(string SousNiveau, string Message) => _Journal.Info(SousNiveau, Message);

		/** 
		 * <summary>
		 *   [FR] Enregistre un message de journalisation de type Erreur avec sous-niveau.  
		 *   [EN] Logs a journal message of type Error with sub-level.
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
		public void Erreur(string SousNiveau, string Message) => _Journal.Erreur(SousNiveau, Message);

		/** 
		 * <summary>
		 *   [FR] Enregistre un message de journalisation de type Succès avec sous-niveau.  
		 *   [EN] Logs a journal message of type Success with sub-level.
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
		public void Succes(string SousNiveau, string Message) => _Journal.Succes(SousNiveau, Message);

		/** 
		 * <summary>
		 *   [FR] Enregistre un message de journalisation de type Personnalisé avec sous-niveau.  
		 *   [EN] Logs a journal message of type Custom with sub-level.
		 * </summary>
		 * <param name="TypePersonnalise">
		 *   [FR] Type de message personnalisé.  
		 *   [EN] Custom message type.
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
		public void Personnalise(string TypePersonnalise, string SousNiveau, string Message) 
			=> _Journal.Personnalise(TypePersonnalise, SousNiveau, Message);
	}
}
