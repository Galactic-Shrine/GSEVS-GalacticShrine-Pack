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

using System.IO;

namespace GalacticShrine.Interface.GsP {

	/**
	* <summary>
	*   [FR] Couche d’E/S typée pour l’accès aux fichiers utilisés par le module GSP.  
	*        Permet de brancher des sources/destinations personnalisées (disque, mémoire, réseau…).  
	*   [EN] Typed I/O layer for file access used by the GSP module.  
	*        Lets you plug custom sources/targets (disk, memory, network…).
	* </summary>
	**/
	
	public interface StockageInterface {

		/**
     * <summary>
     *   [FR] Ouvre un flux en lecture sur une ressource identifiée par son chemin.  
     *   [EN] Opens a read stream for a resource identified by its path.
     * </summary>
     * <param name="Chemin">
     *   [FR] Chemin logique ou physique de la ressource.  
     *   [EN] Logical or physical path of the resource.
     * </param>
     * <returns>
     *   [FR] Flux lisible positionné au début.  
     *   [EN] Readable stream positioned at start.
     * </returns>
     **/
		Stream OuvrirLecture(string Chemin);

		/**
     * <summary>
     *   [FR] Crée ou remplace une ressource et retourne un flux en écriture. Pour la signature globale, le flux doit aussi supporter la lecture et le positionnement.  
     *   [EN] Creates or replaces a resource and returns a write stream. For global signature, the stream must also support reading and seeking.
     * </summary>
     * <param name="Chemin">
     *   [FR] Chemin logique ou physique de la ressource.  
     *   [EN] Logical or physical path of the resource.
     * </param>
     * <param name="Ecraser">
     *   [FR] Quand faux, l’appel doit échouer si la ressource existe.  
     *   [EN] When false, the call must fail if the resource already exists.
     * </param>
     * <returns>
     *   [FR] Flux inscriptible positionné au début. Le stockage système officiel retourne un flux lisible/inscriptible.  
     *   [EN] Writable stream positioned at start. The official system storage returns a readable/writable stream.
     * </returns>
     **/
		Stream OuvrirEcriture(string Chemin, bool Ecraser = true);

		/**
     * <summary>
     *   [FR] Indique si une ressource existe.  
     *   [EN] Indicates whether a resource exists.
     * </summary>
     * <param name="Chemin">
     *   [FR] Chemin logique ou physique de la ressource.  
     *   [EN] Logical or physical path of the resource.
     * </param>
     **/
		bool Existe(string Chemin);
	}
}
