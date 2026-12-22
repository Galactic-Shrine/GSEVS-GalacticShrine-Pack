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
using StreamingGsP = GalacticShrine.Stockage.GsP.StreamingGsP;

namespace GalacticShrine.Tests.GsP;

public sealed class GsPStreamingOfficielTests {

	private static readonly UTF8Encoding EncodageUtf8SansBom = new(encoderShouldEmitUTF8Identifier: false);

	[Fact(DisplayName = "GsP | Streaming Officiel | Parametres Par Defaut Sont Actifs")]
	public void StreamingOfficiel_ParametresParDefautSontActifs() {

		using GsPFacade GsP = new();

		Assert.True(GsP.Parametres.Streaming.EstActif);
		Assert.True(GsP.Parametres.Streaming.EstConfigure);
		Assert.True(GsP.Parametres.Streaming.TailleTampon > 0);
	}

	[Fact(DisplayName = "GsP | Streaming Officiel | Copie Un Flux Avec Tampon Configure")]
	public void StreamingOfficiel_CopieUnFluxAvecTamponConfigure() {

		byte[] Donnees = EncodageUtf8SansBom.GetBytes("0123456789ABCDEF");
		using MemoryStream Source = new(Donnees);
		using MemoryStream Destination = new();
		List<long> Progression = new();

		long Total = StreamingGsP.Copier(Source, Destination, TailleTampon: 4, Progression: Progression.Add);

		Assert.Equal(Donnees.Length, Total);
		Assert.Equal(Donnees, Destination.ToArray());
		Assert.True(Progression.Count >= 4);
		Assert.Equal(Donnees.Length, Progression[^1]);
	}

	[Fact(DisplayName = "GsP | Streaming Officiel | LireFlux Retourne Le Contenu Sans Tableau Intermediaire Public")]
	public void StreamingOfficiel_LireFluxRetourneLeContenu() {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPStreamingOfficielTests", Guid.NewGuid().ToString("N"));
		var CheminSource = Path.Combine(Racine, "README.txt");
		var CheminPaquet = Path.Combine(Racine, "Package.GsP");
		Directory.CreateDirectory(Racine);
		File.WriteAllText(CheminSource, "Lecture flux GsP", EncodageUtf8SansBom);

		using(GsPFacade Createur = new()) {
			Createur.Parametres.Compression.EstActive = false;
			Createur
				.AjouterFichier(CheminSource)
				.Enregistrer(CheminPaquet, "Package.Streaming.Lecture", "Galactic-Shrine.Tests");
		}

		using GsPFacade Lecteur = new();
		Lecteur.Ouvrir(CheminPaquet);

		using Stream Flux = Lecteur.LireFlux("README.txt");
		using MemoryStream Tampon = new();
		Flux.CopyTo(Tampon);

		Assert.Equal("Lecture flux GsP", EncodageUtf8SansBom.GetString(Tampon.ToArray()));
	}

	[Fact(DisplayName = "GsP | Streaming Officiel | CopierDans Relaye Une Progression En Octets")]
	public void StreamingOfficiel_CopierDansRelayeUneProgressionEnOctets() {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPStreamingOfficielTests", Guid.NewGuid().ToString("N"));
		var CheminSource = Path.Combine(Racine, "Config", "config.GsC");
		var CheminPaquet = Path.Combine(Racine, "Package.GsP");
		Directory.CreateDirectory(Path.GetDirectoryName(CheminSource)!);
		File.WriteAllText(CheminSource, "<{Application}>\nNom ~> \"Streaming\";", EncodageUtf8SansBom);

		List<ProgressionEventArgsGsP> Notifications = new();

		using(GsPFacade Createur = new()) {
			Createur.Parametres.Version = VersionPack.V2;
			Createur.Parametres.Compression.EstActive = false;
			Createur
				.AjouterFichier(CheminSource, "Config/config.GsC")
				.Enregistrer(CheminPaquet, "Package.Streaming.Copie", "Galactic-Shrine.Tests");
		}

		using GsPFacade Lecteur = new();
		Lecteur.Parametres.Streaming.TailleTampon = 4;
		Lecteur.Progression += (_, Args) => Notifications.Add(Args);
		Lecteur.Ouvrir(CheminPaquet);

		using MemoryStream Destination = new();
		Lecteur.CopierDans("Config/config.GsC", Destination);

		string Texte = EncodageUtf8SansBom.GetString(Destination.ToArray());
		Assert.Contains("Streaming", Texte);
		Assert.Contains(Notifications, Args => Args.Etape == EtapeProgression.EcritureBloc && Args.PossedeProgressionPreciseEnOctets);
		Assert.Contains(Notifications, Args => Args.Etape == EtapeProgression.EcritureBloc && Args.PourcentageFichier > 0.0 && Args.PourcentageFichier <= 100.0);
		Assert.Contains(Notifications, Args => Args.Etape == EtapeProgression.EcritureBloc && Args.OctetsTraites == Args.OctetsTotaux);
	}

	[Fact(DisplayName = "GsP | Streaming Officiel | Refuse Une Taille De Tampon Invalide")]
	public void StreamingOfficiel_RefuseUneTailleDeTamponInvalide() {

		using GsPFacade GsP = new();
		Assert.Throws<ArgumentOutOfRangeException>(() => GsP.Parametres.Streaming.TailleTampon = 0);
	}
}
