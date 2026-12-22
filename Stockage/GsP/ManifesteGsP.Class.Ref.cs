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
using System.Text.Json;
using System.Text.Json.Serialization;
using GalacticShrine.Exceptions.GsP;

namespace GalacticShrine.Stockage.GsP {

	/**
	 * <summary>
	 *   [FR] Représente le manifeste optionnel officiel d'un paquet GsP.
	 *   [EN] Represents the official optional manifest of a GsP package.
	 * </summary>
	 * <remarks>
	 *   [FR] Ce manifeste reste indépendant de GsC/GsCc et utilise une sérialisation JSON interne simple.
	 *   [EN] This manifest remains independent from GsC/GsCc and uses a simple internal JSON serialization.
	 * </remarks>
	 **/
	public sealed class ManifesteGsP {

		private static readonly JsonSerializerOptions OptionsJson = new() {
			WriteIndented = true,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
		};

		/**
		 * <summary>
		 *   [FR] Version du format interne du manifeste GsP.
		 *   [EN] Internal GsP manifest format version.
		 * </summary>
		 **/
		public int VersionFormat { get; set; } = ConstantesGsP.VersionManifeste;

		/**
		 * <summary>
		 *   [FR] Identité du format propriétaire.
		 *   [EN] Proprietary format identity.
		 * </summary>
		 **/
		public string Format { get; set; } = ConstantesGsP.Signature;

		/**
		 * <summary>
		 *   [FR] Nom logique du paquet.
		 *   [EN] Logical package name.
		 * </summary>
		 **/
		public string Nom { get; set; } = string.Empty;

		/**
		 * <summary>
		 *   [FR] Version fonctionnelle du paquet.
		 *   [EN] Functional package version.
		 * </summary>
		 **/
		public string Version { get; set; } = string.Empty;

		/**
		 * <summary>
		 *   [FR] Type logique du paquet : Package, Plugin, Update, Theme, Ressource, etc.
		 *   [EN] Logical package type: Package, Plugin, Update, Theme, Resource, etc.
		 * </summary>
		 **/
		public string Type { get; set; } = string.Empty;

		/**
		 * <summary>
		 *   [FR] Auteur ou créateur du paquet.
		 *   [EN] Package author or creator.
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
		 *   [FR] Date de création UTC du manifeste.
		 *   [EN] UTC creation date of the manifest.
		 * </summary>
		 **/
		public DateTime DateCreationUtc { get; set; } = DateTime.UtcNow;

		/**
		 * <summary>
		 *   [FR] Métadonnées libres sous forme clé/valeur.
		 *   [EN] Free key/value metadata.
		 * </summary>
		 **/
		public Dictionary<string, string> Metadonnees { get; set; } = new(StringComparer.OrdinalIgnoreCase);

		/**
		 * <summary>
		 *   [FR] Sérialise le manifeste en JSON interne.
		 *   [EN] Serializes the manifest to internal JSON.
		 * </summary>
		 **/
		public string ConvertirEnJson() => JsonSerializer.Serialize(this, OptionsJson);

		/**
		 * <summary>
		 *   [FR] Alias explicite de <see cref="ConvertirEnJson"/>.
		 *   [EN] Explicit alias of <see cref="ConvertirEnJson"/>.
		 * </summary>
		 **/
		public string ToJson() => ConvertirEnJson();

		/**
		 * <summary>
		 *   [FR] Désérialise un manifeste GsP depuis le JSON interne.
		 *   [EN] Deserializes a GsP manifest from internal JSON.
		 * </summary>
		 **/
		public static ManifesteGsP DepuisJson(string Json) {

			if(string.IsNullOrWhiteSpace(Json))
				throw new GspFormatException("Le manifeste GsP ne peut pas être vide. / GsP manifest cannot be empty.");

			try {

				ManifesteGsP? Manifeste = JsonSerializer.Deserialize<ManifesteGsP>(Json, OptionsJson);

				if(Manifeste is null)
					throw new GspFormatException("Le manifeste GsP est invalide. / GsP manifest is invalid.");

				Valider(Manifeste);
				return Manifeste;
			}
			catch(JsonException Exception) {

				throw new GspFormatException("Le manifeste GsP contient un JSON invalide. / GsP manifest contains invalid JSON.", Exception);
			}
		}

		/**
		 * <summary>
		 *   [FR] Alias explicite de <see cref="DepuisJson"/>.
		 *   [EN] Explicit alias of <see cref="DepuisJson"/>.
		 * </summary>
		 **/
		public static ManifesteGsP FromJson(string Json) => DepuisJson(Json);

		/**
		 * <summary>
		 *   [FR] Valide les champs obligatoires du manifeste.
		 *   [EN] Validates required manifest fields.
		 * </summary>
		 **/
		public static void Valider(ManifesteGsP Manifeste) {

			ArgumentNullException.ThrowIfNull(Manifeste);

			if(Manifeste.VersionFormat != ConstantesGsP.VersionManifeste)
				throw new GspNonSupportesException($"Version de manifeste GsP non supportée : {Manifeste.VersionFormat}. / Unsupported GsP manifest version: {Manifeste.VersionFormat}.");

			if(!string.Equals(Manifeste.Format, ConstantesGsP.Signature, StringComparison.OrdinalIgnoreCase))
				throw new GspFormatException($"Format de manifeste GsP invalide : {Manifeste.Format}. / Invalid GsP manifest format: {Manifeste.Format}.");

			if(string.IsNullOrWhiteSpace(Manifeste.Nom))
				throw new GspFormatException("Le nom du manifeste GsP ne peut pas être vide. / GsP manifest name cannot be empty.");

			if(string.IsNullOrWhiteSpace(Manifeste.Version))
				throw new GspFormatException("La version du manifeste GsP ne peut pas être vide. / GsP manifest version cannot be empty.");

			if(string.IsNullOrWhiteSpace(Manifeste.Type))
				throw new GspFormatException("Le type du manifeste GsP ne peut pas être vide. / GsP manifest type cannot be empty.");

			if(string.IsNullOrWhiteSpace(Manifeste.Auteur))
				throw new GspFormatException("L'auteur du manifeste GsP ne peut pas être vide. / GsP manifest author cannot be empty.");
		}
	}
}
