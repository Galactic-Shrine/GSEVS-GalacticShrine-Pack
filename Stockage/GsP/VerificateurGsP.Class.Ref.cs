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

#nullable enable
using System;
using System.Collections.Generic;
using GalacticShrine.GsP.Configuration;
using GalacticShrine.Enumeration.GsP;
using GalacticShrine.Exceptions.GsP;

namespace GalacticShrine.Stockage.GsP {

	/**
	 * <summary>
	 *   [FR] Fournit la vérification officielle complète des paquets GsP.
	 *   [EN] Provides official complete verification of GsP packages.
	 * </summary>
	 **/
	public static class VerificateurGsP {

		/**
		 * <summary>
		 *   [FR] Vérifie un paquet GsP et retourne un résultat détaillé sans relancer les exceptions capturées.
		 *   [EN] Verifies a GsP package and returns a detailed result without rethrowing captured exceptions.
		 * </summary>
		 **/
		public static ResultatVerificationGsP Verifier(string CheminDuPaquet, Parametres? Parametres = null) {

			ResultatVerificationGsP Resultat = new(CheminDuPaquet);

			try {
				ValidateurGsP.ValiderPaquetExiste(CheminDuPaquet);
			}
			catch(GspFichierIntrouvableException Exception) {
				Resultat.AjouterAnomalie(new AnomalieGsP(TypeAnomalieGsP.PaquetIntrouvable, "GSP-PAQUET-INTROUVABLE", Exception.Message, Exception: Exception));
				return Resultat;
			}
			catch(GspArgumentException Exception) {
				Resultat.AjouterAnomalie(new AnomalieGsP(TypeAnomalieGsP.CheminPaquet, "GSP-CHEMIN-PAQUET", Exception.Message, Exception: Exception));
				return Resultat;
			}
			catch(GspException Exception) {
				Resultat.AjouterAnomalie(new AnomalieGsP(TypeAnomalieGsP.CheminPaquet, "GSP-CHEMIN-PAQUET", Exception.Message, Exception: Exception));
				return Resultat;
			}

			Parametres ParametresEffectifs = Parametres ?? global::GalacticShrine.GsP.GsP.CreerParametresParDefaut();
			ParametresEffectifs.Version = VersionPack.Inconnue;

			try {
				using global::GalacticShrine.GsP.GsP Paquet = new(ParametresEffectifs);
				Paquet.Ouvrir(CheminDuPaquet);
				Resultat.VersionDetectee = Paquet.Parametres.Version;

				IReadOnlyList<(string NomInterne, long TailleOriginale, long TailleCompressee)> Entrees = Paquet.Lister();
				Resultat.NombreEntrees = Entrees.Count;
				VerifierIndex(Resultat, Paquet.Parametres.Version, Entrees);

				foreach(var Entree in Entrees) {
					VerifierLecture(Resultat, Paquet, Entree.NomInterne);
				}
			}
			catch(GspFormatException Exception) {
				Resultat.AjouterAnomalie(new AnomalieGsP(TypeAnomalieGsP.Format, "GSP-FORMAT", Exception.Message, Exception: Exception));
			}
			catch(GspNonSupportesException Exception) {
				Resultat.AjouterAnomalie(new AnomalieGsP(TypeAnomalieGsP.VersionNonSupportee, "GSP-VERSION-NON-SUPPORTEE", Exception.Message, Exception: Exception));
			}
			catch(GspValidationException Exception) {
				Resultat.AjouterAnomalie(new AnomalieGsP(TypeAnomalieGsP.SignatureGlobale, "GSP-SIGNATURE-GLOBALE", Exception.Message, Exception: Exception));
			}
			catch(Exception Exception) {
				Resultat.AjouterAnomalie(new AnomalieGsP(TypeAnomalieGsP.Generale, "GSP-VERIFICATION", Exception.Message, Exception: Exception));
			}

			return Resultat;
		}

		private static void VerifierIndex(
			ResultatVerificationGsP Resultat,
			VersionPack Version,
			IReadOnlyList<(string NomInterne, long TailleOriginale, long TailleCompressee)> Entrees
		) {

			HashSet<string> Noms = new(StringComparer.OrdinalIgnoreCase);

			foreach(var Entree in Entrees) {

				try {
					ValidateurGsP.NormaliserNomInterne(Version, Entree.NomInterne);
				}
				catch(GspException Exception) {
					Resultat.AjouterAnomalie(new AnomalieGsP(TypeAnomalieGsP.NomInterne, "GSP-NOM-INTERNE", Exception.Message, Entree.NomInterne, Exception));
				}

				if(!Noms.Add(Entree.NomInterne)) {
					Resultat.AjouterAnomalie(new AnomalieGsP(
						TypeAnomalieGsP.Doublon,
						"GSP-DOUBLON",
						string.Format("Le nom interne est dupliqué : {0}. / Duplicate internal name: {0}.", Entree.NomInterne),
						Entree.NomInterne
					));
				}

				if(Entree.TailleOriginale < 0 || Entree.TailleCompressee < 0) {
					Resultat.AjouterAnomalie(new AnomalieGsP(
						TypeAnomalieGsP.Index,
						"GSP-TAILLE-INDEX",
						string.Format("Une taille d'index est négative pour : {0}.", Entree.NomInterne),
						Entree.NomInterne
					));
				}
			}
		}

		private static void VerifierLecture(ResultatVerificationGsP Resultat, global::GalacticShrine.GsP.GsP Paquet, string NomInterne) {

			try {
				using System.IO.Stream Flux = Paquet.LireFlux(NomInterne);
				Flux.CopyTo(System.IO.Stream.Null);
			}
			catch(GspValidationException Exception) {
				Resultat.AjouterAnomalie(new AnomalieGsP(TypeAnomalieGsP.Donnees, "GSP-DONNEES", Exception.Message, NomInterne, Exception));
			}
			catch(GspException Exception) {
				Resultat.AjouterAnomalie(new AnomalieGsP(TypeAnomalieGsP.Lecture, "GSP-LECTURE", Exception.Message, NomInterne, Exception));
			}
		}
	}
}
