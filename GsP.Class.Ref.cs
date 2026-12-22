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

#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

using GalacticShrine.Adapter.GsP;
using GalacticShrine.GsP.Configuration;
using GalacticShrine.Enumeration.Compression;
using GalacticShrine.Enumeration.GsP;
using GalacticShrine.Enumeration.Securite;
using GalacticShrine.Evenements.GsP;
using GalacticShrine.Interface.GsP;
using GalacticShrine.Stockage.GsP;

namespace GalacticShrine.GsP {

	/**
	 * <summary>
	 *   [FR] Fournit l'API publique simple du format GsP.
	 *   [EN] Provides the simple public API for the GsP format.
	 * </summary>
	 * <remarks>
	 *   [FR] Cette classe est une façade de confort au-dessus de <see cref="ArchiveGsP"/>.
	 *        Elle conserve l'ancien moteur GsP, mais expose une utilisation plus simple du type
	 *        <c>GsP GsP = new(); GsP.Ouvrir("Package.GsP");</c>.
	 *   [EN] This class is a convenience facade over <see cref="ArchiveGsP"/>.
	 *        It keeps the legacy GsP engine while exposing a simpler usage style such as
	 *        <c>GsP GsP = new(); GsP.Ouvrir("Package.GsP");</c>.
	 * </remarks>
	 **/
	public sealed class GsP : IDisposable {

		private readonly StockageInterface? _Stockage;
		private readonly JournalInterface? _Journal;
		private readonly ProgressionInterface? _ProgressionHook;
		private ArchiveGsP? _Archive;

		/**
		 * <summary>
		 *   [FR] Paramètres GsP utilisés pour la création, l'ouverture et l'extraction.
		 *   [EN] GsP parameters used for creation, opening and extraction.
		 * </summary>
		 **/
		public Parametres Parametres { get; }

		/**
		 * <summary>
		 *   [FR] Archive technique actuellement utilisée par la façade.
		 *   [EN] Technical archive currently used by the facade.
		 * </summary>
		 **/
		public ArchiveGsP Archive => _Archive ??= CreerArchive();

		/**
		 * <summary>
		 *   [FR] Événement de progression relayé depuis l'archive GsP interne.
		 *   [EN] Progress event relayed from the internal GsP archive.
		 * </summary>
		 **/
		public event EventHandler<ProgressionEventArgs>? Progression;

		/**
		 * <summary>
		 *   [FR] Initialise une nouvelle instance avec des paramètres publics simples.
		 *   [EN] Initializes a new instance with simple public defaults.
		 * </summary>
		 **/
		public GsP() : this(CreerParametresParDefaut()) {
		}

		/**
		 * <summary>
		 *   [FR] Initialise une nouvelle instance avec des paramètres personnalisés.
		 *   [EN] Initializes a new instance with custom parameters.
		 * </summary>
		 * <param name="Parametres">
		 *   [FR] Paramètres GsP.
		 *   [EN] GsP parameters.
		 * </param>
		 **/
		public GsP(Parametres Parametres) : this(Parametres, null, null, null) {
		}

		/**
		 * <summary>
		 *   [FR] Initialise une nouvelle instance avec la journalisation Galactic-Shrine standard.
		 *   [EN] Initializes a new instance with standard Galactic-Shrine logging.
		 * </summary>
		 * <param name="Fournisseur">
		 *   [FR] Fournisseur de journalisation à utiliser.
		 *   [EN] Journalization provider to use.
		 * </param>
		 **/
		public GsP(Journalisation Fournisseur) : this(CreerParametresAvecJournalisation(Fournisseur)) {
		}

		/**
		 * <summary>
		 *   [FR] Initialise une nouvelle instance avec un fournisseur de progression GsP.
		 *   [EN] Initializes a new instance with a GsP progress provider.
		 * </summary>
		 * <param name="Fournisseur">
		 *   [FR] Fournisseur de progression à utiliser.
		 *   [EN] Progress provider to use.
		 * </param>
		 **/
		public GsP(ProgressionInterface Fournisseur) : this(CreerParametresAvecProgression(Fournisseur)) {
		}

		/**
		 * <summary>
		 *   [FR] Initialise une nouvelle instance avec les services avancés de l'ancien moteur GsP.
		 *   [EN] Initializes a new instance with advanced services of the legacy GsP engine.
		 * </summary>
		 * <param name="Parametres">
		 *   [FR] Paramètres GsP.
		 *   [EN] GsP parameters.
		 * </param>
		 * <param name="Stockage">
		 *   [FR] Service de stockage optionnel.
		 *   [EN] Optional storage service.
		 * </param>
		 * <param name="Journal">
		 *   [FR] Service de journalisation optionnel.
		 *   [EN] Optional journal service.
		 * </param>
		 * <param name="Progression">
		 *   [FR] Service de progression optionnel.
		 *   [EN] Optional progress service.
		 * </param>
		 **/
		public GsP(Parametres Parametres, StockageInterface? Stockage = null, JournalInterface? Journal = null, ProgressionInterface? Progression = null) {

			this.Parametres = Parametres ?? throw new ArgumentNullException(nameof(Parametres));
			_Stockage = Stockage;
			_Journal = ResoudreJournal(this.Parametres, Journal);
			_ProgressionHook = Progression;
		}

		/**
		 * <summary>
		 *   [FR] Crée des paramètres par défaut adaptés à l'API publique simple.
		 *   [EN] Creates default parameters suited for the simple public API.
		 * </summary>
		 **/
		public static Parametres CreerParametresParDefaut() => new() {
			Version = VersionPack.V1,
			TypeDeCryptage = CryptageType.Aucun,
			ModeDeCompression = CompressionOfficielleGsP.AlgorithmeParDefaut,
			AlgorithmeHachage = Hachage.SHA256
		};


		/**
		 * <summary>
		 *   [FR] Crée des paramètres par défaut avec un cryptage par clé API.
		 *   [EN] Creates default parameters with API-key encryption.
		 * </summary>
		 **/
		public static Parametres CreerParametresAvecCryptageCleApi(string Cle, CryptageMode Mode = CryptageMode.AesGcm) {

			Parametres Parametres = CreerParametresParDefaut();
			Parametres.Cryptage.UtiliserCleApi(Cle, Mode);
			ValidateurGsP.ValiderCryptage(Parametres.Version, Parametres.TypeDeCryptage, Parametres.ModeDeCryptage, Parametres.Cle, Parametres.MotDePasse);
			return Parametres;
		}

		/**
		 * <summary>
		 *   [FR] Crée des paramètres par défaut avec un cryptage par mot de passe en GsP V2.
		 *   [EN] Creates default parameters with password encryption in GsP V2.
		 * </summary>
		 **/
		public static Parametres CreerParametresAvecCryptageMotDePasse(string MotDePasse, CryptageMode Mode = CryptageMode.AesGcm) {

			Parametres Parametres = CreerParametresParDefaut();
			Parametres.Cryptage.UtiliserMotDePasse(MotDePasse, Mode);
			ValidateurGsP.ValiderCryptage(Parametres.Version, Parametres.TypeDeCryptage, Parametres.ModeDeCryptage, Parametres.Cle, Parametres.MotDePasse);
			return Parametres;
		}

		/**
		 * <summary>
		 *   [FR] Crée des paramètres par défaut avec un cryptage combiné clé API + mot de passe en GsP V2.
		 *   [EN] Creates default parameters with combined API-key + password encryption in GsP V2.
		 * </summary>
		 **/
		public static Parametres CreerParametresAvecCryptageCombine(string Cle, string MotDePasse, CryptageMode Mode = CryptageMode.AesGcm) {

			Parametres Parametres = CreerParametresParDefaut();
			Parametres.Cryptage.UtiliserCombine(Cle, MotDePasse, Mode);
			ValidateurGsP.ValiderCryptage(Parametres.Version, Parametres.TypeDeCryptage, Parametres.ModeDeCryptage, Parametres.Cle, Parametres.MotDePasse);
			return Parametres;
		}

		/**
		 * <summary>
		 *   [FR] Crée des paramètres par défaut avec un algorithme de compression officiel.
		 *   [EN] Creates default parameters with an official compression algorithm.
		 * </summary>
		 **/
		public static Parametres CreerParametresAvecCompression(Algorithmes Algorithme) {

			CompressionOfficielleGsP.ValiderAlgorithme(Algorithme);
			Parametres Parametres = CreerParametresParDefaut();
			Parametres.Compression.Algorithme = Algorithme;
			return Parametres;
		}


		/**
		 * <summary>
		 *   [FR] Crée des paramètres par défaut avec une signature globale par hash.
		 *   [EN] Creates default parameters with a hash-based global signature.
		 * </summary>
		 **/
		public static Parametres CreerParametresAvecSignatureGlobaleHash(Hachage Algorithme = Hachage.SHA256) {

			SignatureGlobaleOfficielleGsP.ValiderAlgorithme(Algorithme);
			Parametres Parametres = CreerParametresParDefaut();
			Parametres.SignatureGlobale.EstActive = true;
			Parametres.SignatureGlobale.Mode = SignatureGlobaleMode.Hash;
			Parametres.SignatureGlobale.Algorithme = Algorithme;
			return Parametres;
		}

		/**
		 * <summary>
		 *   [FR] Crée des paramètres par défaut avec une signature globale HMAC.
		 *   [EN] Creates default parameters with an HMAC global signature.
		 * </summary>
		 **/
		public static Parametres CreerParametresAvecSignatureGlobaleHmac(byte[] Cle, Hachage Algorithme = Hachage.SHA256) {

			SignatureGlobaleOfficielleGsP.ValiderConfiguration(SignatureGlobaleMode.Hmac, Algorithme, Cle);
			Parametres Parametres = CreerParametresParDefaut();
			Parametres.SignatureGlobale.Mode = SignatureGlobaleMode.Hmac;
			Parametres.SignatureGlobale.Algorithme = Algorithme;
			Parametres.SignatureGlobale.Cle = Cle;
			return Parametres;
		}

		/**
		 * <summary>
		 *   [FR] Crée des paramètres par défaut avec journalisation Galactic-Shrine standard active.
		 *   [EN] Creates default parameters with standard Galactic-Shrine logging enabled.
		 * </summary>
		 **/
		public static Parametres CreerParametresAvecJournalisation(Journalisation Fournisseur) {

			ArgumentNullException.ThrowIfNull(Fournisseur);

			Parametres Parametres = CreerParametresParDefaut();
			Parametres.Journalisation.EstActive = true;
			Parametres.Journalisation.Fournisseur = Fournisseur;
			return Parametres;
		}

		/**
		 * <summary>
		 *   [FR] Crée des paramètres par défaut avec progression GsP active.
		 *   [EN] Creates default parameters with GsP progress reporting enabled.
		 * </summary>
		 **/
		public static Parametres CreerParametresAvecProgression(ProgressionInterface Fournisseur) {

			ArgumentNullException.ThrowIfNull(Fournisseur);

			Parametres Parametres = CreerParametresParDefaut();
			Parametres.Progression.EstActive = true;
			Parametres.Progression.Fournisseur = Fournisseur;
			return Parametres;
		}

		/**
		 * <summary>
		 *   [FR] Crée des paramètres par défaut avec streaming officiel actif.
		 *   [EN] Creates default parameters with official streaming enabled.
		 * </summary>
		 **/
		public static Parametres CreerParametresAvecStreaming(int TailleTampon = ParametresStreamingGsP.TailleTamponParDefaut) {

			Parametres Parametres = CreerParametresParDefaut();
			Parametres.Streaming.EstActif = true;
			Parametres.Streaming.TailleTampon = TailleTampon;
			return Parametres;
		}

		/**
		 * <summary>
		 *   [FR] Crée des paramètres par défaut avec manifeste GsP optionnel actif.
		 *   [EN] Creates default parameters with the optional GsP manifest enabled.
		 * </summary>
		 **/
		public static Parametres CreerParametresAvecManifeste(string Version = "1.0.0", string Type = "Package", string Description = "") {

			Parametres Parametres = CreerParametresParDefaut();
			Parametres.Manifeste.Utiliser(Version, Type, Description);
			return Parametres;
		}

		/**
		 * <summary>
		 *   [FR] Ouvre un paquet GsP existant avec détection automatique de version.
		 *   [EN] Opens an existing GsP package with automatic version detection.
		 * </summary>
		 * <param name="CheminDuPaquet">
		 *   [FR] Chemin du paquet GsP.
		 *   [EN] GsP package path.
		 * </param>
		 **/
		public GsP Ouvrir(string CheminDuPaquet) {

			ValidateurGsP.ValiderPaquetExiste(CheminDuPaquet);
			return Ouvrir(new FichierReference(CheminDuPaquet));
		}

		/**
		 * <summary>
		 *   [FR] Ouvre un paquet GsP existant avec détection automatique de version.
		 *   [EN] Opens an existing GsP package with automatic version detection.
		 * </summary>
		 * <param name="FichierArchive">
		 *   [FR] Fichier archive GsP.
		 *   [EN] GsP archive file.
		 * </param>
		 **/
		public GsP Ouvrir(FichierReference FichierArchive) {

			ArgumentNullException.ThrowIfNull(FichierArchive);
			ValidateurGsP.ValiderPaquetExiste(FichierArchive);
			ReinitialiserArchive(VersionPack.Inconnue);
			Archive.Ouvrir(FichierArchive);
			return this;
		}

		/**
		 * <summary>
		 *   [FR] Ajoute un fichier à la prochaine création de paquet.
		 *   [EN] Adds a file to the next package creation.
		 * </summary>
		 **/
		public GsP AjouterFichier(string CheminSource) {

			ValidateurGsP.ValiderFichierSourceExiste(CheminSource);
			return AjouterFichier(CheminSource, Path.GetFileName(CheminSource));
		}

		/**
		 * <summary>
		 *   [FR] Ajoute un fichier à la prochaine création de paquet avec un nom interne personnalisé.
		 *   [EN] Adds a file to the next package creation with a custom internal name.
		 * </summary>
		 **/
		public GsP AjouterFichier(string CheminSource, string NomInterne, string Meta = "") {

			ValidateurGsP.ValiderFichierSourceExiste(CheminSource);
			return AjouterFichier(new FichierReference(CheminSource), NomInterne, Meta);
		}

		/**
		 * <summary>
		 *   [FR] Ajoute un fichier à la prochaine création de paquet.
		 *   [EN] Adds a file to the next package creation.
		 * </summary>
		 **/
		public GsP AjouterFichier(FichierReference Source, string NomInterne, string Meta = "") {

			ArgumentNullException.ThrowIfNull(Source);
			ValidateurGsP.ValiderFichierSourceExiste(Source);
			AssurerArchivePourCreation();
			string NomInterneNormalise = ValidateurGsP.NormaliserNomInterne(this.Parametres.Version, NomInterne);
			Archive.Ajouter(Source, NomInterneNormalise, Meta);
			return this;
		}

		/**
		 * <summary>
		 *   [FR] Ajoute tous les fichiers d'un dossier au paquet.
		 *   [EN] Adds all files from a folder to the package.
		 * </summary>
		 **/
		public GsP AjouterDossier(string DossierSource, string MasqueRecherche = "*", SearchOption OptionRecherche = SearchOption.AllDirectories) {

			ValidateurGsP.ValiderDossierSourceExiste(DossierSource);
			return AjouterDossier(new DossierReference(DossierSource), MasqueRecherche, OptionRecherche);
		}

		/**
		 * <summary>
		 *   [FR] Ajoute tous les fichiers d'un dossier au paquet.
		 *   [EN] Adds all files from a folder to the package.
		 * </summary>
		 **/
		public GsP AjouterDossier(DossierReference DossierSource, string MasqueRecherche = "*", SearchOption OptionRecherche = SearchOption.AllDirectories) {

			ArgumentNullException.ThrowIfNull(DossierSource);
			ValidateurGsP.ValiderDossierSourceExiste(DossierSource);
			AssurerArchivePourCreation();

			foreach(string CheminFichier in Directory.EnumerateFiles(DossierSource.NomComplet, MasqueRecherche, OptionRecherche)) {

				string NomInterne = ConstruireNomInterneDepuisDossier(DossierSource.NomComplet, CheminFichier);
				Archive.Ajouter(new FichierReference(CheminFichier), NomInterne);
			}

			return this;
		}

		/**
		 * <summary>
		 *   [FR] Enregistre le paquet GsP.
		 *   [EN] Saves the GsP package.
		 * </summary>
		 **/
		public GsP Enregistrer(string CheminDuPaquet, string? NomDuPaquet = null, string Createur = "Galactic-Shrine", string MetaDonnees = "") {

			ValidateurGsP.ValiderCheminPaquet(CheminDuPaquet);
			return Enregistrer(new FichierReference(CheminDuPaquet), NomDuPaquet, Createur, MetaDonnees);
		}

		/**
		 * <summary>
		 *   [FR] Enregistre le paquet GsP.
		 *   [EN] Saves the GsP package.
		 * </summary>
		 **/
		public GsP Enregistrer(FichierReference FichierArchive, string? NomDuPaquet = null, string Createur = "Galactic-Shrine", string MetaDonnees = "") {

			ArgumentNullException.ThrowIfNull(FichierArchive);
			ValidateurGsP.ValiderCheminPaquet(FichierArchive);
			AssurerArchivePourCreation();

			string NomEffectif = string.IsNullOrWhiteSpace(NomDuPaquet)
				? Path.GetFileNameWithoutExtension(FichierArchive.NomComplet)
				: NomDuPaquet;

			ValidateurGsP.ValiderInformationsPaquet(NomEffectif, Createur);

			string? RepertoireTemporaireManifeste = AjouterManifesteAutomatique(NomEffectif, Createur);

			try {

				Archive.Creer(FichierArchive, NomEffectif, Createur, MetaDonnees);
			}
			finally {

				SupprimerRepertoireTemporaire(RepertoireTemporaireManifeste);
			}

			return this;
		}

		/**
		 * <summary>
		 *   [FR] Liste les fichiers contenus dans le paquet ouvert.
		 *   [EN] Lists files contained in the opened package.
		 * </summary>
		 **/
		public IReadOnlyList<(string NomInterne, long TailleOriginale, long TailleCompressee)> Lister() => Archive.Lister();

		/**
		 * <summary>
		 *   [FR] Lit le contenu binaire d'un fichier interne.
		 *   [EN] Reads the binary content of an internal file.
		 * </summary>
		 **/
		public byte[] Lire(string NomInterne) => Archive.Lire(ValidateurGsP.NormaliserNomInterne(this.Parametres.Version, NomInterne));

		/**
		 * <summary>
		 *   [FR] Lit le contenu texte d'un fichier interne.
		 *   [EN] Reads the text content of an internal file.
		 * </summary>
		 **/
		public string LireTexte(string NomInterne, Encoding? Encodage = null)
			=> (Encodage ?? Encoding.UTF8).GetString(Lire(NomInterne));

		/**
		 * <summary>
		 *   [FR] Indique si le paquet ouvert contient le manifeste officiel optionnel.
		 *   [EN] Indicates whether the opened package contains the official optional manifest.
		 * </summary>
		 **/
		public bool ContientManifeste() {

			string NomManifeste = this.Parametres.Manifeste.NomInterne;

			foreach(var (NomInterne, _, _) in Lister()) {

				if(string.Equals(NomInterne, NomManifeste, StringComparison.OrdinalIgnoreCase))
					return true;
			}

			return false;
		}

		/**
		 * <summary>
		 *   [FR] Lit et désérialise le manifeste officiel optionnel du paquet ouvert.
		 *   [EN] Reads and deserializes the official optional manifest of the opened package.
		 * </summary>
		 **/
		public ManifesteGsP LireManifeste()
			=> ManifesteGsP.DepuisJson(LireTexte(this.Parametres.Manifeste.NomInterne, ConstantesGsP.EncodageManifeste));

		/**
		 * <summary>
		 *   [FR] Lit le contenu d'un fichier interne sous forme de flux.
		 *   [EN] Reads the content of an internal file as a stream.
		 * </summary>
		 * <remarks>
		 *   [FR] Le flux retourné doit être disposé par l'appelant.
		 *   [EN] The returned stream must be disposed by the caller.
		 * </remarks>
		 **/
		public Stream LireFlux(string NomInterne) => Archive.LireStream(ValidateurGsP.NormaliserNomInterne(this.Parametres.Version, NomInterne));

		/**
		 * <summary>
		 *   [FR] Alias de compatibilité pour <see cref="LireFlux"/>.
		 *   [EN] Compatibility alias for <see cref="LireFlux"/>.
		 * </summary>
		 **/
		public Stream LireStream(string NomInterne) => LireFlux(NomInterne);

		/**
		 * <summary>
		 *   [FR] Copie un fichier interne vers un flux de destination sans retourner un tableau d'octets.
		 *   [EN] Copies an internal file to a destination stream without returning a byte array.
		 * </summary>
		 **/
		public GsP CopierDans(string NomInterne, Stream Destination) {

			ArgumentNullException.ThrowIfNull(Destination);
			Archive.CopierDans(ValidateurGsP.NormaliserNomInterne(this.Parametres.Version, NomInterne), Destination);
			return this;
		}

		/**
		 * <summary>
		 *   [FR] Extrait un fichier interne vers le dossier de sortie configuré.
		 *   [EN] Extracts an internal file to the configured output folder.
		 * </summary>
		 **/
		public GsP Extraire(string NomInterne) {

			Archive.Extraire(ValidateurGsP.NormaliserNomInterne(this.Parametres.Version, NomInterne));
			return this;
		}

		/**
		 * <summary>
		 *   [FR] Extrait un fichier interne vers une destination exacte.
		 *   [EN] Extracts an internal file to an exact destination.
		 * </summary>
		 **/
		public GsP Extraire(string NomInterne, string CheminDestination) {

			Archive.Extraire(ValidateurGsP.NormaliserNomInterne(this.Parametres.Version, NomInterne), new FichierReference(CheminDestination));
			return this;
		}

		/**
		 * <summary>
		 *   [FR] Extrait tous les fichiers contenus dans le paquet vers un dossier.
		 *   [EN] Extracts all files contained in the package to a folder.
		 * </summary>
		 **/
		public GsP ExtraireVers(string DossierDestination) {

			if(string.IsNullOrWhiteSpace(DossierDestination))
				throw new Exceptions.GsP.GspArgumentException("Le dossier de destination ne peut pas être vide.", nameof(DossierDestination));

			return ExtraireVers(new DossierReference(DossierDestination));
		}

		/**
		 * <summary>
		 *   [FR] Extrait tous les fichiers contenus dans le paquet vers un dossier.
		 *   [EN] Extracts all files contained in the package to a folder.
		 * </summary>
		 **/
		public GsP ExtraireVers(DossierReference DossierDestination) {

			foreach(var (NomInterne, _, _) in Archive.Lister()) {

				Archive.Extraire(NomInterne, DossierDestination);
			}

			return this;
		}

		/**
		 * <summary>
		 *   [FR] Vérifie officiellement un paquet GsP et retourne un résultat détaillé.
		 *   [EN] Officially verifies a GsP package and returns a detailed result.
		 * </summary>
		 **/
		public static ResultatVerificationGsP Verifier(string CheminDuPaquet, Parametres? Parametres = null)
			=> VerificateurGsP.Verifier(CheminDuPaquet, Parametres);

		/**
		 * <summary>
		 *   [FR] Vérifie officiellement un paquet GsP avec les paramètres de cette instance.
		 *   [EN] Officially verifies a GsP package with this instance parameters.
		 * </summary>
		 **/
		public ResultatVerificationGsP Verifier(string CheminDuPaquet)
			=> VerificateurGsP.Verifier(CheminDuPaquet, this.Parametres);

		/**
		 * <summary>
		 *   [FR] Ferme l'archive courante.
		 *   [EN] Closes the current archive.
		 * </summary>
		 **/
		public void Fermer() => _Archive?.Fermer();

		/**
		 * <summary>
		 *   [FR] Réinitialise l'archive interne pour prendre en compte d'éventuels changements de paramètres.
		 *   [EN] Resets the internal archive to take possible parameter changes into account.
		 * </summary>
		 **/
		public void ReinitialiserArchive() => ReinitialiserArchive(this.Parametres.Version);

		private static JournalInterface? ResoudreJournal(Parametres Parametres, JournalInterface? Journal) {

			if(Journal is not null)
				return Journal;

			if(!Parametres.Journalisation.EstActive)
				return null;

			if(Parametres.Journalisation.Journal is not null)
				return Parametres.Journalisation.Journal;

			if(Parametres.Journalisation.Fournisseur is not null)
				return new JournalisationAdapter(Parametres.Journalisation.Fournisseur);

			return null;
		}

		private static ProgressionInterface? ResoudreProgression(Parametres Parametres, ProgressionInterface? Progression) {

			if(Progression is not null)
				return Progression;

			if(!Parametres.Progression.EstActive)
				return null;

			return Parametres.Progression.Fournisseur;
		}

		private ArchiveGsP CreerArchive() {

			if(this.Parametres.Version != VersionPack.Inconnue)
				ValidateurGsP.ValiderCryptage(this.Parametres.Version, this.Parametres.TypeDeCryptage, this.Parametres.ModeDeCryptage, this.Parametres.Cle, this.Parametres.MotDePasse);

			ValidateurGsP.ValiderAlgorithmeCompression(this.Parametres.ModeDeCompression);
			if(this.Parametres.ActiverSignatureGlobale || this.Parametres.ModeSignatureGlobale != SignatureGlobaleMode.Aucune) {

				byte[]? CleSignatureEffective = this.Parametres.CleSignatureGlobale is { Length: > 0 }
					? this.Parametres.CleSignatureGlobale
					: this.Parametres.Cle;
				ValidateurGsP.ValiderSignatureGlobale(this.Parametres.ModeSignatureGlobale, this.Parametres.AlgorithmeSignatureGlobale, CleSignatureEffective);
			}

			ArchiveGsP NouvelleArchive = new(this.Parametres, _Stockage, ResoudreJournal(this.Parametres, _Journal), ResoudreProgression(this.Parametres, _ProgressionHook));
			NouvelleArchive.Progression += RelayerProgression;
			return NouvelleArchive;
		}

		private void AssurerArchivePourCreation() {

			if(this.Parametres.Version == VersionPack.Inconnue) {

				this.Parametres.Version = VersionPack.V1;
			}

			_Archive ??= CreerArchive();
		}

		private void ReinitialiserArchive(VersionPack Version) {

			if(_Archive is not null) {

				_Archive.Progression -= RelayerProgression;
				_Archive.Dispose();
			}

			this.Parametres.Version = Version;
			_Archive = null;
		}

		private string ConstruireNomInterneDepuisDossier(string DossierSource, string CheminFichier) {

			string NomInterne = this.Parametres.Version == VersionPack.V1
				? Path.GetFileName(CheminFichier)
				: Path.GetRelativePath(DossierSource, CheminFichier).Replace(Path.DirectorySeparatorChar, '/').Replace(Path.AltDirectorySeparatorChar, '/');

			return ValidateurGsP.NormaliserNomInterne(this.Parametres.Version, NomInterne);
		}

		private string? AjouterManifesteAutomatique(string NomDuPaquet, string Createur) {

			if(!this.Parametres.Manifeste.EstActif)
				return null;

			ManifesteGsP Manifeste = this.Parametres.Manifeste.CreerManifeste(NomDuPaquet, Createur);
			string NomInterne = ValidateurGsP.NormaliserNomInterne(this.Parametres.Version, this.Parametres.Manifeste.NomInterne);

			string RepertoireTemporaire = Path.Combine(Path.GetTempPath(), "GsP-Manifeste", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(RepertoireTemporaire);

			string CheminTemporaire = Path.Combine(RepertoireTemporaire, ConstantesGsP.NomInterneManifeste);
			File.WriteAllText(CheminTemporaire, Manifeste.ConvertirEnJson(), ConstantesGsP.EncodageManifeste);

			try {

				Archive.Ajouter(new FichierReference(CheminTemporaire), NomInterne, "GsP Manifest");
				return RepertoireTemporaire;
			}
			catch {

				SupprimerRepertoireTemporaire(RepertoireTemporaire);
				throw;
			}
		}

		private static void SupprimerRepertoireTemporaire(string? RepertoireTemporaire) {

			if(string.IsNullOrWhiteSpace(RepertoireTemporaire) || !Directory.Exists(RepertoireTemporaire))
				return;

			try {

				Directory.Delete(RepertoireTemporaire, recursive: true);
			}
			catch(IOException) {
			}
			catch(UnauthorizedAccessException) {
			}
		}

		private void RelayerProgression(object? Sender, ProgressionEventArgs Args) => Progression?.Invoke(this, Args);

		/**
		 * <inheritdoc />
		 **/
		public void Dispose() {

			if(_Archive is not null) {

				_Archive.Progression -= RelayerProgression;
				_Archive.Dispose();
				_Archive = null;
			}

			GC.SuppressFinalize(this);
		}
	}
}
