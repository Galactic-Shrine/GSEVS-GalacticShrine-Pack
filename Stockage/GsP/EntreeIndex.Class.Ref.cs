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

namespace GalacticShrine.Stockage.GsP {

	/**
   * <summary>
   *   [FR] Entrée d’index par fichier dans une archive GSP.  
   *   [EN] Per-file index entry in a GSP archive.
   * </summary>
   **/
	internal sealed class EntreeIndex {

		/** 
		 * <summary>
		 *   [FR] Nom interne du fichier dans l’archive.  
		 *   [EN] Internal file name in the archive.
		 * </summary>
		 **/
		public string Nom { get; set; } = string.Empty;

		/** 
		 * <summary>
		 *   [FR] Taille originale du fichier (non compressé).  
		 *   [EN] Original file size (uncompressed).
		 * </summary>
		 **/
		public long TailleOriginale { get; set; }

		/** 
		 * <summary>
		 *   [FR] Taille compressée du fichier.  
		 *   [EN] Compressed file size.
		 * </summary>
		 **/
		public long TailleCompressee { get; set; }

		/** 
		 * <summary>
		 *   [FR] Offset du fichier dans l’archive.  
		 *   [EN] File offset in the archive.
		 * </summary>
		 **/
		public long Decalage { get; set; }

		/** 
		 * <summary>
		 *   [FR] Identifiant de la méthode de compression utilisée.  
		 *   [EN] Identifier of the compression method used.
		 * </summary>
		 **/
		public byte CompressionId { get; set; } // 0=None,1=GZip,2=Deflate,3=Brotli

		/** 
		 * <summary>
		 *   [FR] Métadonnées associées au fichier.  
		 *   [EN] Metadata associated with the file.
		 * </summary>
		 **/
		public string Meta { get; set; } = string.Empty;

		/** 
		 * <summary>
		 *   [FR] Hachage du fichier compressé.  
		 *   [EN] Hash of the compressed file.
		 * </summary>
		 **/
		public byte[] Hachage { get; set; } = [];

		/** 
		 * <summary>
		 *   [FR] Position du champ Decalage dans le flux (pour patch ultérieur).  
		 *   [EN] Position of the Offset field in the stream (for later patching).
		 * </summary>
		 **/
		public long PositionDecalageCorrectif { get; set; }

		/** 
		 * <summary>
		 *   [FR] Écrit une entrée d’index dans le flux binaire.  
		 *   [EN] Writes an index entry to the binary stream.
		 * </summary>
		 * <param name="Ecrivain">
		 *   [FR] Écrivain binaire où écrire l’entrée.  
		 *   [EN] Binary writer to write the entry to.
		 * </param>
		 * <param name="Entree">
		 *   [FR] Entrée d’index à écrire.  
		 *   [EN] Index entry to write.
		 * </param>
		 **/
		public static void Ecrire(BinaryWriter Ecrivain, EntreeIndex Entree) {

			Ecrivain.Write(value: Entree.Nom ?? string.Empty);
			Ecrivain.Write(value: Entree.TailleOriginale);
			Ecrivain.Write(value: Entree.TailleCompressee);

			/**
			 * [FR] On écrit un placeholder pour le decalage réel, qui sera patché plus tard.
			 * [EN] We write a placeholder for the real offset, which will be patched later.
			 **/
			Entree.PositionDecalageCorrectif = Ecrivain.BaseStream.Position;
			Ecrivain.Write(value: 0L); // placeholder

			Ecrivain.Write(value: Entree.CompressionId);
			Ecrivain.Write(value: Entree.Meta ?? string.Empty);

			Ecrivain.Write(value: Entree.Hachage?.Length ?? 0);

			if(Entree.Hachage is not null && Entree.Hachage.Length > 0) {

				Ecrivain.Write(buffer: Entree.Hachage);
			}
		}

		/** 
		 * <summary>
		 *   [FR] Lit une entrée d’index depuis le flux binaire.  
		 *   [EN] Reads an index entry from the binary stream.
		 * </summary>
		 * <param name="Lecteur">
		 *   [FR] Lecteur binaire depuis lequel lire l’entrée.  
		 *   [EN] Binary reader to read the entry from.
		 * </param>
		 * <returns>
		 *   [FR] Entrée d’index lue depuis le flux.  
		 *   [EN] Index entry read from the stream.
		 * </returns>
		 **/
		public static EntreeIndex Lire(BinaryReader Lecteur) {

			EntreeIndex? EntreeIndex = new() {

				Nom = Lecteur.ReadString(),
				TailleOriginale = Lecteur.ReadInt64(),
				TailleCompressee = Lecteur.ReadInt64(),
				Decalage = Lecteur.ReadInt64(),
				CompressionId = Lecteur.ReadByte(),
				Meta = Lecteur.ReadString()
			};

			int LongueurDonneesHachage = Lecteur.ReadInt32();
			EntreeIndex.Hachage = (LongueurDonneesHachage > 0) ? Lecteur.ReadBytes(count: LongueurDonneesHachage) : [];

			return EntreeIndex;
		}

		/** 
		 * <summary>
		 *   [FR] Patch l’offset réel du fichier dans l’entrée d’index.  
		 *   [EN] Patches the real file offset in the index entry.
		 * </summary>
		 * <param name="Ecrivain">
		 *   [FR] Écrivain binaire où patcher l’offset.  
		 *   [EN] Binary writer to patch the offset in.
		 * </param>
		 * <param name="Entree">
		 *   [FR] Entrée d’index à patcher.  
		 *   [EN] Index entry to patch.
		 * </param>
		 * <param name="DecalageReel">
		 *   [FR] Decalage réel du fichier dans l’archive.  
		 *   [EN] Real file offset in the archive.
		 * </param>
		 **/
		public static void MettreAJourDecalageCorrectif(BinaryWriter Ecrivain, EntreeIndex Entree, long DecalageReel) {

			long save = Ecrivain.BaseStream.Position;
			Ecrivain.BaseStream.Seek(offset: Entree.PositionDecalageCorrectif, origin: SeekOrigin.Begin);
			Ecrivain.Write(value: DecalageReel);
			Ecrivain.BaseStream.Seek(offset: save, origin: SeekOrigin.Begin);
		}
	}
}
