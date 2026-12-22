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
using GalacticShrine.Enumeration.Compression;
using GalacticShrine.Enumeration.GsP;
using GalacticShrine.Enumeration.Securite;
using GalacticShrine.Interface.GsP;

using Journalisations = global::GalacticShrine.Enumeration.Journalisations;
using GsPFacade = GalacticShrine.GsP.GsP;
using JournalisationFichier = global::GalacticShrine.GsP.Journalisation;

namespace GalacticShrine.Tests.GsP;

public sealed class GsPParametresOfficielsTests {

	private sealed class JournalTest : JournalInterface {
		public void Message(Journalisations Niveau, string Message, string TypePersonnalise = null, string SousNiveau = null) { }
		public void Autre(string Message) { }
		public void Avertissement(string Message) { }
		public void Info(string Message) { }
		public void Erreur(string Message) { }
		public void Succes(string Message) { }
		public void Personnalise(string TypePersonnalise, string Message) { }
		public void Avertissement(string SousNiveau, string Message) { }
		public void Info(string SousNiveau, string Message) { }
		public void Erreur(string SousNiveau, string Message) { }
		public void Succes(string SousNiveau, string Message) { }
		public void Personnalise(string TypePersonnalise, string SousNiveau, string Message) { }
	}

	private static readonly UTF8Encoding EncodageUtf8SansBom = new(encoderShouldEmitUTF8Identifier: false);

	[Fact(DisplayName = "GsP | Parametres Officiels | Synchronise Compression Cryptage Hachage Signature Et Chemins")]
	public void ParametresOfficiels_SynchroniseCompressionCryptageHachageSignatureEtChemins() {

		Parametres Parametres = new();

		Parametres.Compression.EstActive = false;
		Assert.Equal(Algorithmes.Aucun, Parametres.ModeDeCompression);

		Parametres.Compression.EstActive = true;
		Assert.Equal(Algorithmes.GZip, Parametres.ModeDeCompression);

		Parametres.Compression.Algorithme = Algorithmes.Brotli;
		Assert.Equal(Algorithmes.Brotli, Parametres.ModeDeCompression);

		Parametres.Compression.ModeExecution = ModeExecution.MultiThread;
		Assert.Equal(ModeExecution.MultiThread, Parametres.ModeExecution);

		Parametres.Cryptage.EstActif = false;
		Assert.Equal(CryptageType.Aucun, Parametres.TypeDeCryptage);

		Parametres.Cryptage.EstActif = true;
		Assert.Equal(CryptageType.CleApi, Parametres.TypeDeCryptage);

		Parametres.Version = VersionPack.V2;
		Parametres.Cryptage.Type = CryptageType.MotDePasse;
		Parametres.Cryptage.Mode = CryptageMode.AesCbc;
		Parametres.Cryptage.MotDePasse = "Mot-De-Passe";
		Assert.Equal(VersionPack.V2, Parametres.Version);
		Assert.Equal(CryptageType.MotDePasse, Parametres.TypeDeCryptage);
		Assert.Equal(CryptageMode.AesCbc, Parametres.ModeDeCryptage);
		Assert.Equal("Mot-De-Passe", Parametres.MotDePasse);

		Parametres.Hachage.Algorithme = Hachage.SHA512;
		Assert.Equal(Hachage.SHA512, Parametres.AlgorithmeHachage);

		Parametres.SignatureGlobale.EstActive = true;
		Assert.True(Parametres.ActiverSignatureGlobale);
		Assert.Equal(SignatureGlobaleMode.Hash, Parametres.ModeSignatureGlobale);

		Parametres.SignatureGlobale.Mode = SignatureGlobaleMode.Hmac;
		Assert.True(Parametres.ActiverSignatureGlobale);
		Assert.Equal(SignatureGlobaleMode.Hmac, Parametres.ModeSignatureGlobale);

		Parametres.SignatureGlobale.EstActive = false;
		Assert.False(Parametres.ActiverSignatureGlobale);
		Assert.Equal(SignatureGlobaleMode.Aucune, Parametres.ModeSignatureGlobale);

		DossierReference Sortie = new(Path.Combine(Path.GetTempPath(), "GsPParametresOfficielsTests", Guid.NewGuid().ToString("N")));
		Parametres.Chemins.Sortie = Sortie;
		Assert.Same(Sortie, Parametres.CheminDeSortie);
	}

	[Fact(DisplayName = "GsP | API Publique | Utilise Les Parametres Officiels Structures")]
	public void ApiPublique_UtiliseLesParametresOfficielsStructures() {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPParametresOfficielsTests", Guid.NewGuid().ToString("N"));
		var Source = Path.Combine(Racine, "Source");
		var DossierDocs = Path.Combine(Source, "Docs");
		var CheminSource = Path.Combine(DossierDocs, "README.txt");
		var CheminPaquet = Path.Combine(Racine, "PackageV2.GsP");

		Directory.CreateDirectory(DossierDocs);
		File.WriteAllText(CheminSource, "Parametres Officiels", EncodageUtf8SansBom);

		using(GsPFacade Createur = new()) {
			Createur.Parametres.Version = VersionPack.V2;
			Createur.Parametres.Cryptage.EstActif = false;
			Createur.Parametres.Compression.EstActive = false;
			Createur.Parametres.Hachage.Algorithme = Hachage.SHA256;

			Createur
				.AjouterDossier(Source)
				.Enregistrer(CheminPaquet, "Package.Parametres.V2", "Galactic-Shrine.Tests");
		}

		using GsPFacade Lecteur = new();
		Lecteur.Ouvrir(CheminPaquet);

		Assert.Equal(VersionPack.V2, Lecteur.Parametres.Version);
		Assert.Equal("Parametres Officiels", Lecteur.LireTexte("Docs/README.txt", EncodageUtf8SansBom));
	}

	[Fact(DisplayName = "GsP | Parametres Officiels | Journalisation Peut Etre Activee Via Parametres")]
	public void ParametresOfficiels_JournalisationPeutEtreActiveeViaParametres() {

		Parametres Parametres = GsPFacade.CreerParametresParDefaut();
		Parametres.Journalisation.EstActive = true;
		Parametres.Journalisation.Journal = new JournalTest();

		using GsPFacade GsP = new(Parametres);

		Assert.True(GsP.Parametres.Journalisation.EstActive);
		Assert.True(GsP.Parametres.Journalisation.EstConfigure);
		Assert.NotNull(GsP.Archive);
	}
	[Fact(DisplayName = "GsP | Journalisation Officielle | Utilise Le Fournisseur Apres Configuration Tardive")]
	public void JournalisationOfficielle_UtiliseLeFournisseurApresConfigurationTardive() {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPJournalisationOfficielleTests", Guid.NewGuid().ToString("N"));
		var DossierSource = Path.Combine(Racine, "Source");
		var DossierLog = Path.Combine(Racine, "Logs");
		var CheminSource = Path.Combine(DossierSource, "README.txt");
		var CheminPaquet = Path.Combine(Racine, "Package.GsP");
		Directory.CreateDirectory(DossierSource);
		Directory.CreateDirectory(DossierLog);
		File.WriteAllText(CheminSource, "Journalisation officielle", EncodageUtf8SansBom);

		using(GsPFacade GsP = new()) {
			GsP.Parametres.Journalisation.EstActive = true;
			GsP.Parametres.Journalisation.Fournisseur = new JournalisationFichier(DossierLog, "gsp", false);
			GsP.Parametres.Compression.EstActive = false;

			GsP
				.AjouterFichier(CheminSource)
				.Enregistrer(CheminPaquet, "Package.Journalisation", "Galactic-Shrine.Tests");
		}

		string CheminJournal = Path.Combine(DossierLog, "gsp.log");
		Assert.True(File.Exists(CheminJournal));
		Assert.Contains("GSP", File.ReadAllText(CheminJournal, EncodageUtf8SansBom), StringComparison.OrdinalIgnoreCase);
	}

}
