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
using GalacticShrine.Stockage.GsP;

using GsPFacade = GalacticShrine.GsP.GsP;

namespace GalacticShrine.Tests.GsP;

public sealed class GsPManifesteOptionnelTests {

	private static readonly UTF8Encoding EncodageUtf8SansBom = new(encoderShouldEmitUTF8Identifier: false);

	[Fact(DisplayName = "GsP | Manifeste Optionnel | Parametres Construisent Un Manifeste JSON")]
	public void ManifesteOptionnel_ParametresConstruisentUnManifesteJson() {

		var Parametres = GsPFacade.CreerParametresAvecManifeste("2.1.0", "Plugin", "Plugin de configuration Galactic-Shrine");
		Parametres.Manifeste.Nom = "GalacticShrine.Plugin.Configuration";
		Parametres.Manifeste.Auteur = "Galactic-Shrine";
		Parametres.Manifeste.DateCreationUtc = new DateTime(2026, 6, 9, 12, 0, 0, DateTimeKind.Utc);
		Parametres.Manifeste.Metadonnees["Canal"] = "Stable";

		ManifesteGsP Manifeste = Parametres.Manifeste.CreerManifeste("Fallback", "FallbackAuthor");
		string Json = Manifeste.ConvertirEnJson();
		ManifesteGsP Relu = ManifesteGsP.DepuisJson(Json);

		Assert.True(Parametres.Manifeste.EstActif);
		Assert.Equal(ConstantesGsP.NomInterneManifeste, Parametres.Manifeste.NomInterne);
		Assert.Equal("GalacticShrine.Plugin.Configuration", Relu.Nom);
		Assert.Equal("2.1.0", Relu.Version);
		Assert.Equal("Plugin", Relu.Type);
		Assert.Equal("Galactic-Shrine", Relu.Auteur);
		Assert.Equal("Stable", Relu.Metadonnees["Canal"]);
	}

	[Fact(DisplayName = "GsP | Manifeste Optionnel | Cree Ouvre Et Lit Un Manifeste V1")]
	public void ManifesteOptionnel_CreeOuvreEtLitUnManifesteV1() {

		var (CheminSource, CheminPaquet, Contenu) = CreerFichierSource("V1");
		var Parametres = GsPFacade.CreerParametresAvecManifeste("1.0.0", "Package", "Package de test V1");
		Parametres.Manifeste.Nom = "Package.Manifest.V1";
		Parametres.Manifeste.Metadonnees["Module"] = "GsP";

		using(GsPFacade Createur = new(Parametres)) {
			Createur
				.AjouterFichier(CheminSource)
				.Enregistrer(CheminPaquet, "Package.Manifest.V1", "Galactic-Shrine.Tests");
		}

		using GsPFacade Lecteur = new();
		Lecteur.Ouvrir(CheminPaquet);

		Assert.True(Lecteur.ContientManifeste());
		Assert.Equal(2, Lecteur.Lister().Count);
		Assert.Equal(Contenu, Lecteur.LireTexte("README.txt", EncodageUtf8SansBom));

		ManifesteGsP Manifeste = Lecteur.LireManifeste();
		Assert.Equal("Package.Manifest.V1", Manifeste.Nom);
		Assert.Equal("1.0.0", Manifeste.Version);
		Assert.Equal("Package", Manifeste.Type);
		Assert.Equal("Galactic-Shrine.Tests", Manifeste.Auteur);
		Assert.Equal("GsP", Manifeste.Metadonnees["Module"]);
	}

	[Fact(DisplayName = "GsP | Manifeste Optionnel | Fonctionne Avec Chemins Hierarchiques V2")]
	public void ManifesteOptionnel_FonctionneAvecCheminsHierarchiquesV2() {

		var (CheminSource, CheminPaquet, Contenu) = CreerFichierSource("V2");
		var Parametres = GsPFacade.CreerParametresAvecManifeste("1.2.0", "Plugin", "Plugin V2");
		Parametres.Version = VersionPack.V2;
		Parametres.Manifeste.Nom = "Package.Manifest.V2";

		using(GsPFacade Createur = new(Parametres)) {
			Createur
				.AjouterFichier(CheminSource, "Config/README.txt")
				.Enregistrer(CheminPaquet, "Package.Manifest.V2", "Galactic-Shrine.Tests");
		}

		using GsPFacade Lecteur = new();
		Lecteur.Ouvrir(CheminPaquet);

		Assert.True(Lecteur.ContientManifeste());
		Assert.Equal(Contenu, Lecteur.LireTexte("Config/README.txt", EncodageUtf8SansBom));

		ManifesteGsP Manifeste = Lecteur.LireManifeste();
		Assert.Equal("Package.Manifest.V2", Manifeste.Nom);
		Assert.Equal("1.2.0", Manifeste.Version);
		Assert.Equal("Plugin", Manifeste.Type);
	}

	private static (string CheminSource, string CheminPaquet, string Contenu) CreerFichierSource(string Scenario) {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPManifesteOptionnelTests", Guid.NewGuid().ToString("N"));
		var CheminSource = Path.Combine(Racine, "README.txt");
		var CheminPaquet = Path.Combine(Racine, $"Package.Manifest.{Scenario}.GsP");
		Directory.CreateDirectory(Racine);

		string Contenu = $"Galactic-Shrine Manifest Optionnel - {Scenario}";
		File.WriteAllText(CheminSource, Contenu, EncodageUtf8SansBom);
		return (CheminSource, CheminPaquet, Contenu);
	}
}
