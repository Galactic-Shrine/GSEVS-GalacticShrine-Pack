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
	 *   [FR] Type officiel d'anomalie détectée pendant la vérification d'un paquet GsP.
	 *   [EN] Official anomaly type detected during GsP package verification.
	 * </summary>
	 **/
	public enum TypeAnomalieGsP {

		/** [FR] Anomalie générale. [EN] General anomaly. **/
		Generale = 0,

		/** [FR] Chemin ou extension du paquet invalide. [EN] Invalid package path or extension. **/
		CheminPaquet = 1,

		/** [FR] Paquet introuvable. [EN] Package not found. **/
		PaquetIntrouvable = 2,

		/** [FR] En-tête ou signature de format invalide. [EN] Invalid header or format signature. **/
		Format = 3,

		/** [FR] Version de format non supportée. [EN] Unsupported format version. **/
		VersionNonSupportee = 4,

		/** [FR] Signature globale invalide. [EN] Invalid global signature. **/
		SignatureGlobale = 5,

		/** [FR] Entrée d'index invalide. [EN] Invalid index entry. **/
		Index = 6,

		/** [FR] Nom interne invalide. [EN] Invalid internal name. **/
		NomInterne = 7,

		/** [FR] Fichier interne dupliqué. [EN] Duplicate internal file. **/
		Doublon = 8,

		/** [FR] Bloc de données ou somme de contrôle invalide. [EN] Invalid data block or checksum. **/
		Donnees = 9,

		/** [FR] Lecture ou extraction impossible. [EN] Read or extraction failure. **/
		Lecture = 10
	}
}
