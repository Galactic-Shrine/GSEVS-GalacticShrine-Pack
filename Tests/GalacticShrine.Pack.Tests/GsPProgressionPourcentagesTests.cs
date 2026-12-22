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
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

using GalacticShrine.Enumeration.GsP;

using GsPFacade = GalacticShrine.GsP.GsP;
using ProgressionEventArgsGsP = GalacticShrine.Evenements.GsP.ProgressionEventArgs;

namespace GalacticShrine.Tests.GsP;

public sealed class GsPProgressionPourcentagesTests {

	private static readonly UTF8Encoding EncodageUtf8SansBom = new(encoderShouldEmitUTF8Identifier: false);

	[Fact(DisplayName = "GsP | Progression | Calcule Le Pourcentage Total Simple")]
	public void Progression_CalculeLePourcentageTotalSimple() {

		ProgressionEventArgsGsP Args = new(
			Etape: EtapeProgression.Finalisation,
			Valeur: 5,
			Total: 10,
			Message: "Test"
		);

		Assert.Equal(50.0, Args.PourcentageTotal, precision: 2);
		Assert.Equal(0.0, Args.PourcentageFichier, precision: 2);
		Assert.Equal(Args.PourcentageTotal, Args.Pourcentage, precision: 2);
	}

	[Fact(DisplayName = "GsP | Progression | Calcule Le Pourcentage Du Fichier En Cours")]
	public void Progression_CalculeLePourcentageDuFichierEnCours() {

		ProgressionEventArgsGsP Args = new(
			Etape: EtapeProgression.Hachage,
			NomDuFichier: "Assets/Logo.png",
			Valeur: 1,
			Total: 4,
			Message: "SHA256"
		);

		Assert.True(Args.EstLieAUnFichier);
		Assert.Equal(75.0, Args.PourcentageFichier, precision: 2);
		Assert.Equal(43.75, Args.PourcentageTotal, precision: 2);
	}

	[Fact(DisplayName = "GsP | Progression | Borne Les Pourcentages Entre Zero Et Cent")]
	public void Progression_BorneLesPourcentagesEntreZeroEtCent() {

		ProgressionEventArgsGsP ArgsDepassement = new(
			Etape: EtapeProgression.Finalisation,
			Valeur: 20,
			Total: 10,
			Message: "Dépassement"
		);

		ProgressionEventArgsGsP ArgsTermineeSansTotal = new(
			Etape: EtapeProgression.Terminee,
			Valeur: null,
			Total: null,
			Message: "Terminée"
		);

		Assert.Equal(100.0, ArgsDepassement.PourcentageTotal, precision: 2);
		Assert.Equal(100.0, ArgsTermineeSansTotal.PourcentageTotal, precision: 2);
		Assert.Equal(100.0, ArgsTermineeSansTotal.PourcentageFichier, precision: 2);
	}

	[Fact(DisplayName = "GsP | Progression | Evenement Public Expose Les Pourcentages")]
	public void Progression_EvenementPublicExposeLesPourcentages() {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPProgressionPourcentagesTests", Guid.NewGuid().ToString("N"));
		var CheminSource1 = Path.Combine(Racine, "README.txt");
		var CheminSource2 = Path.Combine(Racine, "Config", "config.GsC");
		var CheminPaquet = Path.Combine(Racine, "Package.GsP");

		Directory.CreateDirectory(Path.GetDirectoryName(CheminSource2)!);
		File.WriteAllText(CheminSource1, "Progression globale", EncodageUtf8SansBom);
		File.WriteAllText(CheminSource2, "<{Application}>\nNom ~> \"Test\";", EncodageUtf8SansBom);

		List<ProgressionEventArgsGsP> Notifications = new();

		using(GsPFacade GsP = new()) {
			GsP.Parametres.Version = VersionPack.V2;
			GsP.Parametres.Progression.EstActive = true;
			GsP.Parametres.Compression.EstActive = false;
			GsP.Progression += (_, Args) => Notifications.Add(Args);

			GsP
				.AjouterFichier(CheminSource1, "README.txt")
				.AjouterFichier(CheminSource2, "Config/config.GsC")
				.Enregistrer(CheminPaquet, "Package.Progression.Pourcentages", "Galactic-Shrine.Tests");
		}

		Assert.NotEmpty(Notifications);
		Assert.All(Notifications, Args => Assert.InRange(Args.PourcentageTotal, 0.0, 100.0));
		Assert.All(Notifications, Args => Assert.InRange(Args.PourcentageFichier, 0.0, 100.0));
		Assert.Contains(Notifications, Args => Args.EstLieAUnFichier && Args.PourcentageFichier > 0.0);
		Assert.Contains(Notifications, Args => Args.Etape == EtapeProgression.Terminee && Args.PourcentageTotal == 100.0);
	}
}
