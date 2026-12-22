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

using GalacticShrine.Enumeration.GsP;
using GalacticShrine.Exceptions.GsP;
using GalacticShrine.Stockage.GsP;

using GsPFacade = GalacticShrine.GsP.GsP;

namespace GalacticShrine.Tests.GsP;

public sealed class GsPValidationOfficielleTests {

	[Fact(DisplayName = "GsP | Validation Officielle | Valide Les Constantes D Extension")]
	public void ValidationOfficielle_ValideLesConstantesDExtension() {

		Assert.Equal(".GsP", ConstantesGsP.Extension);
		Assert.Equal("GsP", ConstantesGsP.ExtensionSansPoint);
		ValidateurGsP.ValiderCheminPaquet(Path.Combine(Path.GetTempPath(), "Package.GsP"));
		ValidateurGsP.ValiderCheminPaquet(Path.Combine(Path.GetTempPath(), "Package.gsp"));
	}

	[Fact(DisplayName = "GsP | Validation Officielle | Refuse Une Extension Non Officielle")]
	public void ValidationOfficielle_RefuseUneExtensionNonOfficielle() {

		string CheminInvalide = Path.Combine(Path.GetTempPath(), "Package.zip");

		Assert.Throws<GspArgumentException>(() => ValidateurGsP.ValiderCheminPaquet(CheminInvalide));
	}

	[Fact(DisplayName = "GsP | Validation Officielle | Refuse Un Paquet Introuvable")]
	public void ValidationOfficielle_RefuseUnPaquetIntrouvable() {

		string CheminIntrouvable = Path.Combine(Path.GetTempPath(), "GsPValidationOfficielleTests", Guid.NewGuid().ToString("N"), "Introuvable.GsP");

		Assert.Throws<GspFichierIntrouvableException>(() => ValidateurGsP.ValiderPaquetExiste(CheminIntrouvable));
	}

	[Fact(DisplayName = "GsP | Validation Officielle | Normalise Les Noms Internes V2")]
	public void ValidationOfficielle_NormaliseLesNomsInternesV2() {

		string NomNormalise = ValidateurGsP.NormaliserNomInterne(VersionPack.V2, "/Config\\config.GsC");

		Assert.Equal("Config/config.GsC", NomNormalise);
	}

	[Fact(DisplayName = "GsP | Validation Officielle | Refuse Les Sous Dossiers En V1")]
	public void ValidationOfficielle_RefuseLesSousDossiersEnV1() {

		Assert.Throws<GspArgumentException>(() => ValidateurGsP.NormaliserNomInterne(VersionPack.V1, "Config/config.GsC"));
		Assert.Throws<GspArgumentException>(() => ValidateurGsP.NormaliserNomInterne(VersionPack.V1, "Config\\config.GsC"));
	}

	[Fact(DisplayName = "GsP | Validation Officielle | Refuse Les Segments Dangereux")]
	public void ValidationOfficielle_RefuseLesSegmentsDangereux() {

		Assert.Throws<GspArgumentException>(() => ValidateurGsP.NormaliserNomInterne(VersionPack.V2, "../secret.txt"));
		Assert.Throws<GspArgumentException>(() => ValidateurGsP.NormaliserNomInterne(VersionPack.V2, "Config/../secret.txt"));
		Assert.Throws<GspArgumentException>(() => ValidateurGsP.NormaliserNomInterne(VersionPack.V2, "./secret.txt"));
	}

	[Fact(DisplayName = "GsP | Validation Officielle | API Publique Refuse Une Extension Non Officielle")]
	public void ValidationOfficielle_ApiPubliqueRefuseUneExtensionNonOfficielle() {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPValidationOfficielleTests", Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(Racine);

		var CheminSource = Path.Combine(Racine, "README.txt");
		File.WriteAllText(CheminSource, "Galactic-Shrine");

		using GsPFacade GsP = new();
		GsP.AjouterFichier(CheminSource);

		Assert.Throws<GspArgumentException>(() => GsP.Enregistrer(Path.Combine(Racine, "Package.zip")));
	}

	[Fact(DisplayName = "GsP | Validation Officielle | API Publique Refuse Un Createur Vide")]
	public void ValidationOfficielle_ApiPubliqueRefuseUnCreateurVide() {

		var Racine = Path.Combine(Path.GetTempPath(), "GsPValidationOfficielleTests", Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(Racine);

		var CheminSource = Path.Combine(Racine, "README.txt");
		var CheminPaquet = Path.Combine(Racine, "Package.GsP");
		File.WriteAllText(CheminSource, "Galactic-Shrine");

		using GsPFacade GsP = new();
		GsP.AjouterFichier(CheminSource);

		Assert.Throws<GspArgumentException>(() => GsP.Enregistrer(CheminPaquet, "Package.Test", ""));
	}
}
