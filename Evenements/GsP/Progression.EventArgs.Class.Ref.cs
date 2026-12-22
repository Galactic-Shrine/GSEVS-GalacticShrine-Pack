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
using GalacticShrine.Enumeration.GsP;

namespace GalacticShrine.Evenements.GsP {

	/**
	 * <summary>
	 *   [FR] Informations de progression pour les opérations GsP.
	 *   [EN] Progress information for GsP operations.
	 * </summary>
	 **/
	public sealed class ProgressionEventArgs(
		EtapeProgression Etape, string? NomDuFichier = null, long? Valeur = null, long? Total = null, string? Message = null
	) : EventArgs {

		/** 
		 * <summary>
		 *   [FR] Étape de progression.
		 *   [EN] Progress step.
		 * </summary>
		 **/
		public EtapeProgression Etape { get; } = Etape;

		/** 
		 * <summary>
		 *   [FR] Nom du fichier en cours de traitement, si applicable.
		 *   [EN] Name of the file being processed, when applicable.
		 * </summary>
		 **/
		public string? NomDuFichier { get; } = NomDuFichier;

		/** 
		 * <summary>
		 *   [FR] Valeur actuelle de progression brute.
		 *   [EN] Raw current progress value.
		 * </summary>
		 **/
		public long? Valeur { get; } = Valeur;

		/** 
		 * <summary>
		 *   [FR] Valeur totale de progression brute.
		 *   [EN] Raw total progress value.
		 * </summary>
		 **/
		public long? Total { get; } = Total;

		/** 
		 * <summary>
		 *   [FR] Message additionnel, si applicable.
		 *   [EN] Additional message, when applicable.
		 * </summary>
		 **/
		public string? Message { get; } = Message;

		/**
		 * <summary>
		 *   [FR] Indique si la progression concerne un fichier précis.
		 *   [EN] Indicates whether the progress entry concerns a specific file.
		 * </summary>
		 **/
		public bool EstLieAUnFichier => !string.IsNullOrWhiteSpace(NomDuFichier);

		/**
		 * <summary>
		 *   [FR] Indique si l'événement transporte une progression précise en octets.
		 *   [EN] Indicates whether the event carries precise byte progress.
		 * </summary>
		 **/
		public bool PossedeProgressionPreciseEnOctets => EstLieAUnFichier && Etape == EtapeProgression.EcritureBloc && Valeur.HasValue && Total.HasValue && Total.Value > 0 && Message?.Contains("streaming", StringComparison.OrdinalIgnoreCase) == true;

		/**
		 * <summary>
		 *   [FR] Nombre d'octets traités lorsque l'événement transporte une progression précise.
		 *   [EN] Number of processed bytes when the event carries precise progress.
		 * </summary>
		 **/
		public long? OctetsTraites => PossedeProgressionPreciseEnOctets ? Valeur : null;

		/**
		 * <summary>
		 *   [FR] Nombre total d'octets à traiter lorsque l'événement transporte une progression précise.
		 *   [EN] Total number of bytes to process when the event carries precise progress.
		 * </summary>
		 **/
		public long? OctetsTotaux => PossedeProgressionPreciseEnOctets ? Total : null;

		/**
		 * <summary>
		 *   [FR] Pourcentage global estimé de l'opération complète, entre 0 et 100.
		 *   [EN] Estimated global percentage of the complete operation, between 0 and 100.
		 * </summary>
		 **/
		public double PourcentageTotal {
			get {

				if(PossedeProgressionPreciseEnOctets)
					return CalculerPourcentage(Valeur.GetValueOrDefault(), Total.GetValueOrDefault());

				if(!Total.HasValue || Total.Value <= 0)
					return Etape == EtapeProgression.Terminee ? 100.0 : 0.0;

				if(!Valeur.HasValue)
					return 0.0;

				double TotalOperation = Total.Value;
				double ValeurOperation = Borner(Valeur.Value, 0.0, TotalOperation);

				if(EstLieAUnFichier) {

					double AvancementFichier = PourcentageFichier / 100.0;
					return Borner(((ValeurOperation + AvancementFichier) / TotalOperation) * 100.0, 0.0, 100.0);
				}

				return Borner((ValeurOperation / TotalOperation) * 100.0, 0.0, 100.0);
			}
		}

		/**
		 * <summary>
		 *   [FR] Pourcentage estimé du fichier en cours de traitement, entre 0 et 100.
		 *   [EN] Estimated percentage of the currently processed file, between 0 and 100.
		 * </summary>
		 **/
		public double PourcentageFichier {
			get {

				if(PossedeProgressionPreciseEnOctets)
					return CalculerPourcentage(Valeur.GetValueOrDefault(), Total.GetValueOrDefault());

				if(!EstLieAUnFichier)
					return Etape == EtapeProgression.Terminee ? 100.0 : 0.0;

				return Etape switch {
					EtapeProgression.ParcoursFichiers => 0.0,
					EtapeProgression.LectureBloc => 20.0,
					EtapeProgression.Compression => 25.0,
					EtapeProgression.VerificationHash => 40.0,
					EtapeProgression.Cryptage => 50.0,
					EtapeProgression.Decryptage => 65.0,
					EtapeProgression.Hachage => 75.0,
					EtapeProgression.Decompression => 85.0,
					EtapeProgression.EcritureBloc => 100.0,
					EtapeProgression.Terminee => 100.0,
					_ => 0.0
				};
			}
		}

		/**
		 * <summary>
		 *   [FR] Alias court du pourcentage global, utile pour les usages simples.
		 *   [EN] Short alias of the global percentage, useful for simple usage.
		 * </summary>
		 **/
		public double Pourcentage => PourcentageTotal;

		private static double CalculerPourcentage(long Valeur, long Total) {

			if(Total <= 0)
				return 0.0;

			return Borner(((double)Valeur / Total) * 100.0, 0.0, 100.0);
		}

		private static double Borner(double Valeur, double Minimum, double Maximum) {

			if(Valeur < Minimum)
				return Minimum;

			if(Valeur > Maximum)
				return Maximum;

			return Valeur;
		}
	}
}
