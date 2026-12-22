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
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using GalacticShrine.GsP.Configuration;
using GalacticShrine.Enumeration.Compression;
using GalacticShrine.Enumeration.GsP;
using GalacticShrine.Enumeration.Securite;
using GalacticShrine.Evenements.GsP;
using GalacticShrine.Exceptions;
using GalacticShrine.Exceptions.GsP;
using GalacticShrine.Interface.GsP;
using GalacticShrine.Outils;
using GalacticShrine.Outils.Hachages;
using GalacticShrine.Outils.Stockage.GsP;
using GalacticShrine.Pack.Properties;
using GalacticShrine.Stockage.GsP;

namespace GalacticShrine.Services.GsP {

	/**
   * <summary>
   *   [FR] Implémentation du format GSP V1 (<see cref="VersionPack.V1"/>).  
   *   [EN] Implementation of the GSP V1 format (<see cref="VersionPack.V1"/>).
   * </summary>
   * <remarks>
   *   [FR] Pipeline V1 : <b>compresser → chiffrer → hacher</b> sur le bloc stocké.  
   *        Lecture : <b>lire bloc → vérifier hash → déchiffrer → décompresser</b>.  
   *        Les noms internes sont limités à la racine (pas de séparateurs de dossiers).  
   *   [EN] V1 pipeline: <b>compress → encrypt → hash</b> on the stored block.  
   *        Read: <b>read block → verify hash → decrypt → decompress</b>.  
   *        Internal names are root-only (no directory separators).
   * </remarks>
   **/
	internal sealed class Version1 : FormatInterface {

		/** 
		 * <summary>
		 *   [FR] Paramètres de configuration du pack.  
		 *   [EN] Pack configuration parameters.
		 * </summary>
		 **/
		private readonly Parametres _Parametres;

		/** 
		 * <summary>
		 *   [FR] Interface de stockage des fichiers.  
		 *   [EN] File storage interface.
		 * </summary>
		 **/
		private readonly StockageInterface _Stockage;

		/** 
		 * <summary>
		 *   [FR] Interface de journalisation.  
		 *   [EN] Logging interface.
		 * </summary>
		 **/
		private readonly JournalInterface? _Journalisation;

		/** 
		 * <summary>
		 *   [FR] Interface de progression.  
		 *   [EN] Progression interface.
		 * </summary>
		 **/
		private readonly ProgressionInterface? _GestionnaireProgression;

		/** 
		 * <summary>
		 *   [FR] Relai de progression personnalisé.  
		 *   [EN] Custom progression relay.
		 * </summary>
		 **/
		private readonly Action<ProgressionEventArgs>? _RelaiProgression;

		/** 
		 * <summary>
		 *   [FR] Liste des fichiers en attente d’ajout dans le pack.  
		 *   [EN] List of files pending addition to the pack.
		 * </summary>
		 **/
		private readonly List<FichierEnAttente> _FichiersEnAttente = [];

		/** 
		 * <summary>
		 *   [FR] Indique si une archive est actuellement ouverte.  
		 *   [EN] Indicates whether an archive is currently open.
		 * </summary>
		 **/
		private bool _ArchiveOuverte;

		/** 
		 * <summary>
		 *   [FR] Référence du fichier d’archive ouvert.  
		 *   [EN] Reference of the opened archive file.
		 * </summary>
		 **/
		private FichierReference? _ArchiveFichier;

		/** 
		 * <summary>
		 *   [FR] En-tête de l’archive ouverte.  
		 *   [EN] Header of the opened archive.
		 * </summary>
		 **/
		private EnTete? _EnTeteCourant;

		/** 
		 * <summary>
		 *   [FR] Index des entrées de l’archive ouverte.  
		 *   [EN] Index of entries in the opened archive.
		 * </summary>
		 **/
		private List<EntreeIndex>? _IndexCourant;

		/** 
		 * <summary>
		 *   [FR] Version gérée par cette implémentation.  
		 *   [EN] Version handled by this implementation.
		 * </summary>
		 **/
		public VersionPack Version => VersionPack.V1;

		/**
		 * <summary>
		 *   [FR] Initialise une nouvelle instance de la classe <see cref="Version1"/>.  
		 *   [EN] Initializes a new instance of the <see cref="Version1"/> class.
		 * </summary>
		 * <param name="Parametres">
		 *   [FR] Paramètres de configuration du pack.  
		 *   [EN] Pack configuration parameters.
		 * </param>
		 * <param name="Stockage">
		 *   [FR] Interface de stockage des fichiers.  
		 *   [EN] File storage interface.
		 * </param>
		 * <param name="Journalisation">
		 *   [FR] Interface de journalisation (optionnelle).  
		 *   [EN] Logging interface (optional).
		 * </param>
		 * <param name="Progression">
		 *   [FR] Interface de progression (optionnelle).  
		 *   [EN] Progression interface (optional).
		 * </param>
		 * <param name="RelaiProgression">
		 *   [FR] Relai de progression personnalisé (optionnel).  
		 *   [EN] Custom progression relay (optional).
		 * </param>
		 **/
		public Version1(Parametres Parametres, StockageInterface Stockage, JournalInterface? Journalisation, ProgressionInterface? Progression,
			Action<ProgressionEventArgs>? RelaiProgression) {

			_Parametres = Parametres ?? throw new ArgumentNullException(paramName: nameof(Parametres));

			if(_Parametres.Version != VersionPack.V1)
				throw new GspNonSupportesException(Message:
					$"Version1 ne gère que VersionPack.V1 (reçu: {_Parametres.Version}). " +
					$"/ Version1 only supports VersionPack.V1 (got: {_Parametres.Version}).");

			_Stockage = Stockage ?? throw new ArgumentNullException(paramName: nameof(Stockage));
			_Journalisation = Journalisation;
			_GestionnaireProgression = Progression;
			_RelaiProgression = RelaiProgression;
		}

		/**
		 * <summary>
		 *   [FR] Ajoute un fichier à la liste d’attente pour la prochaine création de pack.  
		 *   [EN] Adds a file to the pending list for the next pack creation.
		 * </summary>
		 * <param name="Source">
		 *	 [FR] Référence du fichier source à ajouter.
		 *	 [EN] Reference of the source file to add.
		 * </param>
		 * <param name="NomInterne">
		 *	 [FR] Nom interne du fichier dans le pack (doit être unique).
		 *	 [EN] Internal name of the file in the pack (must be unique).
		 * </param>
		 * <param name="Meta">
		 *	 [FR] Métadonnées associées au fichier (optionnel).
		 *	 [EN] Metadata associated with the file (optional).
		 * </param>
		 * <remarks>
		 *	 [FR] Si un fichier avec le même nom interne existe déjà dans la liste d’attente, il est remplacé.
		 *	 [EN] If a file with the same internal name already exists in the pending list, it is replaced.
		 * </remarks>
		 **/
		public void Ajouter(FichierReference Source, string NomInterne, string Meta) {

			ArgumentNullException.ThrowIfNull(argument: Source);

			string NomNormalise = ValidateurGsP.NormaliserNomInterne(VersionPack.V1, NomInterne);

			Meta ??= string.Empty;

			_FichiersEnAttente.RemoveAll(
				match: f => string.Equals(
					a: f.NomInterne, 
					b: NomNormalise, 
					comparisonType: StringComparison.OrdinalIgnoreCase
				)
			);

			FichierEnAttente? Entree = new(Chemin: Source.NomComplet, Nom: NomNormalise, Metadonnees: Meta);
			_FichiersEnAttente.Add(item: Entree);

			_Journalisation?.Info(Message: $"[GSP] Fichier ajouté en attente : {NomNormalise}");
		}

		/**
		 * <summary>
		 *   [FR] Supprime un fichier de la liste des fichiers en attente.  
		 *   [EN] Removes a file from the pending list.
		 * </summary>
		 * <param name="NomInterne">
		 *	 [FR] Nom interne du fichier à supprimer.
		 *	 [EN] Internal name of the file to remove.
		 * </param>
		 * <returns>
		 *	 [FR] Vrai si un fichier a été supprimé, sinon faux.
		 *	 [EN] True if a file was removed, otherwise false.
		 * </returns>
		 **/
		public bool SupprimerFichierEnAttente(string NomInterne) {

			if(string.IsNullOrWhiteSpace(value: NomInterne))
				throw new GspArgumentException(Message: "Le nom interne ne peut pas être vide.", Parametre: nameof(NomInterne));

			int Supprimes = _FichiersEnAttente.RemoveAll(
				match: f => string.Equals(
					a: f.NomInterne, 
					b: NomInterne, 
					comparisonType: StringComparison.OrdinalIgnoreCase
				)
			);

			if(Supprimes > 0)
				_Journalisation?.Info(Message: $"[GSP] Fichier en attente supprimé : {NomInterne}");

			return Supprimes > 0;
		}

		/**
		 * <summary>
		 *   [FR] Vide la liste des fichiers en attente.  
		 *   [EN] Clears the list of pending files.
		 * </summary>
		 **/
		public void ViderFichiersEnAttente() {

			_FichiersEnAttente.Clear();
			_Journalisation?.Info(Message: "[GSP] Liste des fichiers en attente vidée.");
		}

		/**
		 * <summary>
		 *   [FR] Crée une archive GSP avec les fichiers en attente.  
		 *   [EN] Creates a GSP archive with the pending files.
		 * </summary>
		 * <param name="FichierArchive">
		 *	 [FR] Référence du fichier d’archive à créer.
		 *	 [EN] Reference of the archive file to create.
		 * </param>
		 * <param name="NomPack">
		 *	 [FR] Nom du pack.
		 *	 [EN] Name of the pack.
		 * </param>
		 * <param name="Createur">
		 *	 [FR] Nom du créateur du pack.
		 *	 [EN] Name of the pack creator.
		 * </param>
		 * <param name="MetaDonnees">
		 *	 [FR] Métadonnées globales associées au pack (optionnel).
		 *	 [EN] Global metadata associated with the pack (optional).
		 * </param>
		 **/
		public void Creer(FichierReference FichierArchive, string NomPack, string Createur, string MetaDonnees) {

			ArgumentNullException.ThrowIfNull(argument: FichierArchive);

			if(string.IsNullOrWhiteSpace(value: NomPack))
				throw new GspArgumentException(Message: "Le nom du pack ne peut pas être vide.", Parametre: nameof(NomPack));

			if(string.IsNullOrWhiteSpace(value: Createur))
				throw new GspArgumentException(Message: "Le créateur ne peut pas être vide.", Parametre: nameof(Createur));

			// V1 : seuls les modes Aucun / CleApi sont autorisés.
			if(_Parametres.TypeDeCryptage != CryptageType.Aucun && _Parametres.TypeDeCryptage != CryptageType.CleApi) {

				CryptageType? Mode = _Parametres.TypeDeCryptage;
				throw new GspNonSupportesException(Message:	
					$"Mode de chiffrement '{Mode}' non supporté dans cette version de GSP (V1). " +
					$"/ Encryption mode '{Mode}' is not supported in this GSP version (V1)."
				);
			}

			byte[] Cle = _Parametres.Cle;

			if(_Parametres.TypeDeCryptage == CryptageType.CleApi && Cle.Length != 32)
				throw new GspArgumentException(Message: "La clé API doit contenir 32 octets (AES-256) pour le mode CleApi.", Parametre: nameof(_Parametres));

			int NombreDeFichiers = _FichiersEnAttente.Count;

			_Journalisation?.Info(Message: $"[GSP] {string.Format(Resources.CreationArchive, FichierArchive.NomComplet)} ({NombreDeFichiers} fichier(s)).");
			Notifier(
				Etape:				EtapeProgression.Debut, 
				NomDuFichier: null, 
				Valeur:				0, 
				Total:				NombreDeFichiers, 
				Message:			Resources.InitialisationArchive
			);

			// Préparation des blocs en mémoire (V1 = non-streaming).
			EntreeIndex[]? EntreesIndex = new EntreeIndex[NombreDeFichiers];
			byte[][]? BlocsStockes = new byte[NombreDeFichiers][];
			bool MultiThread = _Parametres.ModeExecution == ModeExecution.MultiThread && NombreDeFichiers > 1;

			if(MultiThread) {

				ParallelOptions? Options = new() {

					MaxDegreeOfParallelism = Environment.ProcessorCount
				};

				Parallel.For(fromInclusive: 0, toExclusive: NombreDeFichiers, parallelOptions: Options, body: Compteur => {

					FichierEnAttente? Entree = _FichiersEnAttente[Compteur];

					Notifier(
						Etape:				EtapeProgression.ParcoursFichiers, 
						NomDuFichier: Entree.NomInterne, 
						Valeur:				Compteur, 
						Total:				NombreDeFichiers, 
						Message:			"Préparation du fichier…"
					);

					// Lecture brute via la couche de Stockage
					byte[] Brut;
					using(Stream? FluxSource = _Stockage.OuvrirLecture(Chemin: Entree.CheminSource))
					using(MemoryStream? Tampon = new()) {

						FluxSource.CopyTo(destination: Tampon);
						Brut = Tampon.ToArray();
					}

					// Compression
					Interface.CompressionInterface? ProviderCompression = CompressionRegistre.Obtenir(Mode: _Parametres.ModeDeCompression);
					Notifier(
						Etape:				EtapeProgression.Compression, 
						NomDuFichier: Entree.NomInterne, 
						Valeur:				Compteur, 
						Total:				NombreDeFichiers, 
						Message:			ProviderCompression.Nom
					);

					byte[] Compresse = ProviderCompression.Compresser(Donnees: Brut);

					// Cryptage (peut être Aucun)
					Interface.Securite.CryptageInterface? ProviderCryptage = CryptageRegistre.Obtenir(
						Type: _Parametres.TypeDeCryptage, 
						Mode: _Parametres.ModeDeCryptage
					);
					Notifier(
						Etape:				EtapeProgression.Cryptage, 
						NomDuFichier: Entree.NomInterne, 
						Valeur:				Compteur, 
						Total:				NombreDeFichiers, 
						Message:			ProviderCryptage.Nom
					);

					byte[] BlocStocke = ProviderCryptage.Chiffrer(Donnees: Compresse, Cle: Cle);

					// Hachage sur le bloc stocké
					Notifier(
						Etape:				EtapeProgression.Hachage, 
						NomDuFichier: Entree.NomInterne, 
						Valeur:				Compteur, 
						Total:				NombreDeFichiers, 
						Message:			_Parametres.AlgorithmeHachage.ToString()
					);

					byte[] Empreinte = Calculateur.Calculer(Donnees: BlocStocke, Algorithme: _Parametres.AlgorithmeHachage);

					EntreeIndex? EntreeIndex = new() {

						Nom = Entree.NomInterne,
						TailleOriginale = Brut.LongLength,
						TailleCompressee = Compresse.LongLength,
						CompressionId = ProviderCompression.Id,
						Meta = Entree.Meta ?? string.Empty,
						Hachage = Empreinte
					};

					EntreesIndex[Compteur] = EntreeIndex;
					BlocsStockes[Compteur] = BlocStocke;
				});
			}
			else {

				for(int Compteur = 0; Compteur < NombreDeFichiers; Compteur++) {

					FichierEnAttente? Entree = _FichiersEnAttente[Compteur];

					Notifier(
						Etape:				EtapeProgression.ParcoursFichiers, 
						NomDuFichier: Entree.NomInterne, 
						Valeur:				Compteur, 
						Total:				NombreDeFichiers, 
						Message:			"Préparation du fichier…"
					);

					byte[] Brut;
					using(Stream? FluxSource = _Stockage.OuvrirLecture(Chemin: Entree.CheminSource))
					using(MemoryStream? Tampon = new()) {

						FluxSource.CopyTo(destination: Tampon);
						Brut = Tampon.ToArray();
					}

					Interface.CompressionInterface? ProviderCompression = CompressionRegistre.Obtenir(Mode : _Parametres.ModeDeCompression);
					Notifier(
						Etape:				EtapeProgression.Compression, 
						NomDuFichier: Entree.NomInterne, 
						Valeur:				Compteur, 
						Total:				NombreDeFichiers, 
						Message:			ProviderCompression.Nom
					);

					byte[] Compresse = ProviderCompression.Compresser(Donnees: Brut);

					Interface.Securite.CryptageInterface ? ProviderCryptage = CryptageRegistre.Obtenir(
						Type : _Parametres.TypeDeCryptage, 
						Mode : _Parametres.ModeDeCryptage
					);
					Notifier(
						Etape:				EtapeProgression.Cryptage, 
						NomDuFichier: Entree.NomInterne, 
						Valeur:				Compteur, 
						Total:				NombreDeFichiers, 
						Message:			ProviderCryptage.Nom
					);

					byte[] BlocStocke = ProviderCryptage.Chiffrer(Donnees: Compresse, Cle: Cle);

					Notifier(
						Etape:				EtapeProgression.Hachage, 
						NomDuFichier: Entree.NomInterne, 
						Valeur:				Compteur, 
						Total:				NombreDeFichiers, 
						Message:			_Parametres.AlgorithmeHachage.ToString()
					);

					byte[] Empreinte = Calculateur.Calculer(Donnees: BlocStocke, Algorithme: _Parametres.AlgorithmeHachage);

					EntreeIndex? EntreeIndex = new() {

						Nom = Entree.NomInterne,
						TailleOriginale = Brut.LongLength,
						TailleCompressee = Compresse.LongLength,
						CompressionId = ProviderCompression.Id,
						Meta = Entree.Meta ?? string.Empty,
						Hachage = Empreinte
					};

					EntreesIndex[Compteur] = EntreeIndex;
					BlocsStockes[Compteur] = BlocStocke;
				}
			}

			// Écriture de l’en-tête, index, puis blocs
			using(Stream? FluxSortie = _Stockage.OuvrirEcriture(Fichier: FichierArchive, Ecraser: true))
			using(BinaryWriter? Ecrivain = new(output: FluxSortie, encoding: Encoding.UTF8, leaveOpen: true)) {

				bool SignatureGlobaleActive = _Parametres.ActiverSignatureGlobale && _Parametres.ModeSignatureGlobale != SignatureGlobaleMode.Aucune;
				byte[] SignatureGlobaleReservee = SignatureGlobaleActive
					? new byte[SignatureGlobaleOfficielleGsP.ObtenirLongueurSignature(_Parametres.AlgorithmeSignatureGlobale)]
					: [];

				EnTete? _EnTete = new() {

					Version = _Parametres.Version,
					NomDuPack = NomPack ?? string.Empty,
					Createur = Createur ?? string.Empty,
					Meta = MetaDonnees ?? string.Empty,
					TailleDuFichier = 0L,
					NombreDeFichiers = EntreesIndex.Length,

					// Signature globale : réservation stable pour éviter de déplacer la charge utile lors de la réécriture de l'en-tête.
					ModeSignatureGlobale = SignatureGlobaleActive ? _Parametres.ModeSignatureGlobale : SignatureGlobaleMode.Aucune,
					AlgorithmeSignatureGlobale = _Parametres.AlgorithmeSignatureGlobale,
					SignatureGlobale = SignatureGlobaleReservee
				};

				long positionDebut = FluxSortie.Position;
				EnTete.Ecrire(Ecrivain: Ecrivain, EnTete: _EnTete);

				// Début du payload (index + blocs)
				long DecalageChargeUtile = FluxSortie.Position;

				Notifier(
					Etape:				EtapeProgression.PatchIndex, 
					NomDuFichier: null, 
					Valeur:				0, 
					Total:				EntreesIndex.Length, 
					Message:			"Écriture de l’index…"
				);

				foreach(var entreeIndex in EntreesIndex) {

					EntreeIndex.Ecrire(Ecrivain: Ecrivain, Entree: entreeIndex);
				}

				for(int Compteur = 0; Compteur < EntreesIndex.Length; Compteur++) {

					EntreeIndex? _EntreeIndex = EntreesIndex[Compteur];
					byte[]? BlocStocke = BlocsStockes[Compteur];

					Notifier(
						Etape:				EtapeProgression.EcritureBloc, 
						NomDuFichier: _EntreeIndex.Nom, 
						Valeur:				Compteur, 
						Total:				EntreesIndex.Length, 
						Message:			"Écriture du bloc…"
					);

					long DecalageBloc = FluxSortie.Position;

					EntreeIndex.MettreAJourDecalageCorrectif(Ecrivain: Ecrivain, Entree: _EntreeIndex, DecalageReel: DecalageBloc);

					Ecrivain.Write(value: (long)BlocStocke.LongLength);
					Ecrivain.Write(buffer: BlocStocke);

					_Journalisation?.Info(Message: $"[GSP] {string.Format(Resources.FichierAjoute, _EntreeIndex.Nom, _EntreeIndex.TailleOriginale)}");
				}

				long TailleTotale = FluxSortie.Length;
				_EnTete.TailleDuFichier = TailleTotale;

				// ----------------------------------------------------------------
				// Signature globale (hash / HMAC) éventuelle sur [index+blocs]
				// ----------------------------------------------------------------
				if(_Parametres.ActiverSignatureGlobale &&
					 _Parametres.ModeSignatureGlobale != SignatureGlobaleMode.Aucune) {

					long LongueurChargeUtile = TailleTotale - DecalageChargeUtile;

					byte[] CleHmac = [];
					if(_Parametres.ModeSignatureGlobale == SignatureGlobaleMode.Hmac) {

						// On privilégie une clé dédiée si fournie, sinon la clé API.
						CleHmac = (_Parametres.CleSignatureGlobale is { Length: > 0 }) ? _Parametres.CleSignatureGlobale : (_Parametres.Cle ?? []);
					}

					FluxSortie.Flush();

					_EnTete.ModeSignatureGlobale = _Parametres.ModeSignatureGlobale;
					_EnTete.AlgorithmeSignatureGlobale = _Parametres.AlgorithmeSignatureGlobale;
					_EnTete.SignatureGlobale = AssistantSignatureGlobale.CalculerSignatureGlobale(
						Flux:								 FluxSortie, 
						DecalageChargeUtile: DecalageChargeUtile, 
						LongueurChargeUtile: LongueurChargeUtile, 
						Mode:								 _EnTete.ModeSignatureGlobale, 
						Algorithmes:				 _EnTete.AlgorithmeSignatureGlobale, 
						CleHmac:						 CleHmac
					);
				}

				// Ré-écriture de l’en-tête avec taille + signature globale
				FluxSortie.Position = positionDebut;
				EnTete.Ecrire(Ecrivain: Ecrivain, EnTete: _EnTete);

				Ecrivain.Flush();
			}

			Notifier(
				Etape:				EtapeProgression.Finalisation, 
				NomDuFichier: null, 
				Valeur:				NombreDeFichiers, 
				Total:				NombreDeFichiers, 
				Message:			Resources.CreationArchiveTerminee
			);
			Notifier(
				Etape:				EtapeProgression.Terminee, 
				NomDuFichier: null, 
				Valeur:				NombreDeFichiers, 
				Total:				NombreDeFichiers, 
				Message:			"Opération terminée."
			);
			_Journalisation?.Succes(Message: $"[GSP] {Resources.CreationArchiveTerminee}");
		}

		/**
		 * <summary>
		 *   [FR] Ouvre une archive GSP existante pour lecture.  
		 *   [EN] Opens an existing GSP archive for reading.
		 * </summary>
		 * <param name="FichierArchive">
		 *	 [FR] Référence du fichier d’archive à ouvrir.
		 *	 [EN] Reference of the archive file to open.
		 * </param>
		 **/
		public void Ouvrir(FichierReference FichierArchive) {

			ArgumentNullException.ThrowIfNull(argument: FichierArchive);

			_Journalisation?.Info(Message: $"[GSP] Ouverture de l’archive : {FichierArchive.NomComplet}");

			using(Stream? Flux = _Stockage.OuvrirLecture(Fichier: FichierArchive))
			using(BinaryReader? Lecteur = new(input: Flux, encoding: Encoding.UTF8, leaveOpen: true)) {

				Notifier(
					Etape:				EtapeProgression.LectureHeader, 
					NomDuFichier: null, 
					Valeur:				null, 
					Total:				null, 
					Message:			"Lecture de l’en-tête…"
				);
				EnTete.LireEtValider(Lecteur: Lecteur, VersionSignature: out VersionPack VersionSignature);
				EnTete? _EnTete = EnTete.Lire(Lecteur: Lecteur, VersionSignature: VersionSignature);

				if(_EnTete.Version != VersionPack.V1)
					throw new GspFormatException(Message: string.Format(Resources.VersionNonPriseEnCharge, _EnTete.Version));

				// Position après l’en-tête = début du payload (index + blocs)
				long DecalageChargeUtile = Flux.Position;

				Notifier(
					Etape:				EtapeProgression.LectureIndex, 
					NomDuFichier: null, 
					Valeur:				null, 
					Total:				_EnTete.NombreDeFichiers, 
					Message:			"Lecture de l’index…"
				);

				List<EntreeIndex>? Index = new(capacity: _EnTete.NombreDeFichiers);
				for(int Compteur = 0; Compteur < _EnTete.NombreDeFichiers; Compteur++) {

					EntreeIndex? Entree = EntreeIndex.Lire(Lecteur: Lecteur);
					Index.Add(item: Entree);
				}

				// Vérification éventuelle de la signature globale du pack
				if(_Parametres.ActiverSignatureGlobale &&
					 _EnTete.ModeSignatureGlobale != SignatureGlobaleMode.Aucune &&
					 _EnTete.SignatureGlobale is { Length: > 0 }) {

					long LongueurChargeUtile = Flux.Length - DecalageChargeUtile;

					byte[] CleHmac = [];
					if(_EnTete.ModeSignatureGlobale == SignatureGlobaleMode.Hmac) {

						CleHmac = (_Parametres.CleSignatureGlobale is { Length: > 0 }) ? _Parametres.CleSignatureGlobale : (_Parametres.Cle ?? []);
					}

					byte[] calcule = AssistantSignatureGlobale.CalculerSignatureGlobale(
						Flux:								 Flux, 
						DecalageChargeUtile: DecalageChargeUtile, 
						LongueurChargeUtile: LongueurChargeUtile, 
						Mode:								 _EnTete.ModeSignatureGlobale, 
						Algorithmes:				 _EnTete.AlgorithmeSignatureGlobale, 
						CleHmac:						 CleHmac
					);

					if(calcule.Length != _EnTete.SignatureGlobale.Length || !CryptographicOperations.FixedTimeEquals(left: calcule, right: _EnTete.SignatureGlobale)) {

						throw new GspValidationException(Message: Resources.SignatureArchiveInvalide);
					}
				}

				_ArchiveFichier = FichierArchive;
				_EnTeteCourant = _EnTete;
				_IndexCourant = Index;
				_ArchiveOuverte = true;
			}

			Notifier(
				Etape:				EtapeProgression.Terminee, 
				NomDuFichier: null, 
				Valeur:				null, 
				Total:				null, 
				Message:			"Archive ouverte."
			);
		}

		/**
		 * <summary>
		 *   [FR] Ferme l’archive actuellement ouverte.  
		 *   [EN] Closes the currently opened archive.
		 * </summary>
		 **/
		public void Fermer() {

			_ArchiveOuverte = false;
			_ArchiveFichier = null;
			_EnTeteCourant = null;
			_IndexCourant = null;
		}

		/**
		 * <summary>
		 *   [FR] Liste les fichiers contenus dans l’archive ouverte.  
		 *   [EN] Lists the files contained in the opened archive.
		 * </summary>
		 * <returns>
		 *	 [FR] Liste des fichiers avec nom interne, taille originale et taille compressée.
		 *	 [EN] List of files with internal name, original size and compressed size.
		 * </returns>
		 **/
		public IReadOnlyList<(string NomInterne, long TailleOriginale, long TailleCompressee)> Lister() {

			if(!_ArchiveOuverte || _IndexCourant is null)
				throw new GspOperationNonValideException("Aucune archive n’est ouverte. Appelez Ouvrir(...) avant Lister().");

			if(_Journalisation is not null) {

				_Journalisation.Info(Message: $"[GSP] {string.Format(Resources.ListeFichiersArchive, _ArchiveFichier?.NomComplet ?? string.Empty)}");

				foreach(EntreeIndex Fichier in _IndexCourant) {

					_Journalisation.Info(Message: $"[GSP] {string.Format(Resources.FichierTrouve, Fichier.Nom)}");
				}
			}

			return _IndexCourant.Select(
				selector: Lister => (
					Nom: Lister.Nom, 
					TailleOriginale: Lister.TailleOriginale, 
					TailleCompressee: Lister.TailleCompressee
				)
			).ToList();
		}

		/**
		 * <summary>
		 *   [FR] Lit un fichier interne de l’archive ouverte et retourne son contenu en mémoire.  
		 *   [EN] Reads an internal file from the opened archive and returns its content in memory.
		 * </summary>
		 * <param name="NomInterne">
		 *	 [FR] Nom interne du fichier à lire.
		 *	 [EN] Internal name of the file to read.
		 * </param>
		 * <returns>
		 *	 [FR] Contenu du fichier lu.
		 *	 [EN] Content of the read file.
		 * </returns>
		 **/
		public byte[] Lire(string NomInterne) {

			using Stream? Flux = LireStream(NomInterne: NomInterne);
			using MemoryStream? Tampon = new();
			Flux.CopyTo(destination: Tampon);
			return Tampon.ToArray();
		}

		/**
		 * <summary>
		 *   [FR] Lit un fichier interne de l’archive ouverte et retourne un flux de lecture.  
		 *   [EN] Reads an internal file from the opened archive and returns a reading stream.
		 * </summary>
		 * <param name="NomInterne">
		 *	 [FR] Nom interne du fichier à lire.
		 *	 [EN] Internal name of the file to read.
		 * </param>
		 * <returns>
		 *	 [FR] Flux de lecture du contenu du fichier.
		 *	 [EN] Reading stream of the file content.
		 * </returns>
		 **/
		public Stream LireStream(string NomInterne) {

			if(!_ArchiveOuverte || _IndexCourant is null || _ArchiveFichier is null)
				throw new GspOperationNonValideException(Message: "Aucune archive n’est ouverte. Appelez Ouvrir(...) avant Lire().");

			if(string.IsNullOrWhiteSpace(value: NomInterne))
				throw new GspArgumentException(Message: "Le nom interne ne peut pas être vide.", Parametre: nameof(NomInterne));

			EntreeIndex? Entree = _IndexCourant.FirstOrDefault(
				predicate: Fichier => string.Equals(
					a: Fichier.Nom, 
					b: NomInterne, 
					comparisonType: StringComparison.OrdinalIgnoreCase
				)
			)	?? throw new GspFichierIntrouvableException(Message: $"Le fichier interne '{NomInterne}' est introuvable dans l’archive.");

			_Journalisation?.Info(Message: $"[GSP] Lecture (streaming) du fichier interne : {NomInterne}");

			Notifier(
				Etape:				EtapeProgression.LectureBloc, 
				NomDuFichier: NomInterne, 
				Valeur:				null, 
				Total:				_IndexCourant.Count, 
				Message:			"Lecture du bloc stocké…"
			);

			byte[] BlocStocke;
			using(Stream? Flux = _Stockage.OuvrirLecture(Fichier: _ArchiveFichier))
			using(BinaryReader? Lecteur = new(input: Flux, encoding: Encoding.UTF8, leaveOpen: true)) {

				Flux.Position = Entree.Decalage;

				long LongueurBloc = Lecteur.ReadInt64();
				if(LongueurBloc < 0 || LongueurBloc > int.MaxValue)
					throw new GspFormatException(Message: "Bloc GSP invalide (taille négative ou trop grande).");

				BlocStocke = Lecteur.ReadBytes(count: (int)LongueurBloc);
				if(BlocStocke.LongLength != LongueurBloc)
					throw new GspFormatException(Message: "Bloc GSP tronqué (taille différente de celle annoncée).");
			}

			// V1 : modes de chiffrement autorisés
			if(_Parametres.TypeDeCryptage != CryptageType.Aucun && _Parametres.TypeDeCryptage != CryptageType.CleApi) {

				CryptageType Mode = _Parametres.TypeDeCryptage;
				throw new GspNonSupportesException(Message:
					$"Mode de chiffrement '{Mode}' non supporté dans cette version de GSP (V1). " +
					$"/ Encryption mode '{Mode}' is not supported in this GSP version (V1).");
			}

			Notifier(
				Etape:				EtapeProgression.VerificationHash, 
				NomDuFichier: NomInterne, 
				Valeur:				null, 
				Total:				_IndexCourant.Count, 
				Message:			"Vérification de l’empreinte…"
			);

			byte[] HashCalcule = Calculateur.Calculer(Donnees: BlocStocke, Algorithme: _Parametres.AlgorithmeHachage);

			if(!HashCalcule.SequenceEqual(second: Entree.Hachage))
				throw new GspValidationException();

			// Déchiffrement (ou pass-through)
			// On utilise ici le mode de cryptage configuré pour la LECTURE.
			Interface.Securite.CryptageInterface ProviderCryptage = CryptageRegistre.Obtenir(
				Type: _Parametres.TypeDeCryptage, 
				Mode: _Parametres.ModeDeCryptage
			);
			Notifier(
				Etape:				EtapeProgression.Decryptage, 
				NomDuFichier: NomInterne, 
				Valeur:				null, 
				Total:				_IndexCourant.Count, 
				Message:			ProviderCryptage.Nom
			);

			byte[] Cle = _Parametres.Cle;

			if(_Parametres.TypeDeCryptage == CryptageType.CleApi && Cle.Length != 32)
				throw new GspArgumentException(Message:
					"La clé API doit contenir 32 octets (AES-256) pour le mode CleApi.",
					Parametre: nameof(_Parametres));

			byte[] Compresse;

			try {
				Compresse = ProviderCryptage.Dechiffrer(Bloc: BlocStocke, Cle: Cle);
			}
			catch(GsValidationException Exception) {
				throw new GspValidationException(Message: Exception.Message, ExceptionInterne: Exception);
			}

			// Décompression : on prépare le pipeline streaming à partir des données compressées en mémoire.
			Interface.CompressionInterface ProviderCompression = CompressionRegistre.DepuisId(Entree.CompressionId);
			Notifier(
				Etape:				EtapeProgression.Decompression, 
				NomDuFichier: NomInterne, 
				Valeur:				null, 
				Total:				_IndexCourant.Count, 
				Message:			ProviderCompression.Nom
			);

			MemoryStream? FluxCompresse = new(buffer: Compresse, writable: false);
			Stream? FluxDecompresse = CreerFluxDecompression(FluxCompresse: FluxCompresse, CompressionId: Entree.CompressionId);

			long Attendu = Entree.TailleOriginale;
			int Total = _IndexCourant.Count;

			// On enveloppe pour compter les octets et déclencher Terminee à la fin de la lecture.
			return new FluxDeDecompressionStreaming(
				FluxInterne: FluxDecompresse, 
				LongueurAttendue: Attendu, 
				QuandTermine: BytesLus => {
					if(BytesLus != Attendu) {
						_Journalisation?.Avertissement(Message:
							$"[GSP] Taille décompressée inattendue pour '{NomInterne}' " +
							$"(attendu {Attendu}, obtenu {BytesLus}).");
					}

					Notifier(
						Etape:				EtapeProgression.Terminee, 
						NomDuFichier: NomInterne, 
						Valeur:				null, 
						Total:				Total, 
						Message:			"Lecture du fichier terminée (streaming)."
					);
				}
			);
		}

		/**
		 * <summary>
		 *   [FR] Extrait un fichier interne de l’archive ouverte vers un fichier de destination.  
		 *   [EN] Extracts an internal file from the opened archive to a destination file.
		 * </summary>
		 * <param name="NomInterne">
		 *	 [FR] Nom interne du fichier à extraire.
		 *	 [EN] Internal name of the file to extract.
		 * </param>
		 * <param name="Destination">
		 *	 [FR] Référence du fichier de destination.
		 *	 [EN] Reference of the destination file.
		 * </param>
		 **/
		public void Extraire(string NomInterne, FichierReference Destination) {

			ArgumentNullException.ThrowIfNull(argument: Destination);

			_Journalisation?.Info(Message: $"[GSP] {string.Format(Resources.ExtractionArchive, _ArchiveFichier?.NomComplet ?? string.Empty)}");

			try {

				using Stream? FluxDestination = _Stockage.OuvrirEcriture(Fichier: Destination, Ecraser: true);
				CopierDans(NomInterne: NomInterne, Destination: FluxDestination);
			}
			catch(GspValidationException Exception) {

				throw new GspValidationException(
					Message: string.Format(Resources.ErreurSommeControle, NomInterne),
					ExceptionInterne: Exception
				);
			}

			_Journalisation?.Info(Message: $"[GSP] {string.Format(Resources.FichierExtrait, NomInterne)}");
			_Journalisation?.Succes(Message: $"[GSP] {Resources.ExtractionTerminee}");
		}

		/**
		 * <summary>
		 *   [FR] Extrait un fichier interne de l’archive ouverte vers un répertoire de destination.  
		 *   [EN] Extracts an internal file from the opened archive to a destination directory.
		 * </summary>
		 * <param name="NomInterne">
		 *	 [FR] Nom interne du fichier à extraire.
		 *	 [EN] Internal name of the file to extract.
		 * </param>
		 * <param name="Destination">
		 *	 [FR] Référence du répertoire de destination.
		 *	 [EN] Reference of the destination directory.
		 * </param>
		 **/
		public void Extraire(string NomInterne, DossierReference Destination) {

			ArgumentNullException.ThrowIfNull(argument: Destination);

			// V1 : NomInterne est un nom simple (déjà validé à l’ajout).
			FichierReference? FichierCible = Destination.Combiner(Fragments: NomInterne);
			Extraire(NomInterne: NomInterne, Destination: FichierCible);
		}

		/**
		 * <summary>
		 *   [FR] Copie le contenu d’un fichier interne de l’archive ouverte vers un flux de destination.  
		 *   [EN] Copies the content of an internal file from the opened archive to a destination stream.
		 * </summary>
		 * <param name="NomInterne">
		 *	 [FR] Nom interne du fichier à copier.
		 *	 [EN] Internal name of the file to copy.
		 * </param>
		 * <param name="Destination">
		 *	 [FR] Flux de destination.
		 *	 [EN] Destination stream.
		 * </param>
		 **/
		public void CopierDans(string NomInterne, Stream Destination) {

			ArgumentNullException.ThrowIfNull(argument: Destination);

			if(!Destination.CanWrite)
				throw new GspOperationNonValideException(Message:	"Le flux de destination doit être inscriptible. / Destination stream must be writable.");

			using Stream? Source = LireStream(NomInterne: NomInterne);

			long TailleOriginale = ObtenirTailleOriginale(NomInterne);
			int TailleTampon = _Parametres.Streaming.EstConfigure
				? _Parametres.Streaming.TailleTampon
				: ParametresStreamingGsP.TailleTamponParDefaut;

			StreamingGsP.Copier(
				Source: Source,
				Destination: Destination,
				TailleTampon: TailleTampon,
				Progression: OctetsCopies => {
					if(_Parametres.Streaming.EstActif) {
						Notifier(
							Etape: EtapeProgression.EcritureBloc,
							NomDuFichier: NomInterne,
							Valeur: OctetsCopies,
							Total: TailleOriginale,
							Message: "Copie streaming du fichier…"
						);
					}
				}
			);
		}

		private long ObtenirTailleOriginale(string NomInterne) {

			if(_IndexCourant is null)
				return 0;

			EntreeIndex? Entree = _IndexCourant.FirstOrDefault(
				predicate: Fichier => string.Equals(
					a: Fichier.Nom,
					b: NomInterne,
					comparisonType: StringComparison.OrdinalIgnoreCase
				)
			);

			return Entree?.TailleOriginale ?? 0;
		}

		/**
		 * <summary>
		 *   [FR] Crée un flux de décompression basé sur l’identifiant de compression.  
		 *   [EN] Creates a decompression stream based on the compression identifier.
		 * </summary>
		 * <param name="FluxCompresse">
		 *	 [FR] Flux source compressé.
		 *	 [EN] Compressed source stream.
		 * </param>
		 * <param name="CompressionId">
		 *	 [FR] Identifiant de la méthode de compression.
		 *	 [EN] Identifier of the compression method.
		 * </param>
		 * <returns>
		 *	 [FR] Flux de décompression.
		 *	 [EN] Decompression stream.
		 * </returns>
		 **/
		private static Stream CreerFluxDecompression(Stream FluxCompresse, byte CompressionId) {

			return CompressionId switch {

				0 => FluxCompresse, // Aucun
				1 => new GZipStream(stream: FluxCompresse, mode: CompressionMode.Decompress, leaveOpen: false),
				2 => new DeflateStream(stream: FluxCompresse, mode: CompressionMode.Decompress, leaveOpen: false),
				3 => new BrotliStream(stream: FluxCompresse, mode: CompressionMode.Decompress, leaveOpen: false),
				_ => throw new GspFormatException(Message:
					$"Méthode de compression inconnue (id={CompressionId}). " +
					$"/ Unknown compression method (id={CompressionId})."
				)
			};
		}

		/**
		 * <summary>
		 *   [FR] Notifie la progression via les hooks configurés.  
		 *   [EN] Notifies progress via configured hooks.
		 * </summary>
		 * <param name="Etape">
		 *	 [FR] Étape de progression.
		 *	 [EN] Progression step.
		 * </param>
		 * <param name="NomDuFichier">
		 *	 [FR] Nom interne du fichier en cours (optionnel).
		 *	 [EN] Internal name of the current file (optional).
		 * </param>
		 * <param name="Valeur">
		 *	 [FR] Valeur actuelle (optionnelle).
		 *	 [EN] Current value (optional).
		 * </param>
		 * <param name="Total">
		 *	 [FR] Valeur totale (optionnelle).
		 *	 [EN] Total value (optional).
		 * </param>
		 * <param name="Message">
		 *	 [FR] Message de progression (optionnel).
		 *	 [EN] Progress message (optional).
		 * </param>
		 **/
		private void Notifier(EtapeProgression Etape, string? NomDuFichier, long? Valeur, long? Total, string? Message) {

			ProgressionEventArgs Args = new(
				Etape:				Etape, 
				NomDuFichier: NomDuFichier, 
				Valeur:				Valeur, 
				Total:				Total, 
				Message:			Message
			);

			_GestionnaireProgression?.Notifier(
				Etape:	 Etape, 
				Valeur:	 Valeur ?? 0L, 
				Total:	 Total ?? 0L, 
				Message: Message
			);
			_RelaiProgression?.Invoke(Args);
		}
	}
}
