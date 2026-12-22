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
using System.Text;
using GalacticShrine.Enumeration.Compression;
using GalacticShrine.Enumeration.GsP;
using GalacticShrine.Enumeration.Securite;
using GalacticShrine.Exceptions.GsP;
using static GalacticShrine.Enumeration.Compression.Algorithmes;
using static GalacticShrine.Enumeration.GsP.VersionPack;
using static GalacticShrine.Enumeration.Securite.CryptageMode;
using static GalacticShrine.Enumeration.Securite.CryptageType;
using static GalacticShrine.Enumeration.Securite.Hachage;

namespace GalacticShrine.GsP.Configuration {

	/**
	 * <summary>
	 *   [FR] Paramètres de configuration pour la création et la lecture des archives GSP.  
	 *   [EN] Configuration parameters for creating and reading GSP archives.
	 * </summary>
	 * <remarks>
	 *   [FR]
	 *   Ces paramètres sont consommés par <c>ArchiveGsP</c> et ses implémentations internes (V1/V2).  
	 *   Ils sont mutables afin de pouvoir réutiliser une même instance pour plusieurs opérations.  
	 *   Veillez toutefois à ajuster <see cref="Version"/> et <see cref="TypeDeCryptage"/> de manière cohérente
	 *   (voir la documentation de ces propriétés pour les compatibilités).  
	 *
	 *   [EN]
	 *   These parameters are used by <c>ArchiveGsP</c> and its internal implementations (V1/V2).  
	 *   They are mutable so that a single instance can be reused across multiple operations.  
	 *   Make sure to keep <see cref="Version"/> and <see cref="TypeDeCryptage"/> consistent
	 *   (see the properties’ documentation for compatibility).
	 * </remarks>
	 **/
	public class Parametres {

		/**
		 * <summary>
		 *   [FR] Paramètres de compression structurés.
		 *   [EN] Structured compression settings.
		 * </summary>
		 **/
		public ParametresCompressionGsP Compression { get; }

		/**
		 * <summary>
		 *   [FR] Paramètres de cryptage structurés.
		 *   [EN] Structured encryption settings.
		 * </summary>
		 **/
		public ParametresCryptageGsP Cryptage { get; }

		/**
		 * <summary>
		 *   [FR] Paramètres de hachage structurés.
		 *   [EN] Structured hashing settings.
		 * </summary>
		 **/
		public ParametresHachageGsP Hachage { get; }

		/**
		 * <summary>
		 *   [FR] Paramètres de signature globale structurés.
		 *   [EN] Structured global signature settings.
		 * </summary>
		 **/
		public ParametresSignatureGlobaleGsP SignatureGlobale { get; }

		/**
		 * <summary>
		 *   [FR] Paramètres de journalisation structurés.
		 *   [EN] Structured logging settings.
		 * </summary>
		 **/
		public ParametresJournalisationGsP Journalisation { get; }

		/**
		 * <summary>
		 *   [FR] Paramètres de progression structurés.
		 *   [EN] Structured progress settings.
		 * </summary>
		 **/
		public ParametresProgressionGsP Progression { get; }


		/**
		 * <summary>
		 *   [FR] Paramètres de streaming structurés.
		 *   [EN] Structured streaming settings.
		 * </summary>
		 **/
		public ParametresStreamingGsP Streaming { get; }

		/**
		 * <summary>
		 *   [FR] Paramètres du manifeste optionnel GsP.
		 *   [EN] Optional GsP manifest settings.
		 * </summary>
		 **/
		public ParametresManifesteGsP Manifeste { get; }

		/**
		 * <summary>
		 *   [FR] Paramètres de chemins structurés.
		 *   [EN] Structured path settings.
		 * </summary>
		 **/
		public ParametresCheminsGsP Chemins { get; }

		/**
		 * <summary>
		 *   [FR] Initialise les sous-sections officielles des paramètres GsP.
		 *   [EN] Initializes the official GsP parameter subsections.
		 * </summary>
		 **/
		public Parametres() {

			Compression = new ParametresCompressionGsP(this);
			Cryptage = new ParametresCryptageGsP(this);
			Hachage = new ParametresHachageGsP(this);
			SignatureGlobale = new ParametresSignatureGlobaleGsP(this);
			Journalisation = new ParametresJournalisationGsP();
			Progression = new ParametresProgressionGsP();
			Streaming = new ParametresStreamingGsP();
			Manifeste = new ParametresManifesteGsP();
			Chemins = new ParametresCheminsGsP(this);
		}

		/**
		 * <summary>
		 *   [FR] Version du format de pack.  
		 *   [EN] Pack format version.
		 * </summary>
		 * <remarks>
		 *   [FR]
		 *   - <see cref="Enumeration.GsP.VersionPack.V1"/> :  
		 *     - noms internes limités à la racine (pas de sous-dossier) ;  
		 *     - modes de chiffrement supportés : <see cref="Enumeration.Securite.CryptageType.Aucun"/> et <see cref="Enumeration.Securite.CryptageType.CleApi"/>.  
		 *   - <see cref="Enumeration.GsP.VersionPack.V2"/> :  
		 *     - chemins internes hiérarchiques autorisés (normalisés avec '/');  
		 *     - modes de chiffrement supportés : <see cref="Enumeration.Securite.CryptageType.Aucun"/>,
		 *       <see cref="Enumeration.Securite.CryptageType.CleApi"/>,
		 *       <see cref="Enumeration.Securite.CryptageType.MotDePasse"/> et
		 *       <see cref="Enumeration.Securite.CryptageType.Combine"/>.  
		 *
		 *   [EN]
		 *   - <see cref="Enumeration.GsP.VersionPack.V1"/>:  
		 *     - internal names limited to root (no subdirectories);  
		 *     - supported encryption modes: <see cref="Enumeration.Securite.CryptageType.Aucun"/> and <see cref="Enumeration.Securite.CryptageType.CleApi"/>.  
		 *   - <see cref="Enumeration.GsP.VersionPack.V2"/>:  
		 *     - hierarchical internal paths allowed (normalized with '/');  
		 *     - supported encryption modes: <see cref="Enumeration.Securite.CryptageType.Aucun"/>,
		 *       <see cref="Enumeration.Securite.CryptageType.CleApi"/>,
		 *       <see cref="Enumeration.Securite.CryptageType.MotDePasse"/> and
		 *       <see cref="Enumeration.Securite.CryptageType.Combine"/>.  
		 * </remarks>
		 **/
		public VersionPack Version { get; set; } = V1;

		/**
     * <summary>
     *   [FR] Mot de passe utilisé pour certains modes de cryptage (optionnel).  
     *   [EN] Password used for specific encryption modes (optional).
     * </summary>
     * <remarks>
     *   [FR]
     *   - Utilisé quand <see cref="TypeDeCryptage"/> vaut
     *     <see cref="Enumeration.Securite.CryptageType.MotDePasse"/> ou
     *     <see cref="Enumeration.Securite.CryptageType.Combine"/> (principalement V2).  
     *   - Doit être non nul et non vide dans ces modes, sinon une <see cref="GspArgumentException"/>
     *     sera levée par le pipeline V2.  
     *
     *   [EN]
     *   - Used when <see cref="TypeDeCryptage"/> is
     *     <see cref="Enumeration.Securite.CryptageType.MotDePasse"/> or
     *     <see cref="Enumeration.Securite.CryptageType.Combine"/> (mainly V2).  
     *   - Must be non-null and non-empty in these modes, otherwise an <see cref="GspArgumentException"/>
     *     will be thrown by the V2 pipeline.
     * </remarks>
     **/
		public string MotDePasse { get; set; } = string.Empty;

		/**
     * <summary>
     *   [FR] Mode d’exécution de la compression.  
     *   [EN] Compression execution mode.
     * </summary>
     * <remarks>
     *   [FR] Permet de choisir entre une exécution mono-thread ou multi-thread pour la compression.  
     *   [EN] Allows choosing between single-threaded or multi-threaded execution for compression.
     * </remarks>
     **/
		public ModeExecution ModeExecution { get; set; } = ModeExecution.MonoThread;

		/**
     * <summary>
     *   [FR] Algorithme de hachage utilisé pour l’intégrité des blocs stockés.  
     *   [EN] Hash algorithm used for the integrity of stored blocks.
     * </summary>
     * <remarks>
     *   [FR]
     *   - Calculé sur le bloc tel qu’il est stocké (après compression et chiffrement éventuel).  
     *   - Par défaut : <see cref="Enumeration.Securite.Hachage.SHA256"/>.  
     *   - Modifier cette valeur change la longueur de hash stockée dans l’index.  
     *   Algorithmes pris en charge :
     *   <see cref="Enumeration.Securite.Hachage.MD5"/>,
     *   <see cref="Enumeration.Securite.Hachage.SHA1"/>,
     *   <see cref="Enumeration.Securite.Hachage.SHA256"/>,
     *   <see cref="Enumeration.Securite.Hachage.SHA384"/>,
     *   <see cref="Enumeration.Securite.Hachage.SHA512"/>.  
     *
     *   [EN]
     *   - Computed on the block as stored (after compression and optional encryption).  
     *   - Default: <see cref="Enumeration.Securite.Hachage.SHA256"/>.  
     *   - Changing this value alters the hash length stored in the index.  
     *   Supported algorithms:
     *   <see cref="Enumeration.Securite.Hachage.MD5"/>,
     *   <see cref="Enumeration.Securite.Hachage.SHA1"/>,
     *   <see cref="Enumeration.Securite.Hachage.SHA256"/>,
     *   <see cref="Enumeration.Securite.Hachage.SHA384"/>,
     *   <see cref="Enumeration.Securite.Hachage.SHA512"/>.
     * </remarks>
     **/
		public Hachage AlgorithmeHachage { get; set; } = SHA256;

		/**
     * <summary>
     *   [FR] Type de cryptage à appliquer.  
     *   [EN] Encryption type to apply.
     * </summary>
     * <remarks>
     *   [FR]
     *   - Compatibilité par version :  
     *     - <see cref="Enumeration.GsP.VersionPack.V1"/> : types supportés
     *       <see cref="Enumeration.Securite.CryptageType.Aucun"/> et
     *       <see cref="Enumeration.Securite.CryptageType.CleApi"/> uniquement.  
     *       L’utilisation de <see cref="Enumeration.Securite.CryptageType.MotDePasse"/> ou
     *       <see cref="Enumeration.Securite.CryptageType.Combine"/> en V1 provoquera
     *       une <see cref="GspNonSupportesException"/> via <c>ArchiveGsP</c>.  
     *     - <see cref="Enumeration.GsP.VersionPack.V2"/> : types supportés
     *       <see cref="Enumeration.Securite.CryptageType.Aucun"/>,
     *       <see cref="Enumeration.Securite.CryptageType.CleApi"/>,
     *       <see cref="Enumeration.Securite.CryptageType.MotDePasse"/> et
     *       <see cref="Enumeration.Securite.CryptageType.Combine"/>.  
     *   - Pour le mode <see cref="Enumeration.Securite.CryptageType.CleApi"/>, la clé effective
     *     provient de <see cref="Cle"/> (configurable via <see cref="DefinirCle(string)"/>).  
     *     L’implémentation actuelle (AES-GCM) attend une clé de 32 octets ; en cas de longueur différente,
     *     une <see cref="GspArgumentException"/> sera levée au moment du chiffrement/déchiffrement.  
     *   - Pour les types basés sur un mot de passe
     *     (<see cref="Enumeration.Securite.CryptageType.MotDePasse"/> et
     *      <see cref="Enumeration.Securite.CryptageType.Combine"/>), la clé est dérivée dans le pipeline V2
     *     à partir de <see cref="MotDePasse"/> (et de <see cref="Cle"/> pour Combine).  
     *   [EN]
     *   - Version compatibility:  
     *     - <see cref="Enumeration.GsP.VersionPack.V1"/>: supported types are
     *       <see cref="Enumeration.Securite.CryptageType.Aucun"/> and
     *       <see cref="Enumeration.Securite.CryptageType.CleApi"/> only.  
     *       Using <see cref="Enumeration.Securite.CryptageType.MotDePasse"/> or
     *       <see cref="Enumeration.Securite.CryptageType.Combine"/> in V1 will cause a
     *       <see cref="GspNonSupportesException"/> to be thrown by <c>ArchiveGsP</c>.  
     *     - <see cref="Enumeration.GsP.VersionPack.V2"/>: supported types are
     *       <see cref="Enumeration.Securite.CryptageType.Aucun"/>,
     *       <see cref="Enumeration.Securite.CryptageType.CleApi"/>,
     *       <see cref="Enumeration.Securite.CryptageType.MotDePasse"/> and
     *       <see cref="Enumeration.Securite.CryptageType.Combine"/>.  
     *   - For <see cref="Enumeration.Securite.CryptageType.CleApi"/>, the effective key
     *     comes from <see cref="Cle"/> (configured via <see cref="DefinirCle(string)"/>).  
     *     The current implementation (AES-GCM) expects a 32-byte key; any other length
     *     will cause an <see cref="GspArgumentException"/> when encrypting/decrypting.  
     *   - For password-based types
     *     (<see cref="Enumeration.Securite.CryptageType.MotDePasse"/> and
     *      <see cref="Enumeration.Securite.CryptageType.Combine"/>), the key is derived
     *     in the V2 pipeline from <see cref="MotDePasse"/> (and <see cref="Cle"/> for Combine).
     * </remarks>
     **/
		public CryptageType TypeDeCryptage { get; set; } = CleApi;

		/**
     * <summary>
     *   [FR] Mode de chiffrement à utiliser pour (dé)chiffrer les blocs.  
     *   [EN] Encryption mode to use for encrypting/decrypting blocks.
     * </summary>
     * <remarks>
     *   [FR] Par défaut <see cref="CryptageMode.AesGcm"/>. En lecture, tu peux
     *        changer ce mode pour tester des combinaisons différentes, tant que le 
     *        type et le provider restent compatibles.
     *   [EN] Defaults to <see cref="CryptageMode.AesGcm"/>. At read time you may
     *        override it to test different combinations, as long as the type/provider
     *        remain compatible.
     * </remarks>
     **/
		public CryptageMode ModeDeCryptage { get; set; } = AesGcm;

		/**
     * <summary>
     *   [FR] Mode de compression à utiliser pour l’écriture.  
     *   [EN] Compression mode to use when writing.
     * </summary>
     * <remarks>
     *   [FR]
     *   - La valeur choisie est écrite par fichier dans l’index (champ <c>CompressionId</c>)  
     *     et permet de sélectionner le fournisseur à la lecture (via <c>CompressionRegistre</c>).  
     *   - Évitez de modifier les identifiants binaires de <see cref="Enumeration.Compression.Algorithmes"/>  
     *     pour ne pas casser la compatibilité avec les packs existants.  
     *
     *   [EN]
     *   - The chosen value is stored per file in the index (<c>CompressionId</c>)  
     *     and used on read to select the provider (via <c>CompressionRegistre</c>).  
     *   - Avoid changing the binary identifiers in <see cref="Enumeration.Compression.Algorithmes"/>  
     *     to preserve compatibility with existing packs.
     * </remarks>
     **/
		public Algorithmes ModeDeCompression { get; set; } = GZip;

		/**
	   * <summary>
	   *   [FR] Active la génération d’une signature globale de pack.  
	   *   [EN] Enables generation of a global pack signature.
	   * </summary>
	   **/
		public bool ActiverSignatureGlobale { get; set; }

		/**
		 * <summary>
		 *   [FR] Mode de signature globale (aucune, hash ou HMAC).  
		 *   [EN] Global signature mode (none, hash or HMAC).
		 * </summary>
		 **/
		public SignatureGlobaleMode ModeSignatureGlobale { get; set; } = SignatureGlobaleMode.Aucune;

		/**
		 * <summary>
		 *   [FR] Algorithme utilisé pour la signature globale (hash ou HMAC).  
		 *   [EN] Algorithm used for global signature (hash or HMAC).
		 * </summary>
		 **/
		public Hachage AlgorithmeSignatureGlobale { get; set; } = SHA256;

		/**
	   * <summary>
	   *   [FR] Clé optionnelle pour HMAC.  
	   *   [EN] Optional key for HMAC.
	   * </summary>
	   * <remarks>
	   *   [FR]
	   *   - Utilisée uniquement si <see cref="ModeSignatureGlobale"/> vaut <c>Hmac</c>.  
	   *   - Si laissée vide, une implémentation peut réutiliser la clé API ou un secret applicatif.  
	   *
	   *   [EN]
	   *   - Used only when <see cref="ModeSignatureGlobale"/> is <c>Hmac</c>.  
	   *   - When empty, implementation may reuse API key or another application secret.
	   * </remarks>
	   **/
		public byte[] CleSignatureGlobale { get; set; } = [];

		/**
		 * <summary>
		 *   [FR] Répertoire de sortie par défaut pour certaines opérations GSP.  
		 *   [EN] Default output directory for certain GSP operations.
		 * </summary>
		 * <remarks>
		 *   [FR]
		 *   - En <see cref="Enumeration.GsP.VersionPack.V1"/>, ce répertoire peut être utilisé par
		 *     l’implémentation pour résoudre les chemins de sortie lorsque l’appelant ne fournit
		 *     qu’un nom de fichier ou un chemin relatif.  
		 *   - En <see cref="Enumeration.GsP.VersionPack.V2"/>, la propriété reste disponible et peut
		 *     être exploitée de la même manière, notamment pour les scénarios d’extraction en masse.  
		 *
		 *   [EN]
		 *   - In <see cref="Enumeration.GsP.VersionPack.V1"/>, this directory may be used by the
		 *     implementation to resolve output paths when the caller only provides a file name
		 *     or a relative path.  
		 *   - In <see cref="Enumeration.GsP.VersionPack.V2"/>, the property is still available and
		 *     can be used similarly, especially for mass extraction scenarios.
		 * </remarks>
		 **/
		public DossierReference? CheminDeSortie { get; set; }

		/**
		 * <summary>
		 *   [FR] Répertoire temporaire éventuellement utilisé pour les opérations intermédiaires.  
		 *   [EN] Optional temporary directory used for intermediate operations.
		 * </summary>
		 * <remarks>
		 *   [FR]
		 *   - Si défini, les implémentations peuvent l’utiliser pour écrire des fichiers temporaires
		 *     (buffers, blocs intermédiaires, etc.).  
		 *   - Si nul, les mécanismes temporaires standards du système peuvent être utilisés.  
		 *
		 *   [EN]
		 *   - When set, implementations may use it to write temporary files (buffers, intermediate
		 *     blocks, etc.).  
		 *   - When null, standard system temporary mechanisms may be used instead.
		 * </remarks>
		 **/
		public DossierReference? RepertoireTemporaire { get; set; }

		/**
     * <summary>
     *   [FR] Clé courante (lecture seule).  
     *   [EN] Current key (read-only).
     * </summary>
     * <remarks>
     *   [FR]
     *   - Utilisée principalement pour le mode <see cref="Enumeration.Securite.CryptageType.CleApi"/>  
     *     et comme composant supplémentaire en mode <see cref="Enumeration.Securite.CryptageType.Combine"/>.  
     *   - La valeur réelle est retournée sous forme de copie pour éviter toute modification accidentelle.  
     *
     *   [EN]
     *   - Mainly used for <see cref="Enumeration.Securite.CryptageType.CleApi"/>  
     *     and as an extra component in <see cref="Enumeration.Securite.CryptageType.Combine"/> mode.  
     *   - The actual value is returned as a copy to avoid accidental modifications.
     * </remarks>
     **/
		public byte[] Cle => (byte[])_Cle.Clone();

		private static readonly byte[] _CleParDefaut = [
			0x18, 0xAC, 0xF3, 0xC7, 0xFB, 0x9D, 0x2D, 0xB9,
			0x45, 0x33, 0x2B, 0x2D, 0xAC, 0x7F, 0xB7, 0x19,
			0xA6, 0xF7, 0xEB, 0xB0, 0x9E, 0x75, 0x7B, 0xBA,
			0x5A, 0x2A, 0x1E, 0xC9, 0x13, 0xA9, 0xBB, 0xB3
		];

		private byte[] _Cle = (byte[])_CleParDefaut.Clone();

		/**
     * <summary>
     *   [FR] Réinitialise la clé API à la valeur par défaut.  
     *   [EN] Resets the API key to its default value.
     * </summary>
     **/
		public void ReinitialiserCle() => _Cle = (byte[])_CleParDefaut.Clone();

		/**
     * <summary>
     *   [FR] Définit une nouvelle clé API à partir d’une chaîne.  
     *        La chaîne est convertie en octets via l’encodage UTF-8.  
     *   [EN] Sets a new API key from a string.  
     *        The string is converted to bytes using UTF-8 encoding.
     * </summary>
     * <param name="NouvelleCle">
     *   [FR] Chaîne source de la clé (ne peut pas être vide).  
     *   [EN] Source string for the key (cannot be empty).
     * </param>
     * <exception cref="ArgumentNullException">
     *   [FR] Levée si <paramref name="NouvelleCle"/> est <c>null</c>.  
     *   [EN] Thrown if <paramref name="NouvelleCle"/> is <c>null</c>.
     * </exception>
     * <exception cref="GspArgumentException">
     *   [FR] Levée si <paramref name="NouvelleCle"/> est vide.  
     *   [EN] Thrown if <paramref name="NouvelleCle"/> is empty.
     * </exception>
     * <remarks>
     *   [FR]
     *   - L’implémentation actuelle de CleApi (AES-GCM) attend une clé de 32 octets ; si la chaîne
     *     fournie, une fois encodée en UTF-8, ne donne pas 32 octets, une exception sera levée
     *     au moment du chiffrement/déchiffrement.  
     *
     *   [EN]
     *   - The current CleApi implementation (AES-GCM) expects a 32-byte key; if the string, once
     *     encoded in UTF-8, does not produce 32 bytes, an exception will be thrown when encrypting
     *     or decrypting.
     * </remarks>
     **/
		public void DefinirCle(string NouvelleCle) {

			ArgumentNullException.ThrowIfNull(NouvelleCle);

			if(NouvelleCle.Length == 0)
				throw new GspArgumentException("La clé ne peut pas être vide. / Key cannot be empty.", nameof(NouvelleCle));

			_Cle = Encoding.UTF8.GetBytes(NouvelleCle);
		}
	}
}
