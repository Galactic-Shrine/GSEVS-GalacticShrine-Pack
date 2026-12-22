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
using System.IO;
using System.Text;
using GalacticShrine.Enumeration.GsP;
using GalacticShrine.Enumeration.Compression;
using GalacticShrine.Enumeration.Securite;
using GalacticShrine.Exceptions.GsP;
using static GalacticShrine.Enumeration.Compression.SignatureGlobaleMode;
using static GalacticShrine.Enumeration.Securite.Hachage;

namespace GalacticShrine.Stockage.GsP {

	/**
   * <summary>
   *   [FR] En-tête de fichier pour le format GSP.  
   *   [EN] File header for the GSP format.
   * </summary>
   **/
	internal sealed class EnTete {

		/** 
		 * <summary>
		 *   [FR] Signature textuelle officielle du format GsP.  
		 *   [EN] Official textual signature of the GsP format.
		 * </summary>
		 **/
		public const string SignatureTexte = ConstantesGsP.Signature;

		/** 
		 * <summary>
		 *   [FR] Séparateur officiel entre la signature et la version du format.  
		 *   [EN] Official separator between the signature and the format version.
		 * </summary>
		 **/
		public const string SeparateurVersion = ConstantesGsP.SeparateurVersion;

		/** 
		 * <summary>
		 *   [FR] Nom fixe de l’en-tête.  
		 *   [EN] Fixed name of the header.
		 * </summary>
		 **/
		public const string NomEnTete = ConstantesGsP.NomEnTete;

		/** 
		 * <summary>
		 *   [FR] Préfixe officiel de l'en-tête versionné.  
		 *   [EN] Official prefix of the versioned header.
		 * </summary>
		 **/
		public static readonly byte[] PrefixeSignature = ConstantesGsP.PrefixeSignature;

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
		public static string ConstruireEnteteFormat(VersionPack Version) => ConstantesGsP.ConstruireEnteteFormat(Version);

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
		public static byte[] ConstruireSignature(VersionPack Version) => ConstantesGsP.ConstruireSignature(Version);

		/** 
		 * <summary>
		 *	 [FR] Mode de signature globale
		 *	 [EN] Global signature mode.
		 * </summary>
		 **/
		public SignatureGlobaleMode ModeSignatureGlobale { get; set; } = Aucune;

		/** 
		 * <summary>
		 *	 [FR] Algorithme utilisé pour la signature
		 *	 [EN] Algorithm used for the signature.
		 * </summary> 
		 **/
		public Hachage AlgorithmeSignatureGlobale { get; set; } = SHA256;

		/** 
		 * <summary>
		 *	 [FR] Signature globale binaire
		 *	 [EN] Raw global signature bytes.
		 * </summary>
		 **/
		public byte[] SignatureGlobale { get; set; } = [];

		/**
		 * <summary>
		 *   [FR] Version du pack.  
		 *   [EN] Pack version.
		 * </summary>
		 **/
		public VersionPack Version { get; set; }

		/** 
		 * <summary>
		 *   [FR] Nom du pack.  
		 *   [EN] Pack name.
		 * </summary>
		 **/
		public string NomDuPack { get; set; } = string.Empty;

		/** 
		 * <summary>
		 *   [FR] Créateur du pack.  
		 *   [EN] Pack creator.
		 * </summary>
		 **/
		public string Createur { get; set; } = string.Empty;

		/**
		 * [FR] Métadonnées globales associées au pack.  
		 * [EN] Global metadata associated with the pack.
		 **/
		public string Meta { get; set; } = string.Empty;

		/** 
		 * <summary>
		 *   [FR] Taille totale du fichier pack (en octets).  
		 *   [EN] Total size of the pack file (in bytes).
		 * </summary>
		 **/
		public long TailleDuFichier { get; set; } // patched at the end

		/** 
		 * <summary>
		 *   [FR] Nombre de fichiers dans le pack.  
		 *   [EN] Number of files in the pack.
		 * </summary>
		 **/
		public int NombreDeFichiers { get; set; }

		/** 
		 * <summary>
		 *   [FR] Écrit l’en-tête GSP dans le flux binaire.  
		 *   [EN] Writes the GSP header to the binary stream.
		 * </summary>
		 * <param name="w">
		 *   [FR] Écrivain binaire où écrire l’en-tête.  
		 *   [EN] Binary writer to write the header to.
		 * </param>
		 * <param name="h">
		 *   [FR] En-tête GSP à écrire.  
		 *   [EN] GSP header to write.
		 * </param>
		 **/
		public static void Ecrire(BinaryWriter Ecrivain, EnTete EnTete) {

			// Signature officielle versionnée : GSP:1, GSP:2, ...
			Ecrivain.Write(ConstruireSignature(EnTete.Version));
			// HeaderName
			Ecrivain.Write(NomEnTete);
			// Version
			Ecrivain.Write((int)EnTete.Version);
			// NomDuPack / Createur
			Ecrivain.Write(EnTete.NomDuPack ?? string.Empty);
			Ecrivain.Write(EnTete.Createur ?? string.Empty);
			Ecrivain.Write(EnTete.Meta ?? string.Empty);
			// FileSize placeholder
			Ecrivain.Write(EnTete.TailleDuFichier);
			// FileCount
			Ecrivain.Write(EnTete.NombreDeFichiers);

			// --- signature globale ---
			Ecrivain.Write((byte)EnTete.ModeSignatureGlobale);
			Ecrivain.Write((int)EnTete.AlgorithmeSignatureGlobale);

			int len = EnTete.SignatureGlobale?.Length ?? 0;
			Ecrivain.Write(len);

			if(len > 0)
				Ecrivain.Write(EnTete.SignatureGlobale);
		}

		/** 
		 * <summary>
		 *   [FR] Lit et valide l’en-tête GSP depuis le flux binaire.  
		 *   [EN] Reads and validates the GSP header from the binary stream.
		 * </summary>
		 * <param name="Lecteur">
		 *   [FR] Lecteur binaire depuis lequel lire l’en-tête.  
		 *   [EN] Binary reader to read the header from.
		 * </param>
		 * <returns>
		 *   [FR] Position courante dans le flux après la lecture et la validation de l’en-tête.  
		 *   [EN] Current position in the stream after reading and validating the header.
		 * </returns>
		 * <exception cref="GspFormatException">
		 *   [FR] Levée si le format de l’en-tête est invalide.  
		 *   [EN] Thrown if the header format is invalid.
		 * </exception>
		 **/
		public static long LireEtValider(BinaryReader Lecteur) {

			return LireEtValider(Lecteur: Lecteur, VersionSignature: out _);
		}

		/** 
		 * <summary>
		 *   [FR] Lit et valide l’en-tête GSP depuis le flux binaire, puis retourne la version trouvée dans la signature.
		 *   [EN] Reads and validates the GSP header from the binary stream, then returns the version found in the signature.
		 * </summary>
		 * <param name="Lecteur">
		 *   [FR] Lecteur binaire depuis lequel lire l’en-tête.  
		 *   [EN] Binary reader to read the header from.
		 * </param>
		 * <param name="VersionSignature">
		 *   [FR] Version du format lue depuis la signature binaire officielle.
		 *   [EN] Format version read from the official binary signature.
		 * </param>
		 * <returns>
		 *   [FR] Position courante dans le flux après la lecture et la validation de l’en-tête.  
		 *   [EN] Current position in the stream after reading and validating the header.
		 * </returns>
		 * <exception cref="GspFormatException">
		 *   [FR] Levée si le format de l’en-tête est invalide.  
		 *   [EN] Thrown if the header format is invalid.
		 * </exception>
		 **/
		public static long LireEtValider(BinaryReader Lecteur, out VersionPack VersionSignature) {

			VersionSignature = VersionPack.Inconnue;

			// Lecture du préfixe officiel : GSP:
			byte[] PrefixeLu = Lecteur.ReadBytes(PrefixeSignature.Length);

			if(PrefixeLu.Length != PrefixeSignature.Length)
				throw new GspFormatException("Signature GSP tronquée.");

			for(int Index = 0; Index < PrefixeSignature.Length; Index++) {

				if(PrefixeLu[Index] != PrefixeSignature[Index])
					throw new GspFormatException("Signature GSP invalide.");
			}

			// V1 et V2 utilisent actuellement une version numérique sur un caractère : GSP:1 / GSP:2.
			byte OctetVersion;

			try {

				OctetVersion = Lecteur.ReadByte();
			}
			catch(EndOfStreamException Exception) {

				throw new GspFormatException("Version de signature GSP tronquée.", Exception);
			}

			char CaractereVersion = (char)OctetVersion;

			if(!char.IsDigit(CaractereVersion))
				throw new GspFormatException("Version de signature GSP invalide.");

			int NumeroVersion = CaractereVersion - '0';
			VersionSignature = ConstantesGsP.ConvertirVersion(NumeroVersion);

			// HeaderName
			string Nom = Lecteur.ReadString();

			if(!string.Equals(Nom, NomEnTete, StringComparison.Ordinal))
				throw new GspFormatException("Nom d'en-tête GSP invalide.");

			// Retourne la position courante pour que l'appelant poursuive la lecture (version, etc.)
			return Lecteur.BaseStream.Position;
		}

		/** 
		 * <summary>
		 *   [FR] Lit l’en-tête GSP depuis le flux binaire.  
		 *   [EN] Reads the GSP header from the binary stream.
		 * </summary>
		 * <param name="Lecteur">
		 *   [FR] Lecteur binaire depuis lequel lire l’en-tête.  
		 *   [EN] Binary reader to read the header from.
		 * </param>
		 * <returns>
		 *   [FR] En-tête GSP lu depuis le flux.  
		 *   [EN] GSP header read from the stream.
		 * </returns>
		 **/
		public static EnTete Lire(BinaryReader Lecteur) => Lire(Lecteur, VersionPack.Inconnue);

		/**
		 * <summary>
		 *   [FR] Lit l’en-tête GSP depuis le flux binaire et vérifie sa cohérence avec la version de signature.
		 *   [EN] Reads the GSP header from the binary stream and verifies consistency with the signature version.
		 * </summary>
		 * <param name="Lecteur">
		 *   [FR] Lecteur binaire depuis lequel lire l’en-tête.
		 *   [EN] Binary reader to read the header from.
		 * </param>
		 * <param name="VersionSignature">
		 *   [FR] Version détectée dans la signature binaire officielle.
		 *   [EN] Version detected in the official binary signature.
		 * </param>
		 **/
		public static EnTete Lire(BinaryReader Lecteur, VersionPack VersionSignature) {

			VersionPack VersionEntete = (VersionPack)Lecteur.ReadInt32();

			if(VersionSignature != VersionPack.Inconnue && VersionEntete != VersionSignature)
				throw new GspFormatException(
					$"Version GSP incohérente : signature {VersionSignature}, en-tête {VersionEntete}."
				);

			EnTete? EnTete = new() {

				// A ce stade, signature + header-name ont déjà été validés
				Version = VersionEntete,
				NomDuPack = Lecteur.ReadString(),
				Createur = Lecteur.ReadString(),
				Meta = Lecteur.ReadString(),
				TailleDuFichier = Lecteur.ReadInt64(),
				NombreDeFichiers = Lecteur.ReadInt32(),

				// --- signature globale ---

				ModeSignatureGlobale = (SignatureGlobaleMode)Lecteur.ReadByte(),
				AlgorithmeSignatureGlobale = (Hachage)Lecteur.ReadInt32()
			};

			int len = Lecteur.ReadInt32();
			EnTete.SignatureGlobale = (len > 0) ? Lecteur.ReadBytes(len) : [];

			return EnTete;
		}
	}
}
