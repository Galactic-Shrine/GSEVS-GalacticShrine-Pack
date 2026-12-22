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
using System.Text;
using GalacticShrine.GsP.Configuration;
using GalacticShrine.Enumeration.GsP;
using GalacticShrine.Evenements.GsP;
using GalacticShrine.Exceptions.GsP;
using GalacticShrine.Interface.GsP;
using GalacticShrine.Outils.Stockage.GsP;
using GalacticShrine.Services.GsP;
using GalacticShrine.Stockage.GsP;

using static GalacticShrine.Enumeration.GsP.VersionPack;

namespace GalacticShrine.GsP {

	  /**
     * <summary>
     *   [FR] Façade haut niveau pour la gestion des archives GSP (toutes versions).  
     *        Route en interne vers un gestionnaire de format dédié (<b><see cref="Version1"/></b>, <b><see cref="Version2"/></b>).
     *   [EN] High-level facade for managing GSP archives (all versions).  
     *        Internally routes to a dedicated format handler (<b><see cref="Version1"/></b>, <b><see cref="Version2"/></b>).
     * </summary>
     * <remarks>
     *   [FR] La version de format est déterminée par <see cref="Parametres.Version"/> :  
     *        <list type="bullet">
     *          <item><description><b><see cref="Enumeration.VersionPack.V1"/></b> : noms internes à la racine uniquement (pas de chemins).</description></item>
     *          <item><description><b><see cref="Enumeration.VersionPack.V2"/></b> : noms internes hiérarchiques normalisés (chemins internes).</description></item>
     *        </list>
     *        Lors de l’ouverture d’une archive existante, si <see cref="Parametres.Version"/> vaut <c>Inconnue</c>,
     *        la version est automatiquement détectée à partir de l’en-tête binaire du pack.
     *   [EN] The format version is driven by <see cref="Parametres.Version"/>:  
     *        <list type="bullet">
     *          <item><description><b><see cref="Enumeration.VersionPack.V1"/></b>: root-only internal names (no paths).</description></item>
     *          <item><description><b><see cref="Enumeration.VersionPack.V2"/></b>: normalized hierarchical internal names (paths).</description></item>
     *        </list>
     *        When opening an existing archive, if <see cref="Parametres.Version"/> is <c>Inconnue</c>,
     *        the version is automatically detected from the pack binary header.
     * </remarks>
     **/
    public sealed class ArchiveGsP : IDisposable {

    /**
     * <summary>
     *   [FR] Paramètres de configuration de l’archive GSP.  
     *   [EN] Configuration parameters of the GSP archive.
     * </summary>
     **/
		public Parametres Parametres { get; }

		/**
     * <summary>
     *   [FR] Couche de stockage effective utilisée par la façade (et les gestionnaires V1/V2).  
     *   [EN] Effective storage layer used by the facade (and V1/V2 handlers).
     * </summary>
     **/
		private readonly StockageInterface _Stockage;

		/**
     * <summary>
     *   [FR] Journalisation optionnelle associée à cette façade.  
     *   [EN] Optional logging associated with this facade.
     * </summary>
     **/
		private readonly JournalInterface? _Journal;

		/**
     * <summary>
     *   [FR] Hook de progression optionnel.  
     *   [EN] Optional progress hook.
     * </summary>
     **/
		private readonly ProgressionInterface? _ProgressionHook;

		/**
     * <summary>
     *   [FR] Gestionnaire de format GSP (V1 ou V2).  
     *        Peut être initialisé immédiatement (création) ou après détection de version (ouverture).  
     *   [EN] GSP format handler (V1 or V2).  
     *        May be initialized eagerly (creation) or after version detection (open).
     * </summary>
     **/
		private FormatInterface? _Format;

		/**
     * <summary>
     *   [FR] Accès sécurisé au gestionnaire de format interne.  
     *   [EN] Safe access to the internal format handler.
     * </summary>
     **/
		private FormatInterface Format => _Format ?? throw new InvalidOperationException(
			"Le gestionnaire de format GSP n’est pas initialisé. " +
			"Pour ouvrir une archive existante, appelez Ouvrir(...) (Parametres.Version peut être 'Inconnue' pour auto-détection). " +
			"Pour créer une archive, initialisez Parametres.Version à V1 ou V2."
		);

		/**
     * <summary>
     *   [FR] Événement de progression exposé au consommateur (création/lecture).  
     *   [EN] Progress event exposed to the consumer (creation/read).
     * </summary>
     **/
		public event EventHandler<ProgressionEventArgs>? Progression;

		/**
     * <summary>
     *   [FR] Initialise une nouvelle instance de la façade GSP.  
     *   [EN] Initializes a new instance of the GSP facade.
     * </summary>
     * <param name="Parametres">
     *   [FR] Paramètres GSP (version, compression, hachage, cryptage, etc.).  
     *   [EN] GSP parameters (version, compression, hashing, encryption, etc.).
     * </param>
     * <param name="Stockage">
     *   [FR] Couche de stockage typée (optionnelle, défaut : <see cref="StockageSysteme"/>).  
     *   [EN] Typed storage layer (optional, default: <see cref="StockageSysteme"/>).
     * </param>
     * <param name="Journal">
     *   [FR] Journalisation optionnelle.  
     *   [EN] Optional logging.
     * </param>
     * <param name="Progression">
     *   [FR] Hook de progression optionnel.  
     *   [EN] Optional progress hook.
     * </param>
     * <exception cref="ArgumentNullException">
     *   [FR] Levée si <paramref name="Parametres"/> est nul.  
     *   [EN] Thrown if <paramref name="Parametres"/> is null.
     * </exception>
     * <exception cref="GspNonSupportesException">
     *   [FR] Levée si la version demandée n’est pas supportée lors de la création du gestionnaire.  
     *   [EN] Thrown if the requested version is not supported when creating the handler.
     * </exception>
     **/
		public ArchiveGsP(Parametres Parametres, StockageInterface? Stockage = null, JournalInterface? Journal = null, 
      ProgressionInterface? Progression = null) {
      
      this.Parametres = Parametres ?? throw new ArgumentNullException(nameof(Parametres));

			_Stockage = Stockage ?? new StockageSysteme();
			_Journal = Journal;
			_ProgressionHook = Progression;

			/**
       * [FR] Si la version est déjà connue (V1 ou V2), on instancie immédiatement le gestionnaire.  
       *      Si la version est <c>Inconnue</c>, on déférera l’instanciation à l’ouverture de l’archive
       *      après détection automatique par entête.  
       * [EN] If the version is already known (V1 or V2), we eagerly create the handler.  
       *      If the version is <c>Inconnue</c>, handler creation is deferred until the archive is
       *      opened and the version is detected from the header.
       **/
		  if(this.Parametres.Version != Inconnue) {

				_Format = CreerGestionnaireFormat();
			}
		}

		/**
		 * <summary>
     *   [FR] Crée une instance concrète de gestionnaire de format GSP selon <see cref="Parametres.Version"/>.  
     *   [EN] Creates a concrete GSP format handler instance based on <see cref="Parametres.Version"/>.
     * </summary>
     * <returns>
     *   [FR] Instance de <see cref="FormatInterface"/> correspondant à la version demandée.  
     *   [EN] <see cref="FormatInterface"/> instance corresponding to the requested version.
     * </returns>
     * <exception cref="GspNonSupportesException">
     *   [FR] Levée si la version demandée n’est pas supportée.  
     *   [EN] Thrown if the requested version is not supported.
     * </exception>
     **/
		private FormatInterface CreerGestionnaireFormat() => this.Parametres.Version switch {

			/**
       * [FR] Version 1 du format GSP (noms internes plats, à la racine).  
       * [EN] GSP format version 1 (flat internal names, at root).
       **/
			V1 => new Version1(this.Parametres, _Stockage, _Journal, _ProgressionHook, RelayerProgression),

			/**
       * [FR] Version 2 du format GSP (noms internes hiérarchiques, avec chemins).  
       * [EN] GSP format version 2 (hierarchical internal names, with paths).
       **/
			V2 => new Version2(this.Parametres, _Stockage, _Journal, _ProgressionHook, RelayerProgression),

			/**
       * [FR] Version non supportée.  
       * [EN] Unsupported version.
       **/
			Inconnue or _ => throw new GspNonSupportesException(
        $"Version de pack '{this.Parametres.Version}' non supportée. " +
        $"/ Pack version '{this.Parametres.Version}' is not supported."
      )
		};

		/**
     * <summary>
     *   [FR] Ajoute un fichier à la liste en attente pour la prochaine création de pack.  
     *   [EN] Adds a file to the pending list for the next pack creation.
     * </summary>
     **/
		public void Ajouter(FichierReference Source, string NomInterne, string Meta = "")  => Format.Ajouter(Source, NomInterne, Meta);

		/**
     * <summary>
     *   [FR] Supprime un fichier de la liste des fichiers en attente (alias de <see cref="SupprimerFichierEnAttente"/>).  
     *   [EN] Removes a file from the pending list (alias of <see cref="SupprimerFichierEnAttente"/>).
     * </summary>
     **/
		public bool Supprimer(string NomInterne) => SupprimerFichierEnAttente(NomInterne);

		/**
     * <summary>
     *   [FR] Supprime un fichier de la liste des fichiers en attente.  
     *   [EN] Removes a file from the pending list.
     * </summary>
     **/
		public bool SupprimerFichierEnAttente(string NomInterne) => Format.SupprimerFichierEnAttente(NomInterne);

		/**
     * <summary>
     *   [FR] Vide la liste des fichiers en attente.  
     *   [EN] Clears the list of pending files.
     * </summary>
     **/
		public void ViderFichiersEnAttente() => Format.ViderFichiersEnAttente();

		/**
     * <summary>
     *   [FR] Crée une archive GSP (V1 ou V2 selon <see cref="Parametres.Version"/>).  
     *   [EN] Creates a GSP archive (V1 or V2 depending on <see cref="Parametres.Version"/>).
     * </summary>
     * <param name="FichierArchive">
     *   [FR] Fichier cible de l’archive.  
     *   [EN] Target archive file.
     * </param>
     * <param name="NomPack">
     *   [FR] Nom logique du pack.  
     *   [EN] Logical pack name.
     * </param>
     * <param name="Createur">
     *   [FR] Nom du créateur.  
     *   [EN] Creator name.
     * </param>
     * <param name="MetaDonnees">
     *   [FR] Métadonnées globales (réservation pour V2+).  
     *   [EN] Global metadata (reserved for V2+).
     * </param>
     **/
		public void Creer(FichierReference FichierArchive, string NomPack, string Createur, string MetaDonnees = "") 
      => Format.Creer(FichierArchive, NomPack, Createur, MetaDonnees);

		/**
     * <summary>
     *   [FR] Ouvre une archive GSP existante.  
     *        Si <see cref="Parametres.Version"/> vaut <c><see cref="VersionPack.Inconnue"/></c>, la version est d’abord
     *        détectée à partir de l’en-tête binaire, puis le gestionnaire V1/V2 correspondant
     *        est instancié avant l’ouverture.  
     *   [EN] Opens an existing GSP archive.  
     *        If <see cref="Parametres.Version"/> is <c><see cref="VersionPack.Inconnue"/></c>, the version is first detected
     *        from the binary header, then the corresponding V1/V2 handler is created before opening.
     * </summary>
     **/
		public void Ouvrir(FichierReference FichierArchive) {

			ArgumentNullException.ThrowIfNull(FichierArchive);

			// Auto-détection par entête si la version n’est pas renseignée.
			if(this.Parametres.Version == Inconnue || _Format is null) {

				VersionPack VersionDetectee = DetecterVersionDepuisEntete(FichierArchive);

				// On aligne les paramètres sur la version réelle du pack.
				this.Parametres.Version = VersionDetectee;

				// (Ré)instanciation du gestionnaire concret V1/V2.
				_Format = CreerGestionnaireFormat();
			}

			Format.Ouvrir(FichierArchive);
		}

		/**
     * <summary>
     *   [FR] Ferme l’archive actuellement ouverte.  
     *   [EN] Closes the currently opened archive.
     * </summary>
     **/
		public void Fermer() => _Format?.Fermer();

		/**
     * <summary>
     *   [FR] Liste les fichiers présents dans l’archive ouverte.  
     *   [EN] Lists the files present in the opened archive.
     * </summary>
     * <returns>
     *   [FR] Collection en lecture seule (NomInterne, TailleOriginale, TailleCompressee).  
     *   [EN] Read-only collection (NomInterne, TailleOriginale, TailleCompressee).
     * </returns>
     **/
		public IReadOnlyList<(string NomInterne, long TailleOriginale, long TailleCompressee)> Lister() => Format.Lister();

		/**
     * <summary>
     *   [FR] Lit en mémoire le contenu d’un fichier interne.  
     *   [EN] Reads the content of an internal file into memory.
     * </summary>
     **/
		public byte[] Lire(string NomInterne) => Format.Lire(NomInterne);

		/**
     * <summary>
     *   [FR] Lit le contenu d’un fichier interne sous forme de flux.  
     *   [EN] Reads the content of an internal file as a stream.
     * </summary>
     * <remarks>
     *   [FR] Le flux retourné doit être disposé par l’appelant.  
     *   [EN] The returned stream must be disposed by the caller.
     * </remarks>
     **/
		public Stream LireStream(string NomInterne) => Format.LireStream(NomInterne);

		/**
     * <summary>
     *   [FR] Extrait un fichier interne vers le répertoire de sortie par défaut
     *        défini dans <see cref="Parametres.CheminDeSortie"/>.  
     *   [EN] Extracts an internal file to the default output directory defined
     *        in <see cref="Parametres.CheminDeSortie"/>.
     * </summary>
     * <param name="NomInterne">
     *   [FR] Nom interne du fichier dans l’archive GSP.  
     *   [EN] Internal file name in the GSP archive.
     * </param>
     * <exception cref="GspOperationNonValideException">
     *   [FR] Levée si aucun répertoire de sortie par défaut n’est configuré.  
     *   [EN] Thrown if no default output directory is configured.
     * </exception>
     **/
		public void Extraire(string NomInterne) {

			if(Parametres.CheminDeSortie is null)
				throw new GspOperationNonValideException(
					"Aucun répertoire de sortie par défaut n’est configuré (Parametres.CheminDeSortie). " +
					"/ No default output directory is configured (Parametres.CheminDeSortie).");

			/**
			 * [FR] Extrait vers le répertoire de sortie par défaut.  
			 *      V1 : NomInterne est toujours plat (pas d’arborescence).
			 *      V2 : le gestionnaire crée l’arborescence à partir du nom interne hiérarchique.
       * [EN] Extracts to the default output directory.
       *      V1: NomInterne is always flat (no hierarchy).
       *      V2: the handler creates the hierarchy from the hierarchical internal name.
       **/
			Format.Extraire(NomInterne, Parametres.CheminDeSortie!);
		}

		/**
     * <summary>
     *   [FR] Extrait un fichier interne vers un fichier de destination exact.  
     *   [EN] Extracts an internal file to a specific destination file.
     * </summary>
     **/
		public void Extraire(string NomInterne, FichierReference Destination) => Format.Extraire(NomInterne, Destination);

		/**
     * <summary>
     *   [FR] Extrait un fichier interne vers un répertoire, en conservant son nom logique.  
     *   [EN] Extracts an internal file to a directory, keeping its logical name.
     * </summary>
     **/
		public void Extraire(string NomInterne, DossierReference RepertoireDestination) => Format.Extraire(NomInterne, RepertoireDestination);

		/**
     * <summary>
     *   [FR] Copie le contenu d’un fichier interne dans un flux de destination.  
     *   [EN] Copies the content of an internal file into a destination stream.
     * </summary>
     **/
		public void CopierDans(string NomInterne, Stream destination) => Format.CopierDans(NomInterne, destination);

		/**
     * <summary>
     *   [FR] Détecte la version du pack GSP à partir de l’en-tête binaire.  
     *   [EN] Detects the GSP pack version from the binary header.
     * </summary>
     * <param name="FichierArchive">
     *   [FR] Fichier archive GSP à analyser.  
     *   [EN] GSP archive file to analyze.
     * </param>
     * <returns>
     *   [FR] Version détectée.  
     *   [EN] Detected version.
     * </returns>
     **/
		private VersionPack DetecterVersionDepuisEntete(FichierReference FichierArchive) {

			using Stream? flux = _Stockage.OuvrirLecture(FichierArchive);
			using BinaryReader? lecteur = new(flux, Encoding.UTF8, leaveOpen: true);

			/**
       * [FR] Valide l’en-tête binaire (signature + cohérence).  
       * [EN] Validates the binary header (signature + consistency).
       **/
			EnTete.LireEtValider(lecteur, out VersionPack VersionSignature);

			/**
       * [FR] Lit l’en-tête complet pour obtenir la version et vérifie sa cohérence avec la signature.  
       * [EN] Reads the full header to get the version and verifies consistency with the signature.
       **/
			EnTete? enTete = EnTete.Lire(lecteur, VersionSignature);

			return enTete.Version;
		}

		/**
     * <summary>
     *   [FR] Relaye l’événement de progression reçu du gestionnaire interne.  
     *   [EN] Relays the progress event received from the internal handler.
     * </summary>
     * <param name="Args">
     *   [FR] Arguments de progression.
     *   [EN] Progress arguments.
     * </param>
     **/
		private void RelayerProgression(ProgressionEventArgs Args) => Progression?.Invoke(this, Args);

		/**
     * <summary>
     *   [FR] Libère les ressources associées à l’archive (équivalent à <see cref="Fermer"/>).  
     *   [EN] Releases resources associated with the archive (equivalent to <see cref="Fermer"/>).
     * </summary>
     **/
    public void Dispose() {

      Fermer();
      GC.SuppressFinalize(this);
    }
  }
}
