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

namespace GalacticShrine.Stockage.GsP {

	/**
	 * <summary>
	 *   [FR] Représente un fichier en attente d’être packagé dans le prochain paque gsp.  
	 *   [EN] Represents a file pending to be packaged in the next gsp pack.
	 * </summary>
	 **/
	internal sealed class FichierEnAttente {

		/** 
		 * <summary>
		 *   [FR] Chemin source du fichier à packager.
		 *   [EN] Source path of the file to be packaged.
		 * </summary>
		 **/
		public string CheminSource { get; }

		/** 
		 * <summary>
		 *   [FR] Nom interne du fichier dans le pack gsp.
		 *   [EN] Internal name of the file in the gsp pack.
		 * </summary>
		 **/
		public string NomInterne { get; }

		/** 
		 * <summary>
		 *   [FR] Métadonnées associées au fichier (optionnel).
		 *   [EN] Metadata associated with the file (optional).
		 * </summary>
		 **/
		public string Meta { get; }

		/**
		 * <summary>
		 *   [FR] Initialise une nouvelle instance de la classe <see cref="FichierEnAttente"/>.  
		 *   [EN] Initializes a new instance of the <see cref="FichierEnAttente"/> class.
		 * </summary>
		 * <param name="Chemin">
		 *   [FR] Chemin source du fichier à packager.  
		 *   [EN] Source path of the file to be packaged.
		 * </param>
		 * <param name="Nom">
		 *   [FR] Nom interne du fichier dans le pack gsp.  
		 *   [EN] Internal name of the file in the gsp pack.
		 * </param>
		 * <param name="Metadonnees">
		 *   [FR] Métadonnées associées au fichier (optionnel).  
		 *   [EN] Metadata associated with the file (optional).
		 * </param>
		 **/
		public FichierEnAttente(string Chemin, string Nom, string Metadonnees) {

			CheminSource = Chemin ?? throw new System.ArgumentNullException(nameof(Chemin));
			NomInterne = Nom ?? throw new System.ArgumentNullException(nameof(Nom));
			Meta = Metadonnees ?? string.Empty;
		}
	}
}
