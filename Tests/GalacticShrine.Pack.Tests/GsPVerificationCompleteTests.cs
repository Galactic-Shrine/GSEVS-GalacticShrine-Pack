/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 **/

using System;
using System.IO;
using System.Linq;
using System.Text;

using GalacticShrine.Enumeration.Compression;
using GalacticShrine.Enumeration.Securite;
using GalacticShrine.Stockage.GsP;

using GsPFacade = GalacticShrine.GsP.GsP;

namespace GalacticShrine.Tests.GsP;

public sealed class GsPVerificationCompleteTests {

	private static readonly UTF8Encoding EncodageUtf8SansBom = new(encoderShouldEmitUTF8Identifier: false);

	[Fact(DisplayName = "GsP | Verification Complete | Valide Un Paquet Simple")]
	public void VerificationComplete_ValideUnPaquetSimple() {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPVerificationCompleteTests", Guid.NewGuid().ToString("N"));
		var CheminSource = Path.Combine(Racine, "README.txt");
		var CheminPaquet = Path.Combine(Racine, "Package.Valide.GsP");
		Directory.CreateDirectory(Racine);
		File.WriteAllText(CheminSource, "Verification complete", EncodageUtf8SansBom);

		using(GsPFacade Createur = new()) {
			Createur
				.AjouterFichier(CheminSource)
				.Enregistrer(CheminPaquet, "Package.Verification.Valide", "Galactic-Shrine.Tests");
		}

		ResultatVerificationGsP Resultat = GsPFacade.Verifier(CheminPaquet);

		Assert.True(Resultat.EstValide);
		Assert.Empty(Resultat.Anomalies);
		Assert.Equal(1, Resultat.NombreEntrees);
	}

	[Fact(DisplayName = "GsP | Verification Complete | Retourne Une Anomalie Pour Paquet Introuvable")]
	public void VerificationComplete_RetourneUneAnomaliePourPaquetIntrouvable() {

		var CheminPaquet = Path.Combine(Path.GetTempPath(), "GsPVerificationCompleteTests", Guid.NewGuid().ToString("N"), "Introuvable.GsP");

		ResultatVerificationGsP Resultat = GsPFacade.Verifier(CheminPaquet);

		Assert.False(Resultat.EstValide);
		Assert.Contains(Resultat.Anomalies, Anomalie => Anomalie.Type == TypeAnomalieGsP.PaquetIntrouvable);
	}

	[Fact(DisplayName = "GsP | Verification Complete | Refuse Une Extension Non Officielle")]
	public void VerificationComplete_RefuseUneExtensionNonOfficielle() {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPVerificationCompleteTests", Guid.NewGuid().ToString("N"));
		var CheminPaquet = Path.Combine(Racine, "Package.zip");
		Directory.CreateDirectory(Racine);
		File.WriteAllText(CheminPaquet, "faux paquet", EncodageUtf8SansBom);

		ResultatVerificationGsP Resultat = GsPFacade.Verifier(CheminPaquet);

		Assert.False(Resultat.EstValide);
		Assert.Contains(Resultat.Anomalies, Anomalie => Anomalie.Type == TypeAnomalieGsP.CheminPaquet);
	}

	[Fact(DisplayName = "GsP | Verification Complete | Detecte Un Paquet Modifie Avec Signature Globale")]
	public void VerificationComplete_DetecteUnPaquetModifieAvecSignatureGlobale() {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPVerificationCompleteTests", Guid.NewGuid().ToString("N"));
		var CheminSource = Path.Combine(Racine, "README.txt");
		var CheminPaquet = Path.Combine(Racine, "Package.Signature.Alteree.GsP");
		Directory.CreateDirectory(Racine);
		File.WriteAllText(CheminSource, string.Concat(Enumerable.Repeat("Verification signature globale\n", 128)), EncodageUtf8SansBom);

		using(GsPFacade Createur = new(GsPFacade.CreerParametresAvecSignatureGlobaleHash())) {
			Createur
				.AjouterFichier(CheminSource)
				.Enregistrer(CheminPaquet, "Package.Verification.Signature", "Galactic-Shrine.Tests");
		}

		AltererDernierOctet(CheminPaquet);

		ResultatVerificationGsP Resultat = GsPFacade.Verifier(CheminPaquet, GsPFacade.CreerParametresAvecSignatureGlobaleHash());

		Assert.False(Resultat.EstValide);
		Assert.Contains(Resultat.Anomalies, Anomalie => Anomalie.Type == TypeAnomalieGsP.SignatureGlobale);
	}

	[Fact(DisplayName = "GsP | Verification Complete | Hmac Incorrect Retourne Une Anomalie")]
	public void VerificationComplete_HmacIncorrectRetourneUneAnomalie() {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPVerificationCompleteTests", Guid.NewGuid().ToString("N"));
		var CheminSource = Path.Combine(Racine, "README.txt");
		var CheminPaquet = Path.Combine(Racine, "Package.Hmac.GsP");
		byte[] CleCreation = EncodageUtf8SansBom.GetBytes("Cle-Creation-GsP");
		byte[] CleLectureIncorrecte = EncodageUtf8SansBom.GetBytes("Cle-Incorrecte-GsP");
		Directory.CreateDirectory(Racine);
		File.WriteAllText(CheminSource, "Verification HMAC", EncodageUtf8SansBom);

		using(GsPFacade Createur = new(GsPFacade.CreerParametresAvecSignatureGlobaleHmac(CleCreation, Hachage.SHA256))) {
			Createur
				.AjouterFichier(CheminSource)
				.Enregistrer(CheminPaquet, "Package.Verification.Hmac", "Galactic-Shrine.Tests");
		}

		ResultatVerificationGsP Resultat = GsPFacade.Verifier(CheminPaquet, GsPFacade.CreerParametresAvecSignatureGlobaleHmac(CleLectureIncorrecte, Hachage.SHA256));

		Assert.False(Resultat.EstValide);
		Assert.Contains(Resultat.Anomalies, Anomalie => Anomalie.Type == TypeAnomalieGsP.SignatureGlobale);
	}

	private static void AltererDernierOctet(string CheminPaquet) {

		using FileStream Flux = new(CheminPaquet, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
		Flux.Position = Flux.Length - 1;
		int Valeur = Flux.ReadByte();
		Flux.Position = Flux.Length - 1;
		Flux.WriteByte((byte)(Valeur ^ 0x01));
	}
}
