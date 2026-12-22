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
using System.Threading;
using System.Threading.Tasks;
using GalacticShrine.Exceptions.GsP;

namespace GalacticShrine.Services.GsP {

	/**
	 * <summary>
	 *   [FR] Flux de décompression en streaming pour GsP.  
	 *   [EN] Streaming decompression stream for GsP.
	 * </summary>
	 **/
	internal sealed class FluxDeDecompressionStreaming : Stream {

		/** 
		 * <summary>
		 *   [FR] Flux interne.  
		 *   [EN] Internal stream.
		 * </summary>
		 **/
		private readonly Stream _FluxInterne;

		/** 
		 * <summary>
		 *   [FR] Longueur attendue du flux décompressé.  
		 *   [EN] Expected length of the decompressed stream.
		 * </summary>
		 **/
		private readonly long _LongueurAttendue;

		/** 
		 * <summary>
		 *   [FR] Action à exécuter lorsque la décompression est terminée.  
		 *   [EN] Action to execute when decompression is complete.
		 * </summary>
		 **/
		private readonly Action<long>? _QuandTermine;

		/** 
		 * <summary>
		 *   [FR] Nombre d’octets lus jusqu’à présent.  
		 *   [EN] Number of bytes read so far.
		 * </summary>
		 **/
		private long _OctetsLus;

		/** 
		 * <summary>
		 *   [FR] Indicateur de fin de décompression.  
		 *   [EN] Decompression completion indicator.
		 * </summary>
		 **/
		private bool _Termine;

		/** 
		 * <summary>
		 *   [FR] Initialise une nouvelle instance de la classe <see cref="FluxDeDecompressionStreaming"/>.  
		 *   [EN] Initializes a new instance of the <see cref="FluxDeDecompressionStreaming"/> class.
		 * </summary>
		 * <param name="FluxInterne">
		 *   [FR] Flux interne à utiliser pour la décompression.  
		 *   [EN] Internal stream to use for decompression.
		 * </param>
		 * <param name="LongueurAttendue">
		 *   [FR] Longueur attendue du flux décompressé.  
		 *   [EN] Expected length of the decompressed stream.
		 * </param>
		 * <param name="quandTermine">
		 *   [FR] Action à exécuter lorsque la décompression est terminée.  
		 *   [EN] Action to execute when decompression is complete.
		 * </param>
		 **/
		public FluxDeDecompressionStreaming(Stream FluxInterne, long LongueurAttendue, Action<long>? QuandTermine) {

			_FluxInterne = FluxInterne ?? throw new ArgumentNullException(nameof(FluxInterne));
			_LongueurAttendue = LongueurAttendue;
			_QuandTermine = QuandTermine;
		}

		/** 
		 * <summary>
		 *   [FR] Indique si le flux supporte la lecture.  
		 *   [EN] Indicates whether the stream supports reading.
		 * </summary>
		 **/
		public override bool CanRead => _FluxInterne.CanRead;

		/** 
		 * <summary>
		 *   [FR] Indique si le flux supporte la recherche.  
		 *   [EN] Indicates whether the stream supports seeking.
		 * </summary>
		 **/
		public override bool CanSeek => false;

		/** 
		 * <summary>
		 *   [FR] Indique si le flux supporte l’écriture.  
		 *   [EN] Indicates whether the stream supports writing.
		 * </summary>
		 **/
		public override bool CanWrite => false;

		/** 
		 * <summary>
		 *   [FR] Longueur du flux.  
		 *   [EN] Length of the stream.
		 * </summary>
		 **/
		public override long Length => throw new GspNonSupportesException();

		/** 
		 * <summary>
		 *   [FR] Position courante dans le flux.  
		 *   [EN] Current position in the stream.
		 * </summary>
		 **/
		public override long Position {

			get => throw new GspNonSupportesException();
			set => throw new GspNonSupportesException();
		}

		/** 
		 * <summary>
		 *   [FR] Vide le flux.  
		 *   [EN] Flushes the stream.
		 * </summary>
		 **/
		public override void Flush() => _FluxInterne.Flush();

		/** 
		 * <summary>
		 *   [FR] Lit des octets depuis le flux.  
		 *   [EN] Reads bytes from the stream.
		 * </summary>
		 * <param name="buffer">
		 *   [FR] Tampon de destination.  
		 *   [EN] Destination buffer.
		 * </param>
		 * <param name="offset">
		 *   [FR] Offset dans le tampon où écrire les octets lus.  
		 *   [EN] Offset in the buffer to write the read bytes.
		 * </param>
		 * <param name="count">
		 *   [FR] Nombre maximal d’octets à lire.  
		 *   [EN] Maximum number of bytes to read.
		 * </param>
		 * <returns>
		 *   [FR] Nombre d’octets effectivement lus.  
		 *   [EN] Number of bytes actually read.
		 * </returns>
		 **/
		public override int Read(byte[] buffer, int offset, int count) {

			int n = _FluxInterne.Read(buffer, offset, count);
			ApresLecture(n);
			return n;
		}

		/** 
		 * <summary>
		 *   [FR] Lit des octets depuis le flux de manière asynchrone.  
		 *   [EN] Reads bytes from the stream asynchronously.
		 * </summary>
		 * <param name="buffer">
		 *   [FR] Tampon de destination.  
		 *   [EN] Destination buffer.
		 * </param>
		 * <param name="cancellationToken">
		 *   [FR] Jeton d’annulation.  
		 *   [EN] Cancellation token.
		 * </param>
		 * <returns>
		 *   [FR] Nombre d’octets effectivement lus.  
		 *   [EN] Number of bytes actually read.
		 * </returns>
		 **/
		public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) {

			int n = await _FluxInterne.ReadAsync(buffer, cancellationToken).ConfigureAwait(false);
			ApresLecture(n);
			return n;
		}

		/** 
		 * <summary>
		 *   [FR] Lit des octets depuis le flux de manière asynchrone.  
		 *   [EN] Reads bytes from the stream asynchronously.
		 * </summary>
		 * <param name="buffer">
		 *   [FR] Tampon de destination.  
		 *   [EN] Destination buffer.
		 * </param>
		 * <param name="offset">
		 *   [FR] Offset dans le tampon où écrire les octets lus.  
		 *   [EN] Offset in the buffer to write the read bytes.
		 * </param>
		 * <param name="count">
		 *   [FR] Nombre maximal d’octets à lire.  
		 *   [EN] Maximum number of bytes to read.
		 * </param>
		 * <param name="cancellationToken">
		 *   [FR] Jeton d’annulation.  
		 *   [EN] Cancellation token.
		 * </param>
		 * <returns>
		 *   [FR] Nombre d’octets effectivement lus.  
		 *   [EN] Number of bytes actually read.
		 * </returns>
		 **/
		public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) {

			int n = await _FluxInterne.ReadAsync(buffer.AsMemory(offset, count), cancellationToken).ConfigureAwait(false);
			ApresLecture(n);
			return n;
		}

		/** 
		 * <summary>
		 *   [FR] Traite les opérations après une lecture.  
		 *   [EN] Handles post-read operations.
		 * </summary>
		 * <param name="n">
		 *   [FR] Nombre d’octets lus.  
		 *   [EN] Number of bytes read.
		 * </param>
		 **/
		private void ApresLecture(int n) {

			if(n > 0) {

				Interlocked.Add(ref _OctetsLus, n);
			}
			else if(n == 0) {

				Terminer();
			}
		}

		/** 
		 * <summary>
		 *   [FR] Termine la décompression et invoque l’action de fin.  
		 *   [EN] Completes decompression and invokes the completion action.
		 * </summary>
		 **/
		private void Terminer() {

			if(_Termine)
				return;

			_Termine = true;
			_QuandTermine?.Invoke(Interlocked.Read(ref _OctetsLus));
		}

		/** 
		 * <summary>
		 *   [FR] Recherche dans le flux (non supporté).  
		 *   [EN] Seeks in the stream (not supported).
		 * </summary>
		 * <param name="offset">
		 *   [FR] Offset de recherche.  
		 *   [EN] Seek offset.
		 * </param>
		 * <param name="origin">
		 *   [FR] Origine de la recherche.  
		 *   [EN] Seek origin.
		 * </param>
		 * <returns>
		 *   [FR] Nouvelle position dans le flux.  
		 *   [EN] New position in the stream.
		 * </returns>
		 **/
		public override long Seek(long offset, SeekOrigin origin) => throw new GspNonSupportesException();

		/** 
		 * <summary>
		 *   [FR] Définit la longueur du flux (non supporté).  
		 *   [EN] Sets the length of the stream (not supported).
		 * </summary>
		 * <param name="value">
		 *   [FR] Nouvelle longueur du flux.  
		 *   [EN] New length of the stream.
		 * </param>
		 **/
		public override void SetLength(long value) => throw new GspNonSupportesException();

		/** 
		 * <summary>
		 *   [FR] Écrit des octets dans le flux (non supporté).  
		 *   [EN] Writes bytes to the stream (not supported).
		 * </summary>
		 * <param name="buffer">
		 *   [FR] Tampon source.  
		 *   [EN] Source buffer.
		 * </param>
		 * <param name="offset">
		 *   [FR] Offset dans le tampon source.  
		 *   [EN] Offset in the source buffer.
		 * </param>
		 * <param name="count">
		 *   [FR] Nombre d’octets à écrire.  
		 *   [EN] Number of bytes to write.
		 * </param>
		 **/
		public override void Write(byte[] buffer, int offset, int count) => throw new GspNonSupportesException();

		/** 
		 * <summary>
		 *	 [FR] Libère les ressources utilisées par le flux.
		 *	 [EN] Releases the resources used by the stream.
		 * </summary>
		 * <param name="disposing">
		 *	 [FR] Vrai si appelé depuis Dispose, faux si appelé depuis le finaliseur.
		 *	 [EN] True if called from Dispose, false if called from the finalizer.
		 * </param>
		 **/
		protected override void Dispose(bool disposing) {

			if(disposing) {

				Terminer();
				_FluxInterne.Dispose();
			}

			base.Dispose(disposing);
		}
	}
}
