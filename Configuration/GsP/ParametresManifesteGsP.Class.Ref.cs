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
using GalacticShrine.Stockage.GsP;

namespace GalacticShrine.GsP.Configuration {

	/**
	 * <summary>
	 *   [FR] Paramètres officiels du manifeste optionnel GsP.
	 *   [EN] Official settings of the optional GsP manifest.
	 * </summary>
	 **/
	public sealed class ParametresManifesteGsP {

		/**
		 * <summary>
		 *   [FR] Indique si le manifeste interne doit être généré automatiquement à l'enregistrement.
		 *   [EN] Indicates whether the internal manifest must be generated automatically during save.
		 * </summary>
		 **/
		public bool EstActif { get; set; }

		/**
		 * <summary>
		 *   [FR] Nom interne officiel du manifeste dans le paquet.
		 *   [EN] Official internal manifest name in the package.
		 * </summary>
		 **/
		public string NomInterne { get; set; } = ConstantesGsP.NomInterneManifeste;

		/**
		 * <summary>
		 *   [FR] Nom logique du paquet. Si vide, le nom fourni à Enregistrer est utilisé.
		 *   [EN] Logical package name. If empty, the name supplied to Save is used.
		 * </summary>
		 **/
		public string Nom { get; set; } = string.Empty;

		/**
		 * <summary>
		 *   [FR] Version fonctionnelle du paquet.
		 *   [EN] Functional package version.
		 * </summary>
		 **/
		public string Version { get; set; } = "1.0.0";

		/**
		 * <summary>
		 *   [FR] Type logique du paquet : Package, Plugin, Update, Theme, Ressource, etc.
		 *   [EN] Logical package type: Package, Plugin, Update, Theme, Resource, etc.
		 * </summary>
		 **/
		public string Type { get; set; } = "Package";

		/**
		 * <summary>
		 *   [FR] Auteur du paquet. Si vide, le créateur fourni à Enregistrer est utilisé.
		 *   [EN] Package author. If empty, the creator supplied to Save is used.
		 * </summary>
		 **/
		public string Auteur { get; set; } = string.Empty;

		/**
		 * <summary>
		 *   [FR] Description libre du paquet.
		 *   [EN] Free package description.
		 * </summary>
		 **/
		public string Description { get; set; } = string.Empty;

		/**
		 * <summary>
		 *   [FR] Date de création UTC fixe. Si nulle, la date courante est utilisée.
		 *   [EN] Fixed UTC creation date. If null, the current date is used.
		 * </summary>
		 **/
		public DateTime? DateCreationUtc { get; set; }

		/**
		 * <summary>
		 *   [FR] Métadonnées libres du manifeste.
		 *   [EN] Free manifest metadata.
		 * </summary>
		 **/
		public Dictionary<string, string> Metadonnees { get; } = new(StringComparer.OrdinalIgnoreCase);

		/**
		 * <summary>
		 *   [FR] Indique si le manifeste est configuré pour être généré.
		 *   [EN] Indicates whether the manifest is configured for generation.
		 * </summary>
		 **/
		public bool EstConfigure => EstActif;

		/**
		 * <summary>
		 *   [FR] Configure rapidement le manifeste optionnel.
		 *   [EN] Quickly configures the optional manifest.
		 * </summary>
		 **/
		public ParametresManifesteGsP Utiliser(string Version, string Type = "Package", string Description = "") {

			EstActif = true;
			this.Version = string.IsNullOrWhiteSpace(Version) ? "1.0.0" : Version;
			this.Type = string.IsNullOrWhiteSpace(Type) ? "Package" : Type;
			this.Description = Description ?? string.Empty;
			return this;
		}

		/**
		 * <summary>
		 *   [FR] Construit le manifeste effectif à écrire dans le paquet.
		 *   [EN] Builds the effective manifest to write into the package.
		 * </summary>
		 **/
		public ManifesteGsP CreerManifeste(string NomDuPaquet, string Createur) {

			ManifesteGsP Manifeste = new() {
				Nom = ValeurOuDefaut(Nom, NomDuPaquet),
				Version = ValeurOuDefaut(Version, "1.0.0"),
				Type = ValeurOuDefaut(Type, "Package"),
				Auteur = ValeurOuDefaut(Auteur, Createur),
				Description = Description ?? string.Empty,
				DateCreationUtc = DateCreationUtc ?? DateTime.UtcNow
			};

			foreach(KeyValuePair<string, string> Entree in Metadonnees) {

				Manifeste.Metadonnees[Entree.Key] = Entree.Value;
			}

			ManifesteGsP.Valider(Manifeste);
			return Manifeste;
		}

		private static string ValeurOuDefaut(string Valeur, string Defaut)
			=> string.IsNullOrWhiteSpace(Valeur) ? Defaut : Valeur;
	}
}
