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
using System.Text;
using GalacticShrine.Enumeration.GsP;
using GalacticShrine.Exceptions.GsP;

namespace GalacticShrine.Stockage.GsP {

	/**
	 * <summary>
	 *   [FR] Définit les constantes officielles du format Galactic-Shrine Package.
	 *   [EN] Defines official constants for the Galactic-Shrine Package format.
	 * </summary>
	 **/
	public static class ConstantesGsP {

		/**
		 * <summary>
		 *   [FR] Signature textuelle officielle du format.
		 *   [EN] Official textual format signature.
		 * </summary>
		 **/
		public const string Signature = "GSP";

		/**
		 * <summary>
		 *   [FR] Séparateur officiel entre la signature et la version du format.
		 *   [EN] Official separator between the signature and the format version.
		 * </summary>
		 **/
		public const string SeparateurVersion = ":";

		/**
		 * <summary>
		 *   [FR] Nom officiel écrit comme nom d'en-tête après la signature versionnée.
		 *   [EN] Official name written as header name after the versioned signature.
		 * </summary>
		 **/
		public const string NomEnTete = Signature;

		/**
		 * <summary>
		 *   [FR] Extension officielle des paquets Galactic-Shrine Package.
		 *   [EN] Official extension of Galactic-Shrine Package files.
		 * </summary>
		 **/
		public const string Extension = ".GsP";

		/**
		 * <summary>
		 *   [FR] Extension officielle sans le point initial.
		 *   [EN] Official extension without the leading dot.
		 * </summary>
		 **/
		public const string ExtensionSansPoint = "GsP";

		/**
		 * <summary>
		 *   [FR] Nom interne officiel du manifeste optionnel GsP.
		 *   [EN] Official internal name of the optional GsP manifest.
		 * </summary>
		 **/
		public const string NomInterneManifeste = "manifest.GsP.json";

		/**
		 * <summary>
		 *   [FR] Version du format interne du manifeste GsP.
		 *   [EN] Internal GsP manifest format version.
		 * </summary>
		 **/
		public const int VersionManifeste = 1;

		/**
		 * <summary>
		 *   [FR] Encodage officiel du manifeste GsP JSON.
		 *   [EN] Official encoding of the GsP JSON manifest.
		 * </summary>
		 **/
		public static readonly Encoding EncodageManifeste = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

		/**
		 * <summary>
		 *   [FR] Préfixe officiel de toute signature binaire GsP versionnée.
		 *   [EN] Official prefix of every versioned GsP binary signature.
		 * </summary>
		 **/
		public static readonly string PrefixeEnteteFormat = Signature + SeparateurVersion;

		/**
		 * <summary>
		 *   [FR] Octets du préfixe officiel de signature.
		 *   [EN] Bytes of the official signature prefix.
		 * </summary>
		 **/
		public static readonly byte[] PrefixeSignature = Encoding.ASCII.GetBytes(PrefixeEnteteFormat);

		/**
		 * <summary>
		 *   [FR] Construit l'en-tête officiel pour une version donnée du format GsP.
		 *   [EN] Builds the official header for a given GsP format version.
		 * </summary>
		 * <param name="Version">
		 *   [FR] Version du format GsP.
		 *   [EN] GsP format version.
		 * </param>
		 **/
		public static string ConstruireEnteteFormat(VersionPack Version) => ConstruireEnteteFormat((int)Version);

		/**
		 * <summary>
		 *   [FR] Construit l'en-tête officiel pour un numéro de version donné.
		 *   [EN] Builds the official header for a given version number.
		 * </summary>
		 * <param name="Version">
		 *   [FR] Numéro de version du format.
		 *   [EN] Format version number.
		 * </param>
		 **/
		public static string ConstruireEnteteFormat(int Version) => Signature + SeparateurVersion + Version;

		/**
		 * <summary>
		 *   [FR] Construit la signature binaire officielle pour une version donnée du format GsP.
		 *   [EN] Builds the official binary signature for a given GsP format version.
		 * </summary>
		 * <param name="Version">
		 *   [FR] Version du format GsP.
		 *   [EN] GsP format version.
		 * </param>
		 **/
		public static byte[] ConstruireSignature(VersionPack Version) => Encoding.ASCII.GetBytes(ConstruireEnteteFormat(Version));

		/**
		 * <summary>
		 *   [FR] Indique si la version est prise en charge par cette implémentation.
		 *   [EN] Indicates whether the version is supported by this implementation.
		 * </summary>
		 * <param name="Version">
		 *   [FR] Version à tester.
		 *   [EN] Version to test.
		 * </param>
		 **/
		public static bool EstVersionSupportee(VersionPack Version) => Version is VersionPack.V1 or VersionPack.V2;

		/**
		 * <summary>
		 *   [FR] Convertit un numéro de version en version GsP supportée.
		 *   [EN] Converts a version number into a supported GsP version.
		 * </summary>
		 * <param name="NumeroVersion">
		 *   [FR] Numéro de version lu depuis l'en-tête.
		 *   [EN] Version number read from the header.
		 * </param>
		 **/
		public static VersionPack ConvertirVersion(int NumeroVersion) {

			VersionPack Version = (VersionPack)NumeroVersion;

			if(!EstVersionSupportee(Version))
				throw new GspFormatException($"Version de signature GSP non supportée : {NumeroVersion}.");

			return Version;
		}
	}
}
