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
   *   [FR] Implémentation du format GSP V2 (<see cref="VersionPack.V2"/>).  
   *   [EN] Implementation of the GSP V2 format (<see cref="VersionPack.V2"/>).
   * </summary>
   * <remarks>
   *   [FR]
   *   - Noms internes hiérarchiques autorisés (chemins internes, p.ex. <c>"Images/Logo.png"</c>).  
   *   - Les séparateurs sont normalisés en <c>'/'</c> et les segments <c>.</c>/<c>..</c> sont interdits.  
   *   - Pipeline actuel : <b>compresser → chiffrer → hacher</b> sur le bloc stocké.  
   *   - Modes de chiffrement supportés dans cette implémentation :  
   *     <see cref="CryptageType.Aucun"/>, <see cref="CryptageType.CleApi"/>, <see cref="CryptageType.MotDePasse"/>, <see cref="CryptageType.Combine"/>.  
   * 
   *   [EN]
   *   - Hierarchical internal names allowed (internal paths, e.g. <c>"Images/Logo.png"</c>).  
   *   - Separators are normalized to <c>'/'</c> and <c>.</c>/<c>..</c> segments are forbidden.  
   *   - Current pipeline: <b>compress → encrypt → hash</b> on the stored block.  
   *   - Supported encryption modes in this implementation:  
   *     <see cref="CryptageType.Aucun"/>, <see cref="CryptageType.CleApi"/>, <see cref="CryptageType.MotDePasse"/>, <see cref="CryptageType.Combine"/>.
   * </remarks>
   **/
	internal sealed class Version2 : FormatInterface {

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
		private readonly JournalInterface? _Journal;

		/** 
		 * <summary>
		 *   [FR] Interface de gestion de la progression.  
		 *   [EN] Progression management interface.
		 * </summary>
		 **/
		private readonly ProgressionInterface? _GestionnaireProgression;

		/** 
		 * <summary>
		 *   [FR] Relai d’événements de progression.  
		 *   [EN] Relay for progression events.
		 * </summary>
		 **/
		private readonly Action<ProgressionEventArgs>? _RelaiProgression;

		/** 
		 * <summary>
		 *   [FR] Liste des fichiers en attente pour la création d’un pack.  
		 *   [EN] List of files pending for pack creation.
		 * </summary>
		 **/
		private readonly List<FichierEnAttente> _FichiersEnAttente = [];

		/** 
		 * <summary>
		 *   [FR] Indique si une archive est ouverte.  
		 *   [EN] Indicates whether an archive is open.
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
		 *   [EN] Index of the entries of the opened archive.
		 * </summary>
		 **/
		private List<EntreeIndex>? _IndexCourant;

		/**
			* <summary>
			*   [FR] Version de format gérée par cette implémentation.  
			*   [EN] Format version handled by this implementation.
			* </summary>
			**/
		public VersionPack Version => VersionPack.V2;

		/**
		 * <summary>
		 *   [FR] Initialise une nouvelle instance de la classe <see cref="Version2"/>.  
		 *   [EN] Initializes a new instance of the <see cref="Version2"/> class.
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
		public Version2(Parametres Parametres, StockageInterface Stockage, JournalInterface? Journalisation, ProgressionInterface? Progression,
			Action<ProgressionEventArgs>? RelaiProgression) {

			_Parametres = Parametres ?? throw new ArgumentNullException(paramName: nameof(Parametres));

			if(_Parametres.Version != VersionPack.V2)
				throw new GspNonSupportesException(Message:
					$"Version2 ne gère que VersionPack.V2 (reçu: {_Parametres.Version}). " +
					$"/ Version2 only supports VersionPack.V2 (got: {_Parametres.Version})."
				);

			_Stockage = Stockage ?? throw new ArgumentNullException(paramName: nameof(Stockage));
			_Journal = Journalisation;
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

			string NomNormalise = NormaliserNomInterne(NomInterne: NomInterne);

			Meta ??= string.Empty;

			_FichiersEnAttente.RemoveAll(
				match: Fichier => string.Equals(
					a: Fichier.NomInterne, 
					b: NomNormalise, 
					comparisonType: StringComparison.OrdinalIgnoreCase
				)
			);

			FichierEnAttente Entree = new(Chemin: Source.NomComplet, Nom: NomNormalise, Metadonnees: Meta);
			_FichiersEnAttente.Add(item: Entree);

			_Journal?.Info(Message: $"[GSP] [V2] Fichier ajouté en attente : {NomNormalise}");
		}

		/**
		 * <summary>
		 *   [FR] Supprime un fichier de la liste d’attente pour la prochaine création de pack.  
		 *   [EN] Removes a file from the pending list for the next pack creation.
		 * </summary>
		 * <param name="NomInterne">
		 *	 [FR] Nom interne du fichier à supprimer.
		 *	 [EN] Internal name of the file to remove.
		 * </param>
		 * <returns>
		 *	 [FR] <see langword="true"/> si un fichier a été supprimé, sinon <see langword="false"/>.
		 *	 [EN] <see langword="true"/> if a file was removed, otherwise <see langword="false"/>.
		 * </returns>
		 **/
		public bool SupprimerFichierEnAttente(string NomInterne) {

			string NomNormalise = NormaliserNomInterne(NomInterne: NomInterne);

			int Supprimes = _FichiersEnAttente.RemoveAll(
				match: Fichier =>	string.Equals(
					a: Fichier.NomInterne, 
					b: NomNormalise, 
					comparisonType: StringComparison.OrdinalIgnoreCase
				)
			);

			if(Supprimes > 0)
				_Journal?.Info(Message: $"[GSP] [V2] Fichier en attente supprimé : {NomNormalise}");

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
			_Journal?.Info(Message: "[GSP] [V2] Liste des fichiers en attente vidée.");
		}

		/**
		 * <summary>
		 *   [FR] Crée une archive GSP V2 avec les fichiers en attente.  
		 *   [EN] Creates a GSP V2 archive with the pending files.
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

			byte[] CleEffective = ObtenirCleEffective();

			int NombreFichiers = _FichiersEnAttente.Count;

			_Journal?.Info(Message: $"[GSP] [V2] {string.Format(Resources.CreationArchive, FichierArchive.NomComplet)} ({NombreFichiers} fichier(s)).");
			Notifier(
				Etape:				EtapeProgression.Debut, 
				NomDuFichier: null, 
				Valeur:				0, 
				Total:				NombreFichiers,
				Message:			Resources.InitialisationArchive
			);

			EntreeIndex[]? EntreesIndex = new EntreeIndex[NombreFichiers];
			byte[][] BlocsStockes = new byte[NombreFichiers][];

			bool MultiThread = _Parametres.ModeExecution == ModeExecution.MultiThread && NombreFichiers > 1;

			if(MultiThread) {

				ParallelOptions? Options = new(){

					MaxDegreeOfParallelism = Environment.ProcessorCount
				};

				Parallel.For(fromInclusive: 0, toExclusive: NombreFichiers, parallelOptions: Options, body: Compteur => {

					FichierEnAttente? Entree = _FichiersEnAttente[Compteur];

					Notifier(
						Etape:				EtapeProgression.ParcoursFichiers, 
						NomDuFichier: Entree.NomInterne, 
						Valeur:				Compteur, 
						Total:				NombreFichiers, 
						Message:			"Préparation du fichier…"
					);

					byte[] Brut;
					using(Stream? FluxSource = _Stockage.OuvrirLecture(Chemin: Entree.CheminSource))
					using(MemoryStream? Tampon = new()) {

						FluxSource.CopyTo(destination: Tampon);
						Brut = Tampon.ToArray();
					}

					Interface.CompressionInterface ProviderCompression = CompressionRegistre.Obtenir(Mode: _Parametres.ModeDeCompression);
					Notifier(
						Etape:				EtapeProgression.Compression, 
						NomDuFichier: Entree.NomInterne, 
						Valeur:				Compteur, 
						Total:				NombreFichiers, 
						Message:			ProviderCompression.Nom
					);

					byte[] Compresse = ProviderCompression.Compresser(Donnees: Brut);

					Interface.Securite.CryptageInterface? ProviderCryptage = CryptageRegistre.Obtenir(
						Type: _Parametres.TypeDeCryptage,
						Mode: _Parametres.ModeDeCryptage
					);
					Notifier(
						Etape:				EtapeProgression.Cryptage, 
						NomDuFichier: Entree.NomInterne, 
						Valeur:				Compteur, 
						Total:				NombreFichiers, 
						Message:			ProviderCryptage.Nom
					);

					byte[] BlocStocke = ProviderCryptage.Chiffrer(Donnees: Compresse, Cle: CleEffective);

					Notifier(
						Etape:				EtapeProgression.Hachage, 
						NomDuFichier: Entree.NomInterne, 
						Valeur:				Compteur, 
						Total:				NombreFichiers, 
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

				for(int Compteur = 0; Compteur < NombreFichiers; Compteur++) {

					var Entree = _FichiersEnAttente[Compteur];

					Notifier(
						Etape:				EtapeProgression.ParcoursFichiers, 
						NomDuFichier: Entree.NomInterne, 
						Valeur:				Compteur, 
						Total:				NombreFichiers, 
						Message:			"Préparation du fichier…"
					);

					byte[] Brut;
					using(Stream? FluxSource = _Stockage.OuvrirLecture(Chemin: Entree.CheminSource))
					using(MemoryStream? Tampon = new()) {

						FluxSource.CopyTo(Tampon);
						Brut = Tampon.ToArray();
					}

					Interface.CompressionInterface ProviderCompression = CompressionRegistre.Obtenir(Mode: _Parametres.ModeDeCompression);
					Notifier(
						Etape:				EtapeProgression.Compression, 
						NomDuFichier: Entree.NomInterne,
						Valeur:				Compteur, 
						Total:				NombreFichiers, 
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
						Total:				NombreFichiers, 
						Message:			ProviderCryptage.Nom
					);

					byte[] BlocStocke = ProviderCryptage.Chiffrer(Donnees: Compresse, Cle: CleEffective);

					Notifier(
						Etape:				EtapeProgression.Hachage, 
						NomDuFichier: Entree.NomInterne, 
						Valeur:				Compteur, 
						Total:				NombreFichiers, 
						Message:			_Parametres.AlgorithmeHachage.ToString()
					);

					byte[] Empreinte = Calculateur.Calculer(Donnees: BlocStocke, Algorithme: _Parametres.AlgorithmeHachage);

					EntreeIndex EntreeIndex = new() {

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

					ModeSignatureGlobale = SignatureGlobaleActive ? _Parametres.ModeSignatureGlobale : SignatureGlobaleMode.Aucune,
					AlgorithmeSignatureGlobale = _Parametres.AlgorithmeSignatureGlobale,
					SignatureGlobale = SignatureGlobaleReservee
				};

				long PositionDebut = FluxSortie.Position;
				EnTete.Ecrire(Ecrivain: Ecrivain, EnTete: _EnTete);

				// début du payload (index + blocs)
				long DecalageChargeUtile = FluxSortie.Position;

				Notifier(
					Etape: EtapeProgression.PatchIndex, 
					NomDuFichier: null, 
					Valeur: 0, 
					Total: EntreesIndex.Length, 
					Message: "Écriture de l’index (V2)…"
				);

				foreach(EntreeIndex? EntreeIndex in EntreesIndex) {

					EntreeIndex.Ecrire(Ecrivain: Ecrivain, Entree: EntreeIndex);
				}

				for(int Compteur = 0; Compteur < EntreesIndex.Length; Compteur++) {

					EntreeIndex? EntreeIndex = EntreesIndex[Compteur];
					byte[] BlocStocke = BlocsStockes[Compteur];

					Notifier(
						Etape:				EtapeProgression.EcritureBloc, 
						NomDuFichier: EntreeIndex.Nom, 
						Valeur:				Compteur, 
						Total:				EntreesIndex.Length, 
						Message:			"Écriture du bloc…"
					);

					long DecalageBloc = FluxSortie.Position;

					EntreeIndex.MettreAJourDecalageCorrectif(Ecrivain: Ecrivain, Entree: EntreeIndex, DecalageReel: DecalageBloc);

					Ecrivain.Write(value: BlocStocke.LongLength);
					Ecrivain.Write(buffer: BlocStocke);

					_Journal?.Info(Message: $"[GSP] [V2] {string.Format(Resources.FichierAjoute, EntreeIndex.Nom, EntreeIndex.TailleOriginale)}");
				}

				long TailleTotale = FluxSortie.Length;
				_EnTete.TailleDuFichier = TailleTotale;

				// ----------------------------------------------------------------
				// Signature globale (hash / HMAC) éventuelle sur [index+blocs]
				// ----------------------------------------------------------------
				if(_Parametres.ActiverSignatureGlobale && _Parametres.ModeSignatureGlobale != SignatureGlobaleMode.Aucune) {

					long LongueurChargeUtile = TailleTotale - DecalageChargeUtile;

					byte[] CleHmac = [];
					if(_Parametres.ModeSignatureGlobale == SignatureGlobaleMode.Hmac) {

						// On privilégie une clé dédiée, sinon clé effective V2.
						CleHmac = (_Parametres.CleSignatureGlobale is { Length: > 0 }) ? _Parametres.CleSignatureGlobale : ObtenirCleEffective();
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

				FluxSortie.Position = PositionDebut;
				EnTete.Ecrire(Ecrivain: Ecrivain, EnTete: _EnTete);

				Ecrivain.Flush();
			}

			Notifier(
				Etape:				EtapeProgression.Finalisation, 
				NomDuFichier: null, 
				Valeur:				NombreFichiers, 
				Total:				NombreFichiers,
				Message:			Resources.CreationArchiveTerminee
			);
			Notifier(
				Etape:				EtapeProgression.Terminee, 
				NomDuFichier: null, 
				Valeur:				NombreFichiers, 
				Total:				NombreFichiers, 
				Message:			"Opération V2 terminée."
			);
			_Journal?.Succes(Message: $"[GSP] [V2] {Resources.CreationArchiveTerminee}");
		}

		/**
		 * <summary>
		 *   [FR] Ouvre une archive GSP V2 existante.  
		 *   [EN] Opens an existing GSP V2 archive.
		 * </summary>
		 * <param name="FichierArchive">
		 *	 [FR] Référence du fichier d’archive à ouvrir.
		 *	 [EN] Reference of the archive file to open.
		 * </param>
		 **/
		public void Ouvrir(FichierReference FichierArchive) {

			ArgumentNullException.ThrowIfNull(argument: FichierArchive);

			_Journal?.Info(Message: $"[GSP] [V2] Ouverture de l’archive : {FichierArchive.NomComplet}");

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

				if(_EnTete.Version != VersionPack.V2)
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

				// Vérification éventuelle de la signature globale
				if(_Parametres.ActiverSignatureGlobale &&
					 _EnTete.ModeSignatureGlobale != SignatureGlobaleMode.Aucune &&
					 _EnTete.SignatureGlobale is { Length: > 0 }) {

					long LongueurChargeUtile = Flux.Length - DecalageChargeUtile;

					byte[] CleHmac = [];
					if(_EnTete.ModeSignatureGlobale == SignatureGlobaleMode.Hmac) {

						CleHmac = (_Parametres.CleSignatureGlobale is { Length: > 0 }) ? _Parametres.CleSignatureGlobale : ObtenirCleEffective();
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
				Message:			"Archive V2 ouverte."
			);
		}

		/**
		 * <summary>
		 *   [FR] Ferme l’archive GSP V2 ouverte.  
		 *   [EN] Closes the opened GSP V2 archive.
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
		 *   [FR] Liste les fichiers contenus dans l’archive GSP V2 ouverte.  
		 *   [EN] Lists the files contained in the opened GSP V2 archive.
		 * </summary>
		 * <returns>
		 *	 [FR] Liste des fichiers internes avec leurs tailles originale et compressée.
		 *	 [EN] List of internal files with their original and compressed sizes.
		 * </returns>
		 **/
		public IReadOnlyList<(string NomInterne, long TailleOriginale, long TailleCompressee)> Lister() {

			if(!_ArchiveOuverte || _IndexCourant is null)
				throw new GspOperationNonValideException(Message: "Aucune archive V2 n’est ouverte. Appelez Ouvrir(...) avant Lister().");

			if(_Journal is not null) {

				_Journal.Info(Message: $"[GSP] [V2] {string.Format(Resources.ListeFichiersArchive, _ArchiveFichier?.NomComplet ?? string.Empty)}");

				foreach(EntreeIndex Fichier in _IndexCourant) {

					_Journal.Info(Message: $"[GSP] [V2] {string.Format(Resources.FichierTrouve, Fichier.Nom)}");
				}
			}

			return _IndexCourant.Select(
				selector: Fichier => (
					Nom: Fichier.Nom, 
					TailleOriginale: Fichier.TailleOriginale, 
					TailleCompressee: Fichier.TailleCompressee
				)
			).ToList();
		}

		/**
		 * <summary>
		 *   [FR] Lit un fichier interne de l’archive GSP V2 ouverte et retourne son contenu sous forme de tableau d’octets.  
		 *   [EN] Reads an internal file from the opened GSP V2 archive and returns its content as a byte array.
		 * </summary>
		 * <param name="NomInterne">
		 *	 [FR] Nom interne du fichier à lire.
		 *	 [EN] Internal name of the file to read.
		 * </param>
		 * <returns>
		 *	 [FR] Contenu du fichier lu sous forme de tableau d’octets.
		 *	 [EN] Content of the read file as a byte array.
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
		 *   [FR] Lit un fichier interne de l’archive GSP V2 ouverte et retourne son contenu sous forme de flux.  
		 *   [EN] Reads an internal file from the opened GSP V2 archive and returns its content as a stream.
		 * </summary>
		 * <param name="NomInterne">
		 *	 [FR] Nom interne du fichier à lire.
		 *	 [EN] Internal name of the file to read.
		 * </param>
		 * <returns>
		 *	 [FR] Flux de lecture du contenu du fichier.
		 *	 [EN] Read stream of the file content.
		 * </returns>
		 **/
		public Stream LireStream(string NomInterne) {

			if(!_ArchiveOuverte || _IndexCourant is null || _ArchiveFichier is null)
				throw new GspOperationNonValideException(Message: "Aucune archive V2 n’est ouverte. Appelez Ouvrir(...) avant Lire().");

			string NomNormalise = NormaliserNomInterne(NomInterne: NomInterne);

			EntreeIndex? Entree = _IndexCourant.FirstOrDefault(
				predicate: Fichier =>	string.Equals(
					a: Fichier.Nom, 
					b: NomNormalise, 
					comparisonType: StringComparison.OrdinalIgnoreCase
				)
			) ?? throw new GspFichierIntrouvableException(Message: $"Le fichier interne '{NomNormalise}' est introuvable dans l’archive V2.");

			_Journal?.Info(Message: $"[GSP] [V2] Lecture (streaming) du fichier interne : {NomNormalise}");

			Notifier(
				Etape:				EtapeProgression.LectureBloc, 
				NomDuFichier: NomNormalise, 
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
					throw new GspFormatException(Message: "Bloc GSP V2 invalide (taille négative ou trop grande).");

				BlocStocke = Lecteur.ReadBytes(count: (int)LongueurBloc);
				if(BlocStocke.LongLength != LongueurBloc)
					throw new GspFormatException(Message: "Bloc GSP V2 tronqué (taille différente de celle annoncée).");
			}

			byte[] CleEffective = ObtenirCleEffective();

			Notifier(
				Etape:				EtapeProgression.VerificationHash, 
				NomDuFichier: NomNormalise, 
				Valeur:				null, 
				Total:				_IndexCourant.Count, 
				Message:			"Vérification de l’empreinte…"
			);

			byte[] HashCalcule = Calculateur.Calculer(Donnees: BlocStocke, Algorithme: _Parametres.AlgorithmeHachage);

			if(!HashCalcule.SequenceEqual(second: Entree.Hachage))
				throw new GspValidationException();

			Interface.Securite.CryptageInterface ProviderCryptage = CryptageRegistre.Obtenir(
				Type: _Parametres.TypeDeCryptage,
				Mode: _Parametres.ModeDeCryptage
			);
			Notifier(
				Etape:				EtapeProgression.Decryptage, 
				NomDuFichier: NomNormalise, 
				Valeur:				null, 
				Total:				_IndexCourant.Count, 
				Message:			ProviderCryptage.Nom
			);

			byte[] Compresse;

			try {
				Compresse = ProviderCryptage.Dechiffrer(Bloc: BlocStocke, Cle: CleEffective);
			}
			catch(GsValidationException Exception) {
				throw new GspValidationException(Message: Exception.Message, ExceptionInterne: Exception);
			}

			Interface.CompressionInterface ProviderCompression = CompressionRegistre.DepuisId(Id: Entree.CompressionId);
			Notifier(
				Etape:				EtapeProgression.Decompression, 
				NomDuFichier: NomNormalise, 
				Valeur:				null, 
				Total:				_IndexCourant.Count, 
				Message:			ProviderCompression.Nom
			);

			MemoryStream? FluxCompresse = new(buffer: Compresse, writable: false);
			Stream? FluxDecompresse = CreerFluxDecompression(FluxCompresse: FluxCompresse, CompressionId: Entree.CompressionId);

			long Attendu = Entree.TailleOriginale;
			int Total = _IndexCourant.Count;

			return new FluxDeDecompressionStreaming(
				FluxInterne: FluxDecompresse, 
				LongueurAttendue: Attendu,
				QuandTermine: BytesLus => {	
					if(BytesLus != Attendu) {
						_Journal?.Avertissement(Message:
							$"[GSP] [V2] Taille décompressée inattendue pour '{NomNormalise}' " +
							$"(attendu {Attendu}, obtenu {BytesLus}).");
					}

					Notifier(
						Etape:				EtapeProgression.Terminee, 
						NomDuFichier: NomNormalise, 
						Valeur:				null, 
						Total:				Total, 
						Message:			"Lecture du fichier V2 terminée (streaming)."
					);
				}
			);
		}

		/**
		 * <summary>
		 *   [FR] Extrait un fichier interne de l’archive GSP V2 ouverte vers un fichier de destination.  
		 *   [EN] Extracts an internal file from the opened GSP V2 archive to a destination file.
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

			_Journal?.Info(Message: $"[GSP] [V2] {string.Format(Resources.ExtractionArchive, _ArchiveFichier?.NomComplet ?? string.Empty)}");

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

			_Journal?.Info(Message: $"[GSP] [V2] {string.Format(Resources.FichierExtrait, NomInterne)}");
			_Journal?.Succes(Message: $"[GSP] [V2] {Resources.ExtractionTerminee}");
		}

		/**
		 * <summary>
		 *   [FR] Extrait un fichier interne de l’archive GSP V2 ouverte vers un répertoire de destination.  
		 *   [EN] Extracts an internal file from the opened GSP V2 archive to a destination directory.
		 * </summary>
		 * <param name="NomInterne">
		 *	 [FR] Nom interne du fichier à extraire.
		 *	 [EN] Internal name of the file to extract.
		 * </param>
		 * <param name="RepertoireDestination">
		 *	 [FR] Référence du répertoire de destination.
		 *	 [EN] Reference of the destination directory.
		 * </param>
		 **/
		public void Extraire(string NomInterne, DossierReference RepertoireDestination) {

			ArgumentNullException.ThrowIfNull(argument: RepertoireDestination);

			string NomNormalise = NormaliserNomInterne(NomInterne: NomInterne);
			string[] Segments = NomNormalise.Split(separator: '/', options: StringSplitOptions.RemoveEmptyEntries);
			FichierReference? FichierCible = RepertoireDestination.Combiner(Fragments: Segments);

			Extraire(NomInterne: NomNormalise, Destination: FichierCible);
		}

		/**
		 * <summary>
		 *   [FR] Copie le contenu d’un fichier interne de l’archive GSP V2 ouverte vers un flux de destination.  
		 *   [EN] Copies the content of an internal file from the opened GSP V2 archive to a destination stream.
		 * </summary>
		 * <param name="NomInterne">
		 *	 [FR] Nom interne du fichier à copier.
		 *	 [EN] Internal name of the file to copy.
		 * </param>
		 * <param name="Destination">
		 *	 [FR] Flux de destination.
		 *	 [EN] Destination stream.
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
		 *   [FR] Crée un flux de décompression selon l’identifiant de la méthode de compression.  
		 *   [EN] Creates a decompression stream according to the compression method identifier.
		 * </summary>
		 * <param name="FluxCompresse">
		 *	 [FR] Flux des données compressées.
		 *	 [EN] Stream of compressed data.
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

				0 => FluxCompresse,
				1 => new GZipStream(stream: FluxCompresse, mode: CompressionMode.Decompress, leaveOpen: false),
				2 => new DeflateStream(stream: FluxCompresse, mode: CompressionMode.Decompress, leaveOpen: false),
				3 => new BrotliStream(stream: FluxCompresse, mode: CompressionMode.Decompress, leaveOpen: false),
				_ => throw new GspFormatException(Message:
					$"Méthode de compression inconnue (id={CompressionId}). " +
					$"/ Unknown compression method (id={CompressionId}).")
			};
		}

		/**
		 * <summary>
		 *   [FR] Normalise un nom interne de fichier.  
		 *   [EN] Normalizes an internal file name.
		 * </summary>
		 * <param name="NomInterne">
		 *	 [FR] Nom interne à normaliser.
		 *	 [EN] Internal name to normalize.
		 * </param>
		 * <returns>
		 *	 [FR] Nom interne normalisé.
		 *	 [EN] Normalized internal name.
		 * </returns>
		 **/
		private static string NormaliserNomInterne(string NomInterne) {

			return ValidateurGsP.NormaliserNomInterne(VersionPack.V2, NomInterne);
		}

		/**
		 * <summary>
		 *   [FR] Obtient la clé effective selon le mode de chiffrement.  
		 *   [EN] Obtains the effective key according to the encryption mode.
		 * </summary>
		 * <returns>
		 *	 [FR] Clé effective sous forme de tableau d’octets.
		 *	 [EN] Effective key as a byte array.
		 * </returns>
		 **/
		private byte[] ObtenirCleEffective() {

			switch(_Parametres.TypeDeCryptage) {

				case CryptageType.Aucun:
				return [];

				case CryptageType.CleApi: {

					byte[] Cle = _Parametres.Cle;
					if(Cle.Length != 32)
						throw new GspArgumentException(
							Message: "La clé API doit contenir 32 octets (AES-256) pour le mode CleApi.",
							Parametre: nameof(_Parametres)
						);

					return Cle;
				}

				case CryptageType.MotDePasse: {

					if(string.IsNullOrEmpty(_Parametres.MotDePasse))
						throw new GspArgumentException(
							Message: "Le mot de passe ne peut pas être vide pour le mode MotDePasse. " +
							"/ Password cannot be empty for MotDePasse mode.",
							Parametre: nameof(_Parametres));

					return Encoding.UTF8.GetBytes(s: _Parametres.MotDePasse);
				}

				case CryptageType.Combine: {

					var CleApi = _Parametres.Cle;
					if(CleApi.Length != 32)
						throw new GspArgumentException(
							Message: "La clé API doit contenir 32 octets (AES-256) pour le mode Combine. " +
							"/ API key must be 32 bytes (AES-256) for Combine mode.",
							Parametre: nameof(_Parametres));

					if(string.IsNullOrEmpty(value: _Parametres.MotDePasse))
						throw new GspArgumentException(
							Message: "Le mot de passe ne peut pas être vide pour le mode Combine. " +
							"/ Password cannot be empty for Combine mode.",
							Parametre: nameof(_Parametres));

					byte[] MotBytes = Encoding.UTF8.GetBytes(s: _Parametres.MotDePasse);
					byte[] Combine = new byte[CleApi.Length + MotBytes.Length];

					Buffer.BlockCopy(src: CleApi, srcOffset: 0, dst: Combine, dstOffset: 0, count: CleApi.Length);
					Buffer.BlockCopy(src: MotBytes, srcOffset: 0, dst: Combine, dstOffset: CleApi.Length, count: MotBytes.Length);

					return Combine;
				}

				default: {

					var Mode = _Parametres.TypeDeCryptage;
					throw new GspNonSupportesException(Message:
						$"Mode de chiffrement '{Mode}' non supporté dans cette implémentation de GSP V2. " +
						$"/ Encryption mode '{Mode}' is not supported in this GSP V2 implementation.");
				}
			}
		}

		/** 
		 * <summary>
		 *   [FR] Notifie la progression via l’interface et le relai d’événements.  
		 *   [EN] Notifies progression via the interface and event relay.
		 * </summary>
		 * <param name="Etape">
		 *   [FR] Étape actuelle de la progression.  
		 *   [EN] Current step of the progression.
		 * </param>
		 * <param name="NomDuFichier">
		 *   [FR] Nom interne du fichier en cours de traitement (le cas échéant).  
		 *   [EN] Internal name of the file being processed (if applicable).
		 * </param>
		 * <param name="Valeur">
		 *   [FR] Valeur actuelle de la progression (le cas échéant).  
		 *   [EN] Current value of the progression (if applicable).
		 * </param>
		 * <param name="Total">
		 *   [FR] Valeur totale de la progression (le cas échéant).  
		 *   [EN] Total value of the progression (if applicable).
		 * </param>
		 * <param name="Message">
		 *   [FR] Message associé à l’étape de progression (le cas échéant).  
		 *   [EN] Message associated with the progression step (if applicable).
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
			_RelaiProgression?.Invoke(obj: Args);
		}
	}
}
