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
using GalacticShrine.Enumeration.GsP;
using GalacticShrine.Evenements.GsP;

namespace GalacticShrine.Interface.GsP {

	/**
   * <summary>
   *   [FR] Contrat minimal pour recevoir les notifications de progression des opérations GSP.  
   *   [EN] Minimal contract to receive progress notifications from GSP operations.
   * </summary>
   * <remarks>
   *   [FR] L’implémentation peut se contenter d’implémenter <see cref="Notifier"/> ou d’exposer en plus  
   *        un événement <see cref="Progression"/> relayé vers une UI, un logger, etc.  
   *   [EN] Implementations may simply implement <see cref="Notifier"/> or additionally expose the  
   *        <see cref="Progression"/> event to relay updates to UI, logger, etc.
   * </remarks>
   **/
	public interface ProgressionInterface {

		/**
     * <summary>
     *   [FR] Notification d’avancement d’une opération GSP.  
     *   [EN] Progress notification for a GSP operation.
     * </summary>
     * <param name="Etape">
     *   [FR] Étape de progression (préparation, compression, cryptage, lecture, etc.).  
     *   [EN] Progress step (prepare, compress, encrypt, read, etc.).
     * </param>
     * <param name="Valeur">
     *   [FR] Valeur courante de progression (ex. fichiers traités).  
     *   [EN] Current progress value (e.g. processed files).
     * </param>
     * <param name="Total">
     *   [FR] Valeur totale (si connue), sinon 0.  
     *   [EN] Total value (if known), otherwise 0.
     * </param>
     * <param name="Message">
     *   [FR] Message optionnel descriptif de l’étape.  
     *   [EN] Optional descriptive message for the step.
     * </param>
     **/
		void Notifier(EtapeProgression Etape, long Valeur, long Total, string? Message = null);

		/**
     * <summary>
     *   [FR] Événement de progression standardisé, permettant de relayer un <see cref="ProgressionEventArgs"/>  
     *        vers des abonnés externes (UI, logs, etc.).  
     *   [EN] Standardized progress event, allowing relaying of <see cref="ProgressionEventArgs"/>  
     *        to external subscribers (UI, logs, etc.).
     * </summary>
     **/
		event EventHandler<ProgressionEventArgs>? Progression;
	}
}
