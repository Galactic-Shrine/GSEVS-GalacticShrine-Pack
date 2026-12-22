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
using System.Linq;
using System.Text;

using GalacticShrine.Enumeration.Compression;
using GalacticShrine.Enumeration.GsP;
using GalacticShrine.Enumeration.Securite;
using GalacticShrine.Exceptions.GsP;
using GalacticShrine.Stockage.GsP;

using GsPFacade = GalacticShrine.GsP.GsP;

namespace GalacticShrine.Tests.GsP;

public sealed class GsPSignatureGlobaleTests {

	private static readonly UTF8Encoding EncodageUtf8SansBom = new(encoderShouldEmitUTF8Identifier: false);

	[Fact(DisplayName = "GsP | Signature Globale | Liste Les Modes Et Algorithmes Officiels")]
	public void SignatureGlobale_ListeLesModesEtAlgorithmesOfficiels() {

		Assert.Equal(SignatureGlobaleMode.Hash, SignatureGlobaleOfficielleGsP.ModeParDefaut);
		Assert.Equal(Hachage.SHA256, SignatureGlobaleOfficielleGsP.AlgorithmeParDefaut);
		Assert.Contains(SignatureGlobaleMode.Aucune, SignatureGlobaleOfficielleGsP.ModesSupportes);
		Assert.Contains(SignatureGlobaleMode.Hash, SignatureGlobaleOfficielleGsP.ModesSupportes);
		Assert.Contains(SignatureGlobaleMode.Hmac, SignatureGlobaleOfficielleGsP.ModesSupportes);
		Assert.Contains(Hachage.SHA256, SignatureGlobaleOfficielleGsP.AlgorithmesSupportes);
		Assert.Equal(32, SignatureGlobaleOfficielleGsP.ObtenirLongueurSignature(Hachage.SHA256));
		Assert.Equal("SHA256", SignatureGlobaleOfficielleGsP.ObtenirNom(SignatureGlobaleMode.Hash, Hachage.SHA256));
		Assert.Equal("HMAC-SHA256", SignatureGlobaleOfficielleGsP.ObtenirNom(SignatureGlobaleMode.Hmac, Hachage.SHA256));
	}

	[Fact(DisplayName = "GsP | Signature Globale | Refuse Les Modes Et Algorithmes Non Supportes")]
	public void SignatureGlobale_RefuseLesModesEtAlgorithmesNonSupportes() {

		Assert.Throws<GspNonSupportesException>(() => SignatureGlobaleOfficielleGsP.ValiderMode((SignatureGlobaleMode)250));
		Assert.Throws<GspNonSupportesException>(() => SignatureGlobaleOfficielleGsP.ValiderAlgorithme((Hachage)250));
		Assert.Throws<GspArgumentException>(() => SignatureGlobaleOfficielleGsP.ValiderConfiguration(SignatureGlobaleMode.Hmac, Hachage.SHA256, []));
	}

	[Fact(DisplayName = "GsP | Signature Globale | Parametres Exposent Les Metadonnees Officielles")]
	public void SignatureGlobale_ParametresExposentLesMetadonneesOfficielles() {

		using GsPFacade GsP = new(GsPFacade.CreerParametresAvecSignatureGlobaleHash(Hachage.SHA384));

		Assert.True(GsP.Parametres.SignatureGlobale.EstActive);
		Assert.True(GsP.Parametres.SignatureGlobale.EstSupportee);
		Assert.Equal(SignatureGlobaleMode.Hash, GsP.Parametres.SignatureGlobale.Mode);
		Assert.Equal(Hachage.SHA384, GsP.Parametres.SignatureGlobale.Algorithme);
		Assert.Equal("SHA384", GsP.Parametres.SignatureGlobale.Nom);
		Assert.Equal(48, GsP.Parametres.SignatureGlobale.Longueur);
		Assert.Contains(Hachage.SHA384, GsP.Parametres.SignatureGlobale.AlgorithmesSupportes);
	}

	[Fact(DisplayName = "GsP | Signature Globale | Cree Ouvre Et Lit Avec Hash")]
	public void SignatureGlobale_CreeOuvreEtLitAvecHash() {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPSignatureGlobaleTests", Guid.NewGuid().ToString("N"));
		var CheminSource = Path.Combine(Racine, "README.txt");
		var CheminPaquet = Path.Combine(Racine, "Package.Hash.GsP");
		Directory.CreateDirectory(Racine);
		File.WriteAllText(CheminSource, "Signature globale hash", EncodageUtf8SansBom);

		using(GsPFacade Createur = new(GsPFacade.CreerParametresAvecSignatureGlobaleHash())) {
			Createur
				.AjouterFichier(CheminSource)
				.Enregistrer(CheminPaquet, "Package.Signature.Hash", "Galactic-Shrine.Tests");
		}

		using GsPFacade Lecteur = new(GsPFacade.CreerParametresAvecSignatureGlobaleHash());
		Lecteur.Ouvrir(CheminPaquet);
		Assert.Equal("Signature globale hash", Lecteur.LireTexte("README.txt", EncodageUtf8SansBom));
	}

	[Fact(DisplayName = "GsP | Signature Globale | Refuse Un Paquet Modifie Avec Hash")]
	public void SignatureGlobale_RefuseUnPaquetModifieAvecHash() {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPSignatureGlobaleTests", Guid.NewGuid().ToString("N"));
		var CheminSource = Path.Combine(Racine, "README.txt");
		var CheminPaquet = Path.Combine(Racine, "Package.Hash.Alteration.GsP");
		Directory.CreateDirectory(Racine);
		File.WriteAllText(CheminSource, string.Concat(Enumerable.Repeat("Signature globale alteration\n", 256)), EncodageUtf8SansBom);

		using(GsPFacade Createur = new(GsPFacade.CreerParametresAvecSignatureGlobaleHash())) {
			Createur
				.AjouterFichier(CheminSource)
				.Enregistrer(CheminPaquet, "Package.Signature.Alteration", "Galactic-Shrine.Tests");
		}

		AltererDernierOctet(CheminPaquet);

		using GsPFacade Lecteur = new(GsPFacade.CreerParametresAvecSignatureGlobaleHash());
		Assert.Throws<GspValidationException>(() => Lecteur.Ouvrir(CheminPaquet));
	}

	[Fact(DisplayName = "GsP | Signature Globale | Hmac Refuse Une Cle Incorrecte")]
	public void SignatureGlobale_HmacRefuseUneCleIncorrecte() {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPSignatureGlobaleTests", Guid.NewGuid().ToString("N"));
		var CheminSource = Path.Combine(Racine, "README.txt");
		var CheminPaquet = Path.Combine(Racine, "Package.Hmac.GsP");
		byte[] CleCreation = EncodageUtf8SansBom.GetBytes("Cle-Creation-GsP");
		byte[] CleLectureIncorrecte = EncodageUtf8SansBom.GetBytes("Cle-Lecture-Incorrecte-GsP");
		Directory.CreateDirectory(Racine);
		File.WriteAllText(CheminSource, "Signature globale HMAC", EncodageUtf8SansBom);

		using(GsPFacade Createur = new(GsPFacade.CreerParametresAvecSignatureGlobaleHmac(CleCreation))) {
			Createur
				.AjouterFichier(CheminSource)
				.Enregistrer(CheminPaquet, "Package.Signature.Hmac", "Galactic-Shrine.Tests");
		}

		using GsPFacade Lecteur = new(GsPFacade.CreerParametresAvecSignatureGlobaleHmac(CleLectureIncorrecte));
		Assert.Throws<GspValidationException>(() => Lecteur.Ouvrir(CheminPaquet));
	}

	private static void AltererDernierOctet(string CheminPaquet) {

		using FileStream Flux = new(CheminPaquet, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
		Flux.Position = Flux.Length - 1;
		int Valeur = Flux.ReadByte();
		Flux.Position = Flux.Length - 1;
		Flux.WriteByte((byte)(Valeur ^ 0x01));
	}
}
