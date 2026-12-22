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
using System.Security.Cryptography;
using GalacticShrine.Enumeration.Compression;
using GalacticShrine.Enumeration.Securite;
using GalacticShrine.Exceptions;

namespace GalacticShrine.Outils {

	/**
	 * <summary>
	 *	 [FR] Utilitaires pour calculer une signature globale.
	 *	 [EN] Helpers to compute global signatures.
	 * </summary>
	 **/
	internal static class AssistantSignatureGlobale {

		/**
		 * <summary>
		 *	 [FR] Calcule la signature globale (hash ou HMAC) sur une portion de flux.
		 *	 [EN] Computes the global signature (hash or HMAC) over a slice of a stream.
		 * </summary>
		 * <param name="Flux">
		 *	 [FR] Flux à lire.
		 *	 [EN] Feeds to read.
		 * </param>
		 * <param name="DecalageChargeUtile">
		 *	 [FR] Position de départ dans le flux.
		 *	 [EN] Starting position in the flow.
		 * </param>
		 * <param name="LongueurChargeUtile">
		 *	 [FR] Longueur de la zone à signer.
		 *	 [EN] Length of the area to be signed.
		 * </param>
		 * <param name="Mode">
		 *	 [FR] Mode de signature (<see cref="SignatureGlobaleMode.Aucune"/>, <see cref="SignatureGlobaleMode.Hash"/>, <see cref="SignatureGlobaleMode.Hmac"/>).
		 *	 [EN] Signature mode (<see cref="SignatureGlobaleMode.Aucune"/>(none), <see cref="SignatureGlobaleMode.Hash"/>, <see cref="SignatureGlobaleMode.Hmac"/>).
		 * </param>
		 * <param name="Algorithmes">
		 *	 [FR] Algorithme de hash/HMAC.
		 *	 [FR] Hash algorithm/HMAC.
		 * </param>
		 * <param name="CleHmac">
		 *	 [FR] Clé HMAC éventuelle.
		 *	 [EN] Possible HMAC key.
		 * </param>
		 * <returns>
		 *	 [FR] Signature binaire.
		 *	 [EN] Binary signature.
		 * </returns>
		 **/
		public static byte[] CalculerSignatureGlobale(Stream Flux, long DecalageChargeUtile, long LongueurChargeUtile, SignatureGlobaleMode Mode, 
			Hachage Algorithmes, byte[]? CleHmac) {

			if(Mode == SignatureGlobaleMode.Aucune || LongueurChargeUtile <= 0)
				return [];

			if(!Flux.CanRead)
				throw new GsArgumentException("Le flux fourni ne supporte pas la lecture.", nameof(Flux));

			Flux.Position = DecalageChargeUtile;

			const int BufferSize = 1024 * 1024;
			byte[] buffer = new byte[BufferSize];

			switch(Mode) {
				case SignatureGlobaleMode.Hash:
				using(var hash = CreerHash(Algorithmes)) {
					long restant = LongueurChargeUtile;
					while(restant > 0) {
						int aLire = (int)Math.Min(restant, BufferSize);
						int lus = Flux.Read(buffer, 0, aLire);
						if(lus <= 0)
							break;

						hash.TransformBlock(buffer, 0, lus, null, 0);
						restant -= lus;
					}

					hash.TransformFinalBlock([], 0, 0);
					return hash.Hash ?? [];
				}

				case SignatureGlobaleMode.Hmac:
				if(CleHmac is null || CleHmac.Length == 0)
					throw new GsArgumentException(
						"La clé HMAC de signature globale est vide ou null.",
						nameof(CleHmac));

				using(var hmac = CreerHmac(Algorithmes, CleHmac)) {
					long restant = LongueurChargeUtile;
					while(restant > 0) {
						int aLire = (int)Math.Min(restant, BufferSize);
						int lus = Flux.Read(buffer, 0, aLire);
						if(lus <= 0)
							break;

						hmac.TransformBlock(buffer, 0, lus, null, 0);
						restant -= lus;
					}

					hmac.TransformFinalBlock([], 0, 0);
					return hmac.Hash ?? [];
				}

				default:
				throw new GsNonSupportesException(
					"Mode de signature globale '{0}' non supporté.", Mode);
			}
		}

		/**
		 * <summary>
		 *	 [FR] Crée une instance de l’algorithme de hash spécifié.
		 *	 [EN] Creates an instance of the specified hash algorithm.
		 * </summary>
		 * <param name="Algorithmes">
		 *	 [FR] Algorithme de hash.
		 *	 [EN] Hash algorithm.
		 * </param>
		 * <returns>
		 *	 [FR] Instance de l’algorithme de hash.
		 *	 [EN] Instance of the hash algorithm.
		 * </returns>
		 **/
		private static HashAlgorithm CreerHash(Hachage Algorithmes) {

			return Algorithmes switch {

				Hachage.MD5 => MD5.Create(),
				Hachage.SHA1 => SHA1.Create(),
				Hachage.SHA256 => SHA256.Create(),
				Hachage.SHA384 => SHA384.Create(),
				Hachage.SHA512 => SHA512.Create(),
				_ => throw new GsNonSupportesException(
					"Algorithme de hash '{0}' non supporté pour la signature globale.", Algorithmes)
			};
		}

		/**
		 * <summary>
		 *	 [FR] Crée une instance de l’algorithme HMAC spécifié avec la clé fournie.
		 *	 [EN] Creates an instance of the specified HMAC algorithm with the provided key.
		 * </summary>
		 * <param name="Algorithmes">
		 *	 [FR] Algorithme HMAC.
		 *	 [EN] HMAC algorithm.
		 * </param>
		 * <param name="Cle">
		 *	 [FR] Clé HMAC.
		 *	 [EN] HMAC key.
		 * </param>
		 * <returns>
		 *	 [FR] Instance de l’algorithme HMAC.
		 *	 [EN] Instance of the HMAC algorithm.
		 * </returns>
		 **/
		private static HMAC CreerHmac(Hachage Algorithmes, byte[] Cle) {

			return Algorithmes switch {

				Hachage.MD5 => new HMACMD5(Cle),
				Hachage.SHA1 => new HMACSHA1(Cle),
				Hachage.SHA256 => new HMACSHA256(Cle),
				Hachage.SHA384 => new HMACSHA384(Cle),
				Hachage.SHA512 => new HMACSHA512(Cle),
				_ => throw new GsNonSupportesException(
					"Algorithme de HMAC '{0}' non supporté pour la signature globale.", Algorithmes)
			};
		}
	}
}
