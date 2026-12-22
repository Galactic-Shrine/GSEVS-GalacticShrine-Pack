/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 **/

using System;
using System.IO;
using System.Text;
using GalacticShrine.GsP.Configuration;
using GalacticShrine.GsP;
using GalacticShrine.Enumeration.Compression;
using GalacticShrine.Enumeration.GsP;
using GalacticShrine.Enumeration.Securite;
using GalacticShrine.Exceptions.GsP;
using GalacticShrine.Stockage.GsP;

namespace GalacticShrine.Tests.GsP;

public sealed class ArchiveGsPIntegrationTests {

	private static readonly UTF8Encoding EncodageUtf8SansBom = new(encoderShouldEmitUTF8Identifier: false);

	[Fact(DisplayName = "GsP | Ancienne Base | Cree Ouvre Et Lit Un Fichier V1")]
	public void AncienneBase_CreeOuvreEtLitUnFichierV1() {
		var Racine = Path.Combine(Path.GetTempPath(), "ArchiveGsPIntegrationTests", Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(Racine);

		var CheminSource = Path.Combine(Racine, "README.txt");
		var CheminPaquet = Path.Combine(Racine, "Package.GsP");
		File.WriteAllText(CheminSource, "Galactic-Shrine", EncodageUtf8SansBom);

		var ParametresCreation = CreerParametres(VersionPack.V1);

		using(var Archive = new ArchiveGsP(ParametresCreation)) {
			Archive.Ajouter(new FichierReference(CheminSource), "README.txt");
			Archive.Creer(new FichierReference(CheminPaquet), "Package.Test", "Galactic-Shrine.Tests");
		}

		Assert.True(File.Exists(CheminPaquet));
		VerifierSignature(CheminPaquet, ConstantesGsP.ConstruireEnteteFormat(VersionPack.V1));

		var ParametresLecture = CreerParametres(VersionPack.Inconnue);

		using var Lecteur = new ArchiveGsP(ParametresLecture);
		Lecteur.Ouvrir(new FichierReference(CheminPaquet));

		var Entrees = Lecteur.Lister();
		Assert.Single(Entrees);
		Assert.Equal("README.txt", Entrees[0].NomInterne);

		var Donnees = Lecteur.Lire("README.txt");
		Assert.Equal("Galactic-Shrine", EncodageUtf8SansBom.GetString(Donnees));
	}

	[Fact(DisplayName = "GsP | Ancienne Base | Cree Une Signature Officielle V2")]
	public void AncienneBase_CreeUneSignatureOfficielleV2() {
		var Racine = Path.Combine(Path.GetTempPath(), "ArchiveGsPIntegrationTests", Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(Racine);

		var CheminSource = Path.Combine(Racine, "README.txt");
		var CheminPaquet = Path.Combine(Racine, "PackageV2.GsP");
		File.WriteAllText(CheminSource, "Galactic-Shrine V2", EncodageUtf8SansBom);

		var ParametresCreation = CreerParametres(VersionPack.V2);

		using(var Archive = new ArchiveGsP(ParametresCreation)) {
			Archive.Ajouter(new FichierReference(CheminSource), "Docs/README.txt");
			Archive.Creer(new FichierReference(CheminPaquet), "Package.Test.V2", "Galactic-Shrine.Tests");
		}

		Assert.True(File.Exists(CheminPaquet));
		VerifierSignature(CheminPaquet, ConstantesGsP.ConstruireEnteteFormat(VersionPack.V2));

		var ParametresLecture = CreerParametres(VersionPack.Inconnue);

		using var Lecteur = new ArchiveGsP(ParametresLecture);
		Lecteur.Ouvrir(new FichierReference(CheminPaquet));

		var Entrees = Lecteur.Lister();
		Assert.Single(Entrees);
		Assert.Equal("Docs/README.txt", Entrees[0].NomInterne);

		var Donnees = Lecteur.Lire("Docs/README.txt");
		Assert.Equal("Galactic-Shrine V2", EncodageUtf8SansBom.GetString(Donnees));
	}

	[Fact(DisplayName = "GsP | Constantes Officielles | Construit Les Signatures Versionnees")]
	public void ConstantesOfficielles_ConstruitLesSignaturesVersionnees() {

		Assert.Equal("GSP", ConstantesGsP.Signature);
		Assert.Equal(":", ConstantesGsP.SeparateurVersion);
		Assert.Equal("GSP:1", ConstantesGsP.ConstruireEnteteFormat(VersionPack.V1));
		Assert.Equal("GSP:2", ConstantesGsP.ConstruireEnteteFormat(VersionPack.V2));
		Assert.True(ConstantesGsP.EstVersionSupportee(VersionPack.V1));
		Assert.True(ConstantesGsP.EstVersionSupportee(VersionPack.V2));
	}

	[Fact(DisplayName = "GsP | EnTete | Refuse Une Version Incoherente Entre Signature Et Header")]
	public void EnTete_RefuseUneVersionIncoherenteEntreSignatureEtHeader() {

		var Racine = Path.Combine(Path.GetTempPath(), "ArchiveGsPIntegrationTests", Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(Racine);

		var CheminSource = Path.Combine(Racine, "README.txt");
		var CheminPaquet = Path.Combine(Racine, "PackageIncoherent.GsP");
		File.WriteAllText(CheminSource, "Galactic-Shrine", EncodageUtf8SansBom);

		using(var Archive = new ArchiveGsP(CreerParametres(VersionPack.V1))) {
			Archive.Ajouter(new FichierReference(CheminSource), "README.txt");
			Archive.Creer(new FichierReference(CheminPaquet), "Package.Test", "Galactic-Shrine.Tests");
		}

		using(FileStream Flux = new(CheminPaquet, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) {
			Flux.Position = ConstantesGsP.PrefixeSignature.Length;
			Flux.WriteByte((byte)'2');
		}

		using var Lecteur = new ArchiveGsP(CreerParametres(VersionPack.Inconnue));
		Assert.Throws<GspFormatException>(() => Lecteur.Ouvrir(new FichierReference(CheminPaquet)));
	}

	private static Parametres CreerParametres(VersionPack Version) {
		return new Parametres {
			Version = Version,
			TypeDeCryptage = CryptageType.Aucun,
			ModeDeCompression = Algorithmes.Aucun,
			AlgorithmeHachage = Hachage.SHA256
		};
	}

	private static void VerifierSignature(string CheminPaquet, string SignatureAttendue) {
		var OctetsSignatureAttendue = Encoding.ASCII.GetBytes(SignatureAttendue);
		var Signature = File.ReadAllBytes(CheminPaquet)[..OctetsSignatureAttendue.Length];
		Assert.Equal(OctetsSignatureAttendue, Signature);
	}
}
