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
using GalacticShrine.Enumeration.Securite;
using GalacticShrine.Exceptions.GsP;
using GalacticShrine.Stockage.GsP;

using GsPFacade = GalacticShrine.GsP.GsP;

namespace GalacticShrine.Tests.GsP;

public sealed class GsPCryptageOfficielTests {

	private static readonly UTF8Encoding EncodageUtf8SansBom = new(encoderShouldEmitUTF8Identifier: false);
	private const string CleApiValide = "12345678901234567890123456789012";
	private const string CleApiIncorrecte = "abcdefghijklmnopqrstuvwxzy123456";
	private const string MotDePasseValide = "Mot-De-Passe-GsP-Officiel";
	private const string MotDePasseIncorrect = "Mot-De-Passe-Incorrect";

	[Fact(DisplayName = "GsP | Cryptage Officiel | Liste Les Configurations Officielles")]
	public void CryptageOfficiel_ListeLesConfigurationsOfficielles() {

		Assert.Equal(CryptageType.Aucun, CryptageOfficielGsP.TypeParDefaut);
		Assert.Equal(CryptageMode.AesGcm, CryptageOfficielGsP.ModeParDefaut);
		Assert.Contains(CryptageOfficielGsP.ConfigurationsSupportees, Information => Information.Type == CryptageType.Aucun && Information.VersionMinimale == VersionPack.V1);
		Assert.Contains(CryptageOfficielGsP.ConfigurationsSupportees, Information => Information.Type == CryptageType.CleApi && Information.Mode == CryptageMode.AesGcm && Information.VersionMinimale == VersionPack.V1);
		Assert.Contains(CryptageOfficielGsP.ConfigurationsSupportees, Information => Information.Type == CryptageType.MotDePasse && Information.Mode == CryptageMode.AesGcm && Information.VersionMinimale == VersionPack.V2);
		Assert.Contains(CryptageOfficielGsP.ConfigurationsSupportees, Information => Information.Type == CryptageType.Combine && Information.Mode == CryptageMode.AesGcm && Information.VersionMinimale == VersionPack.V2);
		Assert.Contains(CryptageMode.AesGcm, CryptageOfficielGsP.ModesAesSupportes);
		Assert.Contains(CryptageMode.AesCbc, CryptageOfficielGsP.ModesAesSupportes);
		Assert.Contains(CryptageMode.AesCfb, CryptageOfficielGsP.ModesAesSupportes);
		Assert.Contains(CryptageMode.AesCcm, CryptageOfficielGsP.ModesAesSupportes);
	}

	[Fact(DisplayName = "GsP | Cryptage Officiel | Refuse Les Configurations Non Supportees")]
	public void CryptageOfficiel_RefuseLesConfigurationsNonSupportees() {

		Assert.Throws<GspNonSupportesException>(() => CryptageOfficielGsP.ValiderType(VersionPack.V1, CryptageType.MotDePasse));
		Assert.Throws<GspNonSupportesException>(() => CryptageOfficielGsP.ValiderMode(CryptageType.CleApi, CryptageMode.Aucun));
		Assert.Throws<GspNonSupportesException>(() => CryptageOfficielGsP.ValiderType(VersionPack.V2, (CryptageType)250));
		Assert.Throws<GspArgumentException>(() => CryptageOfficielGsP.ValiderConfiguration(VersionPack.V1, CryptageType.CleApi, CryptageMode.AesGcm, []));
		Assert.Throws<GspArgumentException>(() => CryptageOfficielGsP.ValiderConfiguration(VersionPack.V2, CryptageType.MotDePasse, CryptageMode.AesGcm, null, string.Empty));
	}

	[Fact(DisplayName = "GsP | Cryptage Officiel | Parametres Exposent Les Metadonnees Officielles")]
	public void CryptageOfficiel_ParametresExposentLesMetadonneesOfficielles() {

		using GsPFacade GsP = new(GsPFacade.CreerParametresAvecCryptageMotDePasse(MotDePasseValide, CryptageMode.AesGcm));

		Assert.True(GsP.Parametres.Cryptage.EstActif);
		Assert.True(GsP.Parametres.Cryptage.EstSupporte);
		Assert.Equal(VersionPack.V2, GsP.Parametres.Version);
		Assert.Equal(CryptageType.MotDePasse, GsP.Parametres.Cryptage.Type);
		Assert.Equal(CryptageMode.AesGcm, GsP.Parametres.Cryptage.Mode);
		Assert.Equal("MotDePasse AES-GCM", GsP.Parametres.Cryptage.Nom);
		Assert.Contains(GsP.Parametres.Cryptage.ConfigurationsSupportees, Information => Information.Type == CryptageType.MotDePasse);
	}

	[Fact(DisplayName = "GsP | Cryptage Officiel | Cree Ouvre Et Lit Avec CleApi")]
	public void CryptageOfficiel_CreeOuvreEtLitAvecCleApi() {

		var (CheminSource, CheminPaquet, Contenu) = CreerFichierSource("CleApi");

		using(GsPFacade Createur = new(GsPFacade.CreerParametresAvecCryptageCleApi(CleApiValide))) {
			Createur
				.AjouterFichier(CheminSource)
				.Enregistrer(CheminPaquet, "Package.Cryptage.CleApi", "Galactic-Shrine.Tests");
		}

		using GsPFacade Lecteur = new(GsPFacade.CreerParametresAvecCryptageCleApi(CleApiValide));
		Lecteur.Ouvrir(CheminPaquet);
		Assert.Equal(Contenu, Lecteur.LireTexte("README.txt", EncodageUtf8SansBom));
	}

	[Fact(DisplayName = "GsP | Cryptage Officiel | CleApi Refuse Une Cle Incorrecte")]
	public void CryptageOfficiel_CleApiRefuseUneCleIncorrecte() {

		var (CheminSource, CheminPaquet, _) = CreerFichierSource("CleApi-Incorrecte");

		using(GsPFacade Createur = new(GsPFacade.CreerParametresAvecCryptageCleApi(CleApiValide))) {
			Createur
				.AjouterFichier(CheminSource)
				.Enregistrer(CheminPaquet, "Package.Cryptage.CleApi.Incorrecte", "Galactic-Shrine.Tests");
		}

		using GsPFacade Lecteur = new(GsPFacade.CreerParametresAvecCryptageCleApi(CleApiIncorrecte));
		Lecteur.Ouvrir(CheminPaquet);
		Assert.Throws<GspValidationException>(() => Lecteur.LireTexte("README.txt", EncodageUtf8SansBom));
	}

	[Fact(DisplayName = "GsP | Cryptage Officiel | Cree Ouvre Et Lit Avec MotDePasse V2")]
	public void CryptageOfficiel_CreeOuvreEtLitAvecMotDePasseV2() {

		var (CheminSource, CheminPaquet, Contenu) = CreerFichierSource("MotDePasse");

		using(GsPFacade Createur = new(GsPFacade.CreerParametresAvecCryptageMotDePasse(MotDePasseValide))) {
			Createur
				.AjouterFichier(CheminSource, "Config/README.txt")
				.Enregistrer(CheminPaquet, "Package.Cryptage.MotDePasse", "Galactic-Shrine.Tests");
		}

		using GsPFacade Lecteur = new(GsPFacade.CreerParametresAvecCryptageMotDePasse(MotDePasseValide));
		Lecteur.Ouvrir(CheminPaquet);
		Assert.Equal(Contenu, Lecteur.LireTexte("Config/README.txt", EncodageUtf8SansBom));
	}

	[Fact(DisplayName = "GsP | Cryptage Officiel | MotDePasse Refuse Un Mot De Passe Incorrect")]
	public void CryptageOfficiel_MotDePasseRefuseUnMotDePasseIncorrect() {

		var (CheminSource, CheminPaquet, _) = CreerFichierSource("MotDePasse-Incorrect");

		using(GsPFacade Createur = new(GsPFacade.CreerParametresAvecCryptageMotDePasse(MotDePasseValide))) {
			Createur
				.AjouterFichier(CheminSource, "Config/README.txt")
				.Enregistrer(CheminPaquet, "Package.Cryptage.MotDePasse.Incorrect", "Galactic-Shrine.Tests");
		}

		using GsPFacade Lecteur = new(GsPFacade.CreerParametresAvecCryptageMotDePasse(MotDePasseIncorrect));
		Lecteur.Ouvrir(CheminPaquet);
		Assert.Throws<GspValidationException>(() => Lecteur.LireTexte("Config/README.txt", EncodageUtf8SansBom));
	}

	[Fact(DisplayName = "GsP | Cryptage Officiel | Cree Ouvre Et Lit Avec Combine V2")]
	public void CryptageOfficiel_CreeOuvreEtLitAvecCombineV2() {

		var (CheminSource, CheminPaquet, Contenu) = CreerFichierSource("Combine");

		using(GsPFacade Createur = new(GsPFacade.CreerParametresAvecCryptageCombine(CleApiValide, MotDePasseValide))) {
			Createur
				.AjouterFichier(CheminSource, "Config/README.txt")
				.Enregistrer(CheminPaquet, "Package.Cryptage.Combine", "Galactic-Shrine.Tests");
		}

		using GsPFacade Lecteur = new(GsPFacade.CreerParametresAvecCryptageCombine(CleApiValide, MotDePasseValide));
		Lecteur.Ouvrir(CheminPaquet);
		Assert.Equal(Contenu, Lecteur.LireTexte("Config/README.txt", EncodageUtf8SansBom));
	}

	private static (string CheminSource, string CheminPaquet, string Contenu) CreerFichierSource(string Scenario) {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPCryptageOfficielTests", Guid.NewGuid().ToString("N"));
		var CheminSource = Path.Combine(Racine, "README.txt");
		var CheminPaquet = Path.Combine(Racine, $"Package.{Scenario}.GsP");
		Directory.CreateDirectory(Racine);

		string Contenu = $"Galactic-Shrine Cryptage Officiel - {Scenario}";
		File.WriteAllText(CheminSource, Contenu, EncodageUtf8SansBom);
		return (CheminSource, CheminPaquet, Contenu);
	}
}
