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
using System.Text;

using GalacticShrine.Enumeration.GsP;

using GsPFacade = GalacticShrine.GsP.GsP;
using ProgressionEventArgsGsP = GalacticShrine.Evenements.GsP.ProgressionEventArgs;
using ProgressionInterfaceGsP = GalacticShrine.Interface.GsP.ProgressionInterface;

namespace GalacticShrine.Tests.GsP;

public sealed class GsPProgressionOfficielleTests {

	private sealed class ProgressionTest : ProgressionInterfaceGsP {

		public List<ProgressionEventArgsGsP> Notifications { get; } = [];

		public event EventHandler<ProgressionEventArgsGsP>? Progression;

		public void Notifier(EtapeProgression Etape, long Valeur, long Total, string? Message = null) {

			ProgressionEventArgsGsP Args = new(
				Etape: Etape,
				Valeur: Valeur,
				Total: Total,
				Message: Message
			);

			Notifications.Add(Args);
			Progression?.Invoke(this, Args);
		}
	}

	private static readonly UTF8Encoding EncodageUtf8SansBom = new(encoderShouldEmitUTF8Identifier: false);

	[Fact(DisplayName = "GsP | Progression Officielle | Peut Etre Activee Via Parametres")]
	public void ProgressionOfficielle_PeutEtreActiveeViaParametres() {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPProgressionOfficielleTests", Guid.NewGuid().ToString("N"));
		var CheminSource = Path.Combine(Racine, "README.txt");
		var CheminPaquet = Path.Combine(Racine, "Package.GsP");
		Directory.CreateDirectory(Racine);
		File.WriteAllText(CheminSource, "Progression officielle", EncodageUtf8SansBom);

		ProgressionTest Fournisseur = new();

		using(GsPFacade GsP = new()) {
			GsP.Parametres.Progression.EstActive = true;
			GsP.Parametres.Progression.Fournisseur = Fournisseur;
			GsP.Parametres.Compression.EstActive = false;

			GsP
				.AjouterFichier(CheminSource)
				.Enregistrer(CheminPaquet, "Package.Progression", "Galactic-Shrine.Tests");
		}

		Assert.True(Fournisseur.Notifications.Count > 0);
		Assert.Contains(Fournisseur.Notifications, Notification => Notification.Etape == EtapeProgression.Debut);
		Assert.Contains(Fournisseur.Notifications, Notification => Notification.Etape == EtapeProgression.Terminee);
	}

	[Fact(DisplayName = "GsP | Progression Officielle | Constructeur Fournisseur Configure Les Parametres")]
	public void ProgressionOfficielle_ConstructeurFournisseurConfigureLesParametres() {

		ProgressionTest Fournisseur = new();

		using GsPFacade GsP = new(Fournisseur);

		Assert.True(GsP.Parametres.Progression.EstActive);
		Assert.True(GsP.Parametres.Progression.EstConfigure);
		Assert.Same(Fournisseur, GsP.Parametres.Progression.Fournisseur);
	}

	[Fact(DisplayName = "GsP | Progression Officielle | Evenement Public Relaye La Progression")]
	public void ProgressionOfficielle_EvenementPublicRelayeLaProgression() {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPProgressionOfficielleTests", Guid.NewGuid().ToString("N"));
		var CheminSource = Path.Combine(Racine, "README.txt");
		var CheminPaquet = Path.Combine(Racine, "Package.GsP");
		Directory.CreateDirectory(Racine);
		File.WriteAllText(CheminSource, "Evenement progression", EncodageUtf8SansBom);

		var NombreNotifications = 0;

		using(GsPFacade GsP = new()) {
			GsP.Progression += (_, _) => NombreNotifications++;
			GsP.Parametres.Compression.EstActive = false;

			GsP
				.AjouterFichier(CheminSource)
				.Enregistrer(CheminPaquet, "Package.Progression.Event", "Galactic-Shrine.Tests");
		}

		Assert.True(NombreNotifications > 0);
	}
}
