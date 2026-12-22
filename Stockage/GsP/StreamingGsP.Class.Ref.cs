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
using System.IO;
using GalacticShrine.GsP.Configuration;

namespace GalacticShrine.Stockage.GsP {

	/**
	 * <summary>
	 *   [FR] Fournit les utilitaires officiels de copie streaming du format GsP.
	 *   [EN] Provides official streaming copy utilities for the GsP format.
	 * </summary>
	 **/
	public static class StreamingGsP {

		/**
		 * <summary>
		 *   [FR] Copie un flux source vers un flux destination avec un tampon configurable.
		 *   [EN] Copies a source stream to a destination stream using a configurable buffer.
		 * </summary>
		 * <param name="Source">
		 *   [FR] Flux source lisible.
		 *   [EN] Readable source stream.
		 * </param>
		 * <param name="Destination">
		 *   [FR] Flux destination inscriptible.
		 *   [EN] Writable destination stream.
		 * </param>
		 * <param name="TailleTampon">
		 *   [FR] Taille du tampon de copie.
		 *   [EN] Copy buffer size.
		 * </param>
		 * <param name="Progression">
		 *   [FR] Rappel facultatif appelé après chaque bloc copié.
		 *   [EN] Optional callback invoked after each copied block.
		 * </param>
		 * <returns>
		 *   [FR] Nombre total d'octets copiés.
		 *   [EN] Total number of copied bytes.
		 * </returns>
		 **/
		public static long Copier(Stream Source, Stream Destination, int TailleTampon = ParametresStreamingGsP.TailleTamponParDefaut, Action<long>? Progression = null) {

			ArgumentNullException.ThrowIfNull(Source);
			ArgumentNullException.ThrowIfNull(Destination);

			if(!Source.CanRead)
				throw new InvalidOperationException("Le flux source doit être lisible. / Source stream must be readable.");

			if(!Destination.CanWrite)
				throw new InvalidOperationException("Le flux de destination doit être inscriptible. / Destination stream must be writable.");

			if(TailleTampon <= 0)
				throw new ArgumentOutOfRangeException(nameof(TailleTampon), TailleTampon, "La taille du tampon doit être strictement positive. / Buffer size must be strictly positive.");

			byte[] Tampon = new byte[TailleTampon];
			long TotalCopie = 0;
			int NombreOctetsLus;

			while((NombreOctetsLus = Source.Read(Tampon, 0, Tampon.Length)) > 0) {

				Destination.Write(Tampon, 0, NombreOctetsLus);
				TotalCopie += NombreOctetsLus;
				Progression?.Invoke(TotalCopie);
			}

			return TotalCopie;
		}
	}
}
