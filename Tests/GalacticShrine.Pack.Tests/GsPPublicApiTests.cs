/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 **/

using System;
using System.IO;
using System.Text;

using GalacticShrine.Enumeration.Compression;
using GalacticShrine.Enumeration.GsP;
using GalacticShrine.Enumeration.Securite;

using GsPFacade = GalacticShrine.GsP.GsP;

namespace GalacticShrine.Tests.GsP;

public sealed class GsPPublicApiTests {

	private static readonly UTF8Encoding EncodageUtf8SansBom = new(encoderShouldEmitUTF8Identifier: false);

	[Fact(DisplayName = "GsP | API Publique | Cree Ouvre Lit Et Extrait Un Package V1")]
	public void ApiPublique_CreeOuvreLitEtExtraitUnPackageV1() {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPPublicApiTests", Guid.NewGuid().ToString("N"));
		var Source = Path.Combine(Racine, "README.txt");
		var CheminPaquet = Path.Combine(Racine, "Package.GsP");
		var Sortie = Path.Combine(Racine, "Sortie");

		Directory.CreateDirectory(Racine);
		File.WriteAllText(Source, "Galactic-Shrine", EncodageUtf8SansBom);

		using(GsPFacade Createur = new()) {
			Createur
				.AjouterFichier(Source)
				.Enregistrer(CheminPaquet);
		}

		Assert.True(File.Exists(CheminPaquet));

		using GsPFacade Lecteur = new();
		Lecteur.Ouvrir(CheminPaquet);

		Assert.Equal(VersionPack.V1, Lecteur.Parametres.Version);
		Assert.Single(Lecteur.Lister());
		Assert.Equal("Galactic-Shrine", Lecteur.LireTexte("README.txt", EncodageUtf8SansBom));

		Lecteur.ExtraireVers(Sortie);
		Assert.Equal("Galactic-Shrine", File.ReadAllText(Path.Combine(Sortie, "README.txt"), EncodageUtf8SansBom));
	}

	[Fact(DisplayName = "GsP | API Publique | Respecte Les Parametres V2 Et Les Chemins Hierarchiques")]
	public void ApiPublique_RespecteLesParametresV2EtLesCheminsHierarchiques() {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPPublicApiTests", Guid.NewGuid().ToString("N"));
		var Source = Path.Combine(Racine, "Source");
		var DossierDocs = Path.Combine(Source, "Docs");
		var CheminSource = Path.Combine(DossierDocs, "README.txt");
		var CheminPaquet = Path.Combine(Racine, "PackageV2.GsP");
		var Sortie = Path.Combine(Racine, "Sortie");

		Directory.CreateDirectory(DossierDocs);
		File.WriteAllText(CheminSource, "Galactic-Shrine V2", EncodageUtf8SansBom);

		using(GsPFacade Createur = new()) {
			Createur.Parametres.Version = VersionPack.V2;
			Createur.Parametres.TypeDeCryptage = CryptageType.Aucun;
			Createur.Parametres.ModeDeCompression = Algorithmes.Aucun;
			Createur.Parametres.AlgorithmeHachage = Hachage.SHA256;

			Createur
				.AjouterDossier(Source)
				.Enregistrer(CheminPaquet, "Package.Test.V2", "Galactic-Shrine.Tests");
		}

		using GsPFacade Lecteur = new();
		Lecteur.Ouvrir(CheminPaquet);

		Assert.Equal(VersionPack.V2, Lecteur.Parametres.Version);
		Assert.Single(Lecteur.Lister());
		Assert.Equal("Galactic-Shrine V2", Lecteur.LireTexte("Docs/README.txt", EncodageUtf8SansBom));

		Lecteur.ExtraireVers(Sortie);
		Assert.Equal("Galactic-Shrine V2", File.ReadAllText(Path.Combine(Sortie, "Docs", "README.txt"), EncodageUtf8SansBom));
	}

	[Fact(DisplayName = "GsP | API Publique | Reinitialise Archive Apres Changement De Parametres")]
	public void ApiPublique_ReinitialiseArchiveApresChangementDeParametres() {

		using GsPFacade GsP = new();

		GsP.Parametres.Version = VersionPack.V2;
		GsP.ReinitialiserArchive();

		Assert.Equal(VersionPack.V2, GsP.Parametres.Version);
		Assert.NotNull(GsP.Archive);
	}
}
