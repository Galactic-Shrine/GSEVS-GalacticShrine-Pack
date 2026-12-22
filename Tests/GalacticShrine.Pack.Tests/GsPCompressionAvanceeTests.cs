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
using GalacticShrine.Exceptions.GsP;
using GalacticShrine.Stockage.GsP;

using GsPFacade = GalacticShrine.GsP.GsP;

namespace GalacticShrine.Tests.GsP;

public sealed class GsPCompressionAvanceeTests {

	private static readonly UTF8Encoding EncodageUtf8SansBom = new(encoderShouldEmitUTF8Identifier: false);

	[Fact(DisplayName = "GsP | Compression Avancee | Liste Les Algorithmes Officiels")]
	public void CompressionAvancee_ListeLesAlgorithmesOfficiels() {

		var ListeAlgorithmes = CompressionOfficielleGsP.AlgorithmesSupportes;

		Assert.Equal(4, ListeAlgorithmes.Count);
		Assert.Contains(ListeAlgorithmes, Information => Information.Algorithme == Algorithmes.Aucun && Information.Identifiant == 0 && !Information.EstCompresseur);
		Assert.Contains(ListeAlgorithmes, Information => Information.Algorithme == Algorithmes.GZip && Information.Identifiant == 1 && Information.EstCompresseur);
		Assert.Contains(ListeAlgorithmes, Information => Information.Algorithme == Algorithmes.Deflate && Information.Identifiant == 2 && Information.EstCompresseur);
		Assert.Contains(ListeAlgorithmes, Information => Information.Algorithme == Algorithmes.Brotli && Information.Identifiant == 3 && Information.EstCompresseur);
		Assert.Equal(Algorithmes.GZip, CompressionOfficielleGsP.AlgorithmeParDefaut);
	}

	[Fact(DisplayName = "GsP | Compression Avancee | Convertit Les Identifiants Et Les Algorithmes")]
	public void CompressionAvancee_ConvertitLesIdentifiantsEtLesAlgorithmes() {

		Assert.Equal(0, CompressionOfficielleGsP.ObtenirIdentifiant(Algorithmes.Aucun));
		Assert.Equal(1, CompressionOfficielleGsP.ObtenirIdentifiant(Algorithmes.GZip));
		Assert.Equal(2, CompressionOfficielleGsP.ObtenirIdentifiant(Algorithmes.Deflate));
		Assert.Equal(3, CompressionOfficielleGsP.ObtenirIdentifiant(Algorithmes.Brotli));

		Assert.Equal(Algorithmes.Aucun, CompressionOfficielleGsP.ConvertirIdentifiant(0));
		Assert.Equal(Algorithmes.GZip, CompressionOfficielleGsP.ConvertirIdentifiant(1));
		Assert.Equal(Algorithmes.Deflate, CompressionOfficielleGsP.ConvertirIdentifiant(2));
		Assert.Equal(Algorithmes.Brotli, CompressionOfficielleGsP.ConvertirIdentifiant(3));
	}

	[Fact(DisplayName = "GsP | Compression Avancee | Refuse Les Algorithmes Non Supportes")]
	public void CompressionAvancee_RefuseLesAlgorithmesNonSupportes() {

		Assert.Throws<GspNonSupportesException>(() => CompressionOfficielleGsP.ValiderAlgorithme((Algorithmes)250));
		Assert.Throws<GspNonSupportesException>(() => CompressionOfficielleGsP.ConvertirIdentifiant(250));
		Assert.Throws<GspNonSupportesException>(() => ValidateurGsP.ValiderAlgorithmeCompression((Algorithmes)250));
		Assert.Throws<GspNonSupportesException>(() => ValidateurGsP.ValiderIdentifiantCompression(250));
	}

	[Fact(DisplayName = "GsP | Compression Avancee | Parametres Exposent Les Metadonnees Officielles")]
	public void CompressionAvancee_ParametresExposentLesMetadonneesOfficielles() {

		using GsPFacade GsP = new();
		GsP.Parametres.Compression.Algorithme = Algorithmes.Brotli;

		Assert.True(GsP.Parametres.Compression.EstActive);
		Assert.True(GsP.Parametres.Compression.EstSupportee);
		Assert.Equal(3, GsP.Parametres.Compression.Identifiant);
		Assert.Equal("Brotli", GsP.Parametres.Compression.Nom);
		Assert.Contains(GsP.Parametres.Compression.AlgorithmesSupportes, Information => Information.Algorithme == Algorithmes.Brotli);
	}

	[Theory(DisplayName = "GsP | Compression Avancee | Cree Ouvre Et Lit Avec Tous Les Algorithmes")]
	[InlineData(Algorithmes.Aucun)]
	[InlineData(Algorithmes.GZip)]
	[InlineData(Algorithmes.Deflate)]
	[InlineData(Algorithmes.Brotli)]
	public void CompressionAvancee_CreeOuvreEtLitAvecTousLesAlgorithmes(Algorithmes Algorithme) {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPCompressionAvanceeTests", Guid.NewGuid().ToString("N"));
		var CheminSource = Path.Combine(Racine, "README.txt");
		var CheminPaquet = Path.Combine(Racine, $"Package-{Algorithme}.GsP");
		Directory.CreateDirectory(Racine);

		string Contenu = string.Concat(Enumerable.Repeat("Galactic-Shrine Compression Avancee\n", 2048));
		File.WriteAllText(CheminSource, Contenu, EncodageUtf8SansBom);

		using(GsPFacade Createur = new(GsPFacade.CreerParametresAvecCompression(Algorithme))) {
			Createur
				.AjouterFichier(CheminSource)
				.Enregistrer(CheminPaquet, $"Package.Compression.{Algorithme}", "Galactic-Shrine.Tests");
		}

		using GsPFacade Lecteur = new();
		Lecteur.Ouvrir(CheminPaquet);

		string Resultat = Lecteur.LireTexte("README.txt", EncodageUtf8SansBom);
		var Entree = Lecteur.Lister().Single();

		Assert.Equal(Contenu, Resultat);
		Assert.True(Entree.TailleOriginale > 0);
		Assert.True(Entree.TailleCompressee > 0);

		if(Algorithme == Algorithmes.Aucun) {
			Assert.Equal(Entree.TailleOriginale, Entree.TailleCompressee);
		}
	}

	[Fact(DisplayName = "GsP | Compression Avancee | API Publique Refuse Une Compression Inconnue")]
	public void CompressionAvancee_ApiPubliqueRefuseUneCompressionInconnue() {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPCompressionAvanceeTests", Guid.NewGuid().ToString("N"));
		var CheminSource = Path.Combine(Racine, "README.txt");
		var CheminPaquet = Path.Combine(Racine, "Package.GsP");
		Directory.CreateDirectory(Racine);
		File.WriteAllText(CheminSource, "Compression inconnue", EncodageUtf8SansBom);

		using GsPFacade GsP = new();
		GsP.Parametres.ModeDeCompression = (Algorithmes)250;

		Assert.Throws<GspNonSupportesException>(() => GsP.AjouterFichier(CheminSource));
	}
}
