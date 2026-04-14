# Manuel d'installation — M2L Intégration

> **Projet BTS SIO — Épreuve E5**
> Ce document décrit pas à pas comment installer et configurer l'application M2L Intégration,
> que ce soit pour le développement local ou pour la mise à disposition sur une infrastructure distante.

---

## Table des matières

1. [Prérequis](#1-prérequis)
2. [Installation de WAMP et MySQL](#2-installation-de-wamp-et-mysql)
3. [Création de la base de données](#3-création-de-la-base-de-données)
4. [Récupération du code source](#4-récupération-du-code-source)
5. [Ouverture et configuration du projet](#5-ouverture-et-configuration-du-projet)
6. [Compilation et premier lancement](#6-compilation-et-premier-lancement)
7. [Génération de l'exécutable](#7-génération-de-lexécutable)
8. [Déploiement sur l'infrastructure (accès jury)](#8-déploiement-sur-linfrastructure-accès-jury)
9. [Résolution des problèmes courants](#9-résolution-des-problèmes-courants)
10. [Annexes](#10-annexes)

---

## 1. Prérequis

### 1.1 Configuration matérielle minimale

| Composant      | Minimum recommandé              |
|----------------|---------------------------------|
| Processeur     | Intel Core i3 ou équivalent     |
| Mémoire vive   | 4 Go de RAM                     |
| Espace disque  | 500 Mo disponibles              |
| Système        | Windows 10 ou supérieur (64 bits) |
| Résolution     | 1280 x 720 minimum              |

### 1.2 Logiciels requis

| Logiciel                   | Version minimale | Rôle                              | Téléchargement                                      |
|----------------------------|------------------|-----------------------------------|-----------------------------------------------------|
| WAMP Server                | 3.x              | Serveur MySQL local               | https://www.wampserver.com/                          |
| Visual Studio              | 2022 ou 2026     | IDE de développement              | https://visualstudio.microsoft.com/                  |
| .NET SDK                   | 10.0              | Framework de l'application        | https://dotnet.microsoft.com/download                |
| Git (optionnel)            | 2.x               | Récupération du code source       | https://git-scm.com/                                 |

> **💡 Astuce :** pour vérifier si le SDK .NET est déjà installé, ouvrir un terminal PowerShell et taper :
> ```
> dotnet --version
> ```
> Si la version affichée commence par `10.`, le SDK est prêt.

### 1.3 Schéma d'ensemble de l'installation

```
+--------------------------------------------------------------+
|                    Poste de développement                     |
|                                                              |
|  +--------------+    +--------------+    +---------------+   |
|  | Visual Studio|    | WAMP Server  |    |  Navigateur   |   |
|  | (IDE)        |    | (MySQL)      |    | (phpMyAdmin)  |   |
|  +------+-------+    +------+-------+    +-------+-------+   |
|         |                   |                    |            |
|         |     +-------------+----------------+   |            |
|         |     |   MySQL (port 3306)          |<--+            |
|         |     |   Base: m2l_integration      |                |
|         |     +------------------------------+                |
|         |                   ^                                 |
|         v                   |                                 |
|  +-------------------------------+                            |
|  |   Application M2L Intégration |                            |
|  |   (WinForms C# .NET 10)      |                            |
|  |   Connexion via MySql.Data    |                            |
|  +-------------------------------+                            |
+--------------------------------------------------------------+
```

> **Ce schéma montre** que l'application WinForms se connecte directement au serveur MySQL local
> via la bibliothèque MySql.Data. phpMyAdmin sert uniquement à administrer la base.

---

## 2. Installation de WAMP et MySQL

### 2.1 Téléchargement de WAMP

1. Aller sur **https://www.wampserver.com/**.
2. Cliquer sur **Télécharger** puis choisir la version **64 bits**.
3. Enregistrer le fichier d'installation sur le bureau.

### 2.2 Installation pas à pas

1. **Double-cliquer** sur le fichier téléchargé (`wampserver3_x64.exe`).
2. **Accepter** les conditions d'utilisation.
3. **Choisir le répertoire** d'installation (par défaut `C:\wamp64\` — conserver ce choix).
4. Cliquer sur **Installer** et attendre la fin du processus.
5. À la fin, cocher **Lancer WampServer** puis cliquer sur **Terminer**.

### 2.3 Vérification du bon fonctionnement

Après le lancement, une **icône WAMP** apparaît dans la barre des tâches Windows (en bas à droite) :

```
  Barre des tâches Windows
  -------------------------------------------
  ...  [ WAMP ]  [ son ]  [ wifi ]  [ heure ]
  -------------------------------------------

  🟢 VERT   = Tous les services fonctionnent (Apache + MySQL)  -> OK
  🟠 ORANGE = Un service est en cours de démarrage              -> Patienter
  🔴 ROUGE  = Un service est arrêté                             -> Vérifier
```

> **⚠️ Important :** l'icône doit être **verte** avant de lancer l'application M2L.

### 2.4 Test de phpMyAdmin

1. Ouvrir un **navigateur web** (Chrome, Firefox, Edge...).
2. Taper dans la barre d'adresse : **http://localhost/phpmyadmin/**
3. Se connecter avec :
   - **Utilisateur** : `root`
   - **Mot de passe** : *(laisser vide — réglage par défaut de WAMP)*
4. Si phpMyAdmin s'affiche avec la liste des bases à gauche, **MySQL fonctionne correctement**.

<!-- 📸 CAPTURE D'ÉCRAN RECOMMANDÉE : page d'accueil de phpMyAdmin après connexion -->

---

## 3. Création de la base de données

### 3.1 Création de la base via phpMyAdmin

1. Dans **phpMyAdmin**, cliquer sur **Nouvelle base de données** dans le menu de gauche.
2. Saisir le nom : **`m2l_integration`**
3. Choisir l'interclassement : **`utf8mb4_general_ci`**
4. Cliquer sur **Créer**.

```
  phpMyAdmin — Nouvelle base de données
  +---------------------------------------------------+
  |  Nom de la base : [ m2l_integration        ]      |
  |  Interclassement : [ utf8mb4_general_ci  v ]      |
  |                                                   |
  |              [ Créer ]                            |
  +---------------------------------------------------+
```

> **Pourquoi `utf8mb4_general_ci` ?** Cet interclassement prend en charge tous les caractères
> spéciaux (accents, emojis...) et les comparaisons sont insensibles à la casse.

### 3.2 Exécution du script SQL de création des tables

1. Dans phpMyAdmin, **sélectionner** la base `m2l_integration` dans le menu de gauche.
2. Cliquer sur l'onglet **SQL**.
3. **Copier-coller** le script ci-dessous, puis cliquer sur **Exécuter**.

```sql
-- ============================================================
-- Script de création des tables — M2L Intégration
-- Base de données : m2l_integration
-- Compatible MySQL / phpMyAdmin
-- ============================================================

-- Table des ligues sportives hébergées par la M2L
CREATE TABLE IF NOT EXISTS ligue (
    id_ligue INT AUTO_INCREMENT PRIMARY KEY,
    code_ligue VARCHAR(20) NOT NULL UNIQUE,
    nom_ligue VARCHAR(100) NOT NULL UNIQUE
) ENGINE=InnoDB;

-- Table des bureaux occupés par les ligues
CREATE TABLE IF NOT EXISTS bureau (
    id_bureau INT AUTO_INCREMENT PRIMARY KEY,
    nom_bureau VARCHAR(100) NOT NULL DEFAULT '',
    code_bureau VARCHAR(20) NOT NULL UNIQUE,
    batiment VARCHAR(50) NOT NULL DEFAULT '',
    etage VARCHAR(20) NOT NULL DEFAULT '',
    numero_salle VARCHAR(20) NOT NULL DEFAULT '',
    id_ligue INT NOT NULL,
    CONSTRAINT fk_bureau_ligue FOREIGN KEY (id_ligue) REFERENCES ligue(id_ligue)
) ENGINE=InnoDB;

-- Table des équipements informatiques (postes, imprimantes)
CREATE TABLE IF NOT EXISTS equipement (
    id_equipement INT AUTO_INCREMENT PRIMARY KEY,
    type_equipement VARCHAR(20) NOT NULL,
    numero_inventaire VARCHAR(64) NOT NULL DEFAULT '',
    marque VARCHAR(100) NOT NULL DEFAULT '',
    modele VARCHAR(100) NOT NULL DEFAULT '',
    numero_serie VARCHAR(100) NULL,
    numero_prise VARCHAR(50) NOT NULL DEFAULT '',
    nom_reseau VARCHAR(100) NOT NULL DEFAULT '',
    statut VARCHAR(20) NOT NULL DEFAULT 'EN_ATTENTE',
    id_bureau INT NOT NULL,
    CONSTRAINT fk_equipement_bureau FOREIGN KEY (id_bureau) REFERENCES bureau(id_bureau)
) ENGINE=InnoDB;

-- Table des fiches d'intégration (checklist de conformité)
CREATE TABLE IF NOT EXISTS integration (
    id_integration INT AUTO_INCREMENT PRIMARY KEY,
    id_equipement INT NOT NULL,
    antivirus_installe TINYINT(1) NOT NULL DEFAULT 0,
    agent_inventaire_installe TINYINT(1) NOT NULL DEFAULT 0,
    ip_auto_activee TINYINT(1) NOT NULL DEFAULT 0,
    sauvegarde_activee TINYINT(1) NOT NULL DEFAULT 0,
    maj_auto_activees TINYINT(1) NOT NULL DEFAULT 0,
    commentaire TEXT NULL,
    conforme TINYINT(1) NOT NULL DEFAULT 0,
    CONSTRAINT fk_integration_equipement FOREIGN KEY (id_equipement)
        REFERENCES equipement(id_equipement)
) ENGINE=InnoDB;

-- Table des utilisateurs de l'application
CREATE TABLE IF NOT EXISTS utilisateur (
    id_utilisateur INT AUTO_INCREMENT PRIMARY KEY,
    login_utilisateur VARCHAR(50) NOT NULL UNIQUE,
    mot_de_passe_hash VARCHAR(64) NOT NULL,
    role_utilisateur VARCHAR(20) NOT NULL DEFAULT 'TECHNICIEN',
    actif TINYINT(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB;
```

### 3.3 Schéma relationnel des tables

Le schéma suivant montre les relations entre les tables de la base de données. Les flèches indiquent les clés étrangères (FK) qui relient les tables entre elles.

```
  +----------------+       +--------------------+
  |    ligue       |       |      bureau        |
  |----------------|       |--------------------|
  | PK id_ligue    |--1,n--| FK id_ligue        |
  |    code_ligue  |       | PK id_bureau       |
  |    nom_ligue   |       |    code_bureau     |
  +----------------+       |    batiment        |
                           |    etage           |
                           |    numero_salle    |
                           |    nom_bureau      |
                           +---------+----------+
                                     | 1,n
                           +---------+----------+
                           |   equipement       |
                           |--------------------|
                           | PK id_equipement   |
                           | FK id_bureau       |
                           |    type_equipement |
                           |    numero_inventaire|
                           |    marque / modele |
                           |    numero_serie    |
                           |    numero_prise    |
                           |    nom_reseau      |
                           |    statut          |
                           +---------+----------+
                                     | 1,1
                           +---------+----------+
                           |   integration      |
                           |--------------------|
                           | PK id_integration  |
                           | FK id_equipement   |
                           |    antivirus_inst. |
                           |    agent_inv_inst. |
                           |    ip_auto_activee |
                           |    sauvegarde_act. |
                           |    maj_auto_act.   |
                           |    commentaire     |
                           |    conforme        |
                           +--------------------+

  +---------------------+
  |   utilisateur       |  (table indépendante)
  |---------------------|
  | PK id_utilisateur   |
  |    login_utilisateur |
  |    mot_de_passe_hash |
  |    role_utilisateur  |
  |    actif             |
  +---------------------+
```

> **Lecture du schéma :** une ligue possède **un ou plusieurs** bureaux (1,n).
> Un bureau contient **un ou plusieurs** équipements (1,n).
> Chaque équipement a **exactement une** fiche d'intégration (1,1).
> La table `utilisateur` est indépendante (gestion des accès à l'application).

### 3.4 Insertion des utilisateurs par défaut

Dans l'onglet **SQL** de phpMyAdmin, exécuter :

```sql
-- Administrateur par défaut (login: admin / mot de passe: admin)
INSERT INTO utilisateur (login_utilisateur, mot_de_passe_hash, role_utilisateur, actif)
VALUES ('admin', SHA2('admin', 256), 'ADMIN', 1);

-- Technicien par défaut (login: technicien / mot de passe: technicien)
INSERT INTO utilisateur (login_utilisateur, mot_de_passe_hash, role_utilisateur, actif)
VALUES ('technicien', SHA2('technicien', 256), 'TECHNICIEN', 1);
```

**Comptes créés :**

| Login        | Mot de passe | Rôle        | Droits                                               |
|--------------|-------------|-------------|------------------------------------------------------|
| `admin`      | `admin`     | ADMIN       | Accès complet (ligues, bureaux, équipements, utilisateurs) |
| `technicien` | `technicien`| TECHNICIEN  | Accès limité (pas de gestion des utilisateurs)       |

> **⚠️ Sécurité :** ces mots de passe sont pour le développement et la démonstration uniquement.
> En production, il est indispensable de les changer.

---

## 4. Récupération du code source

### 4.1 Option A — Via Git (recommandé)

1. Ouvrir un terminal **PowerShell**.
2. Se placer dans le dossier de travail :
   ```powershell
   cd C:\Users\VotreNom\source\repos
   ```
3. Cloner le dépôt :
   ```powershell
   git clone https://github.com/nikso91640/M2L_PPE2.git
   ```
4. Le projet se trouve dans `C:\Users\VotreNom\source\repos\M2L_PPE2\`.

### 4.2 Option B — Via téléchargement ZIP

1. Aller sur **https://github.com/nikso91640/M2L_PPE2**
2. Cliquer sur **Code** puis **Download ZIP**.
3. Extraire dans `C:\Users\VotreNom\source\repos\`.

### 4.3 Arborescence du projet

```
  M2L_PPE2/
  |-- M2L_PPE2/
  |   |-- DataAccess/           <- Accès base de données (repositories)
  |   |   |-- BureauRepository.cs
  |   |   |-- EquipementRepository.cs
  |   |   |-- IntegrationRepository.cs
  |   |   |-- LigueRepository.cs
  |   |   +-- UtilisateurRepository.cs
  |   |-- Forms/                <- Fenêtres de l'application
  |   |   |-- BureauxForm.cs / .Designer.cs
  |   |   |-- EquipementsForm.cs / .Designer.cs
  |   |   |-- IntegrationForm.cs / .Designer.cs
  |   |   |-- LiguesForm.cs / .Designer.cs
  |   |   |-- LoginForm.cs / .Designer.cs
  |   |   +-- UtilisateursForm.cs / .Designer.cs
  |   |-- Models/               <- Classes métier (entités)
  |   |   |-- Bureau.cs, Equipement.cs, Integration.cs
  |   |   +-- Ligue.cs, Utilisateur.cs
  |   |-- Services/             <- Logique métier et validation
  |   |   |-- BureauService.cs, EquipementService.cs
  |   |   |-- IntegrationService.cs, LigueService.cs
  |   |   +-- UtilisateurService.cs
  |   |-- Utils/                <- Outils techniques
  |   |   |-- Db.cs             <- Connexion MySQL + migration schéma
  |   |   +-- DbConfig.cs      <- Chaîne de connexion
  |   |-- BaseForm.cs           <- Formulaire de base commun
  |   |-- Form1.cs              <- Écran principal (tableau de bord)
  |   |-- Program.cs            <- Point d'entrée de l'application
  |   +-- M2L_PPE2.csproj      <- Fichier projet .NET
  |-- docs/                     <- Documentation du projet
  +-- M2L_PPE2.sln             <- Solution Visual Studio
```

---

## 5. Ouverture et configuration du projet

### 5.1 Ouverture dans Visual Studio

1. Lancer **Visual Studio 2022** ou **2026**.
2. Cliquer sur **Ouvrir un projet ou une solution**.
3. Sélectionner **`M2L_PPE2.sln`** et cliquer sur **Ouvrir**.

<!-- 📸 CAPTURE D'ÉCRAN RECOMMANDÉE : Visual Studio avec la solution ouverte -->

### 5.2 Restauration des paquets NuGet

Visual Studio restaure automatiquement les paquets au chargement. Sinon :

1. **Clic droit** sur la solution dans l'Explorateur de solutions.
2. Sélectionner **Restaurer les packages NuGet**.

Le paquet utilisé est **MySql.Data** (version 9.4.0).

```
  Explorateur de solutions
  -----------------------------------
  v Solution 'M2L_PPE2'
    v M2L_PPE2
      > Dépendances
        > Packages
          +-- MySql.Data (9.4.0) [OK]
      > DataAccess
      > Forms
      > Models
      > Services
      > Utils
  -----------------------------------
```

### 5.3 Vérification de la chaîne de connexion

Ouvrir **`M2L_PPE2/Utils/DbConfig.cs`** et vérifier :

```csharp
public static string ConnectionString
{
    get
    {
        return "Server=localhost;Database=m2l_integration;Uid=root;Pwd=;SslMode=None;";
    }
}
```

| Paramètre  | Valeur par défaut | Description                                    |
|------------|-------------------|------------------------------------------------|
| `Server`   | `localhost`       | Adresse du serveur MySQL                       |
| `Database` | `m2l_integration` | Nom de la base de données                      |
| `Uid`      | `root`            | Identifiant MySQL (défaut WAMP)                |
| `Pwd`      | *(vide)*          | Mot de passe MySQL (vide par défaut)           |
| `SslMode`  | `None`            | Pas de SSL en local                            |

> **💡** Si vous avez modifié le mot de passe MySQL, changez la valeur `Pwd=` en conséquence.

---

## 6. Compilation et premier lancement

### 6.1 Compilation

1. Appuyer sur **Ctrl + Maj + B** dans Visual Studio.
2. Vérifier dans la fenêtre **Sortie** :

```
  ---- Sortie — Générer ----
  Génération démarrée...
  1>M2L_PPE2 -> ...\bin\Debug\net10.0-windows\M2L_PPE2.dll
  ========== Génération : 1 réussie, 0 échouée ========
```

### 6.2 Exécution en mode développement

1. **Vérifier que WAMP est démarré** (icône verte).
2. Appuyer sur **F5** (ou bouton Démarrer).
3. L'écran de connexion s'affiche :

```
  +-------------------------------------------+
  |  Connexion - M2L Intégration              |
  |-------------------------------------------|
  |          Connexion                        |
  |  Connectez-vous pour accéder à            |
  |  l'application.                           |
  |                                           |
  |  Login                                    |
  |  +-----------------------------------+    |
  |  | admin                             |    |
  |  +-----------------------------------+    |
  |                                           |
  |  Mot de passe                             |
  |  +------------------------+ [Afficher]    |
  |  | ****                   |               |
  |  +------------------------+               |
  |                                           |
  |  [ ] Se souvenir de moi                   |
  |                  Mot de passe oublié ?     |
  |                                           |
  |            [Valider]  [Annuler]           |
  +-------------------------------------------+
```

4. Connexion : **Login** = `admin` / **Mot de passe** = `admin`.
5. Le **tableau de bord** s'affiche :

```
  +--------------------------------------------------------------+
  | M2L Intégration                                              |
  |--------------------------------------------------------------|
  | Ligues | Bureaux | Equipements | Utilisateurs | Outils       |
  |--------------------------------------------------------------|
  | +----------------------------------------------------------+ |
  | |  M2L Intégration                                         | |
  | |  Maison des Ligues de Lorraine — Gestion du parc info    | |
  | +----------------------------------------------------------+ |
  |                                                              |
  | [ Tableau de bord — Parc informatique ]                      |
  | +------------------+------------------+------------------+   |
  | | En attente       | Conformes        | Non conformes    |   |
  | | d'intégration    |                  |                  |   |
  | |       2          |       2          |       1          |   |
  | +------------------+------------------+------------------+   |
  | | Hors service     | Total du parc    | Taux conformité  |   |
  | |       1          |       5          |     40 %         |   |
  | +------------------+------------------+------------------+   |
  |                                                              |
  | Ligues hébergées : 3   |   Bureaux : 4                      |
  |--------------------------------------------------------------|
  | Utilisateur : admin (ADMIN)        Base de données : OK      |
  +--------------------------------------------------------------+
```

<!-- 📸 CAPTURE D'ÉCRAN RECOMMANDÉE : écran de connexion rempli -->
<!-- 📸 CAPTURE D'ÉCRAN RECOMMANDÉE : tableau de bord après connexion -->

### 6.3 Vérification automatique du schéma

Au premier lancement, l'application exécute automatiquement :
- **`EnsureSchemaStep1()`** — vérifie que toutes les colonnes existent dans les tables.
- **`EnsureSchemaStep2()`** — ajoute les colonnes manquantes si nécessaire.

> Cela garantit que la base est toujours compatible avec le code, même si le script SQL initial est ancien.

---

## 7. Génération de l'exécutable

Pour créer un **exécutable autonome** (`.exe`) qui fonctionne sans installer le SDK .NET :

### 7.1 Commande de publication

Ouvrir un **terminal PowerShell** dans le dossier du projet et exécuter :

```powershell
dotnet publish -c Release -r win-x64 --self-contained true
```

| Paramètre          | Explication                                    |
|---------------------|------------------------------------------------|
| `-c Release`        | Compilation optimisée (sans debug)             |
| `-r win-x64`        | Cible Windows 64 bits                          |
| `--self-contained`  | Inclut le runtime .NET dans l'exe              |

### 7.2 Emplacement de l'exécutable

```
  M2L_PPE2\M2L_PPE2\bin\Release\net10.0-windows\win-x64\publish\
  |-- M2L_PPE2.exe          <- Exécutable principal
  |-- M2L_PPE2.dll
  |-- MySql.Data.dll         <- Bibliothèque MySQL
  +-- ... (fichiers runtime .NET)
```

### 7.3 Test de l'exécutable

1. Naviguer dans le dossier `publish\`.
2. **Double-cliquer** sur `M2L_PPE2.exe`.
3. L'application s'ouvre sur l'écran de connexion.

> **⚠️** WAMP (ou un serveur MySQL accessible) doit être démarré pour que l'application fonctionne.

---

## 8. Déploiement sur l'infrastructure (accès jury)

> **Contexte BTS SIO :** le projet est hébergé sur votre infrastructure personnelle.
> Le jury n'a **rien à installer**. Il accède à l'application via le **Bureau à distance (RDP)**
> ou récupère directement l'exécutable.

### 8.1 Schéma d'architecture pour l'accès distant

```
  +------------------------+          +------------------------------+
  |   Poste du jury        |          |   Votre serveur (infra)      |
  |                        |          |                              |
  |  +------------------+  |   RDP    |  +------------------------+  |
  |  | Connexion Bureau |--+----------+--| M2L_PPE2.exe (appli)  |  |
  |  | à distance       |  | port 3389|  +------------+-----------+  |
  |  +------------------+  |          |               |              |
  |                        |          |  +------------v-----------+  |
  |  Rien à installer !    |          |  | WAMP / MySQL (3306)    |  |
  |                        |          |  | Base: m2l_integration  |  |
  +------------------------+          |  +------------------------+  |
                                      +------------------------------+
```

> **Explication :** le jury se connecte à votre machine via le Bureau à distance.
> Il voit votre bureau Windows et peut lancer directement l'exécutable.
> L'application communique avec MySQL en local (localhost) sur votre machine.

### 8.2 Étapes de mise en place

| Étape | Action | Détail |
|-------|--------|--------|
| 1 | **Installer WAMP** sur le serveur | Suivre les étapes de la section 2 |
| 2 | **Créer la base** `m2l_integration` | Suivre la section 3 |
| 3 | **Insérer les données de démo** | Script section 3.4 + données ci-dessous |
| 4 | **Générer l'exécutable** | Commande `dotnet publish` de la section 7 |
| 5 | **Copier le dossier `publish\`** | Sur le bureau du serveur |
| 6 | **Activer Bureau à distance** | Paramètres Windows |
| 7 | **Ouvrir le port 3389** | Dans le pare-feu Windows |
| 8 | **Tester la connexion** | Depuis un autre poste avec `mstsc` |

### 8.3 Configuration du Bureau à distance (RDP)

**Sur votre serveur (votre machine) :**

1. Ouvrir **Paramètres Windows** > **Système** > **Bureau à distance**.
2. **Activer** le Bureau à distance.
3. Noter l'**adresse IP** de votre machine :
   ```powershell
   ipconfig
   ```
   Chercher la ligne **Adresse IPv4** (exemple : `192.168.1.42`).
4. Dans le **Pare-feu Windows**, vérifier que le port **3389** est ouvert :
   - Panneau de configuration > Pare-feu Windows > Règles de trafic entrant.
   - Vérifier que "Bureau à distance" est autorisé.

**Sur le poste du jury :**

1. Appuyer sur **Windows + R**, taper `mstsc`, puis Entrée.
2. Saisir l'adresse IP de votre serveur (exemple : `192.168.1.42`).
3. Cliquer sur **Connexion**.
4. Entrer les identifiants Windows de votre serveur.
5. Le bureau Windows de votre serveur s'affiche.
6. Double-cliquer sur **M2L_PPE2.exe** sur le bureau.

### 8.4 Données de démonstration pour le jury

Pour que le jury puisse tester toutes les fonctionnalités, insérer des données réalistes :

```sql
-- Ligues de démonstration
INSERT INTO ligue (code_ligue, nom_ligue) VALUES
('FOOT', 'Ligue de Football de Lorraine'),
('BASKET', 'Ligue de Basket de Lorraine'),
('HAND', 'Ligue de Handball de Lorraine');

-- Bureaux de démonstration
INSERT INTO bureau (code_bureau, batiment, etage, numero_salle, nom_bureau, id_ligue) VALUES
('B101', 'Bâtiment A', '1er', '101', 'Bureau principal Football', 1),
('B102', 'Bâtiment A', '1er', '102', 'Bureau annexe Football', 1),
('B201', 'Bâtiment B', '2ème', '201', 'Bureau Basket', 2),
('B301', 'Bâtiment C', 'RDC', '001', 'Bureau Handball', 3);

-- Équipements de démonstration (différents statuts pour montrer le dashboard)
INSERT INTO equipement (type_equipement, numero_inventaire, marque, modele,
    numero_serie, numero_prise, nom_reseau, statut, id_bureau) VALUES
('POSTE', 'INV-001', 'Dell', 'OptiPlex 7090', 'SN123456',
    'P-A101-01', 'PC-FOOT-01', 'INTEGRE', 1),
('POSTE', 'INV-002', 'HP', 'ProDesk 400', 'SN789012',
    'P-A101-02', 'PC-FOOT-02', 'EN_ATTENTE', 1),
('IMPRIMANTE', 'INV-003', 'HP', 'LaserJet Pro', 'SN345678',
    'P-A102-01', 'IMP-FOOT-01', 'INTEGRE', 2),
('POSTE', 'INV-004', 'Lenovo', 'ThinkCentre M90', NULL,
    'P-B201-01', 'PC-BASKET-01', 'NON_CONFORME', 3),
('POSTE', 'INV-005', 'Dell', 'Latitude 5520', 'SN901234',
    'P-C001-01', 'PC-HAND-01', 'HORS_SERVICE', 4);

-- Fiches d'intégration
INSERT INTO integration (id_equipement, antivirus_installe, agent_inventaire_installe,
    ip_auto_activee, sauvegarde_activee, maj_auto_activees, commentaire, conforme) VALUES
(1, 1, 1, 1, 1, 1, 'Intégration complète, poste opérationnel.', 1),
(3, 1, 1, 1, 1, 1, 'Imprimante réseau configurée et testée.', 1),
(4, 1, 0, 1, 0, 1, 'Agent inventaire manquant, sauvegarde à configurer.', 0);
```

### 8.5 Alternative : partage de l'exécutable

Si le jury préfère exécuter l'application en local sur son propre poste :

1. **Modifier la chaîne de connexion** dans `DbConfig.cs` **avant publication** :
   ```
   Server=ADRESSE_IP_DE_VOTRE_SERVEUR;Database=m2l_integration;Uid=root;Pwd=;SslMode=None;
   ```
2. **Republier** l'exécutable avec `dotnet publish`.
3. Partager le dossier `publish\` (clé USB, partage réseau, lien).

> **💡** Pour que MySQL accepte les connexions distantes, dans le fichier `my.ini` de WAMP,
> changer `bind-address = 127.0.0.1` en `bind-address = 0.0.0.0`.

### 8.6 Checklist avant la démonstration jury

| Vérification | OK ? |
|-------------|------|
| WAMP démarré et icône verte | [ ] |
| Base `m2l_integration` avec données de démo | [ ] |
| Exécutable `M2L_PPE2.exe` sur le bureau | [ ] |
| Bureau à distance activé | [ ] |
| Port 3389 ouvert dans le pare-feu | [ ] |
| Test de connexion RDP depuis un autre poste | [ ] |
| Connexion admin/admin fonctionne | [ ] |
| Toutes les fonctionnalités testées | [ ] |

---

## 9. Résolution des problèmes courants

### 9.1 Erreurs de connexion à la base de données

| Symptôme | Cause probable | Solution |
|----------|---------------|----------|
| `Unable to connect to any of the specified hosts` | WAMP arrêté | Lancer WAMP (icône verte) |
| `Unknown database 'm2l_integration'` | Base inexistante | Créer via phpMyAdmin (section 3.1) |
| `Access denied for user 'root'` | Mot de passe incorrect | Vérifier `DbConfig.cs` |
| `Table 'xxx' doesn't exist` | Tables non créées | Script SQL (section 3.2) |
| `SSL connection error` | MySQL 8+ SSL | Vérifier `SslMode=None` dans la connexion |

### 9.2 Erreurs de compilation

| Symptôme | Solution |
|----------|----------|
| `MySql.Data not found` | Restaurer les packages NuGet (section 5.2) |
| `Target framework not found` | Installer le SDK .NET 10.0 |

### 9.3 L'application se ferme immédiatement

Checklist à vérifier dans l'ordre :
1. ✅ WAMP démarré (icône verte) ?
2. ✅ Base `m2l_integration` existante ?
3. ✅ Tables créées (script SQL exécuté) ?
4. ✅ Au moins un utilisateur dans la table ?
5. ✅ Chaîne de connexion correcte dans `DbConfig.cs` ?

### 9.4 Port MySQL occupé

Si le port 3306 est déjà utilisé par un autre service, ajouter `Port=3307;` dans la chaîne de connexion :
```
Server=localhost;Port=3307;Database=m2l_integration;Uid=root;Pwd=;SslMode=None;
```

### 9.5 Le jury ne peut pas se connecter en RDP

| Symptôme | Solution |
|----------|----------|
| Connexion refusée | Activer Bureau à distance dans Paramètres |
| Timeout | Ouvrir port 3389 dans le pare-feu |
| Identifiants refusés | Utiliser un compte Windows avec mot de passe |
| Écran noir | Fermer la session locale avant connexion RDP |

---

## 10. Annexes

### 10.1 Commandes utiles

| Commande | Description |
|----------|-------------|
| `dotnet --version` | Version du SDK .NET installée |
| `dotnet build` | Compiler le projet |
| `dotnet run` | Compiler et lancer |
| `dotnet publish -c Release -r win-x64 --self-contained true` | Générer l'exécutable |
| `ipconfig` | Adresse IP de la machine |
| `mstsc` | Ouvrir Connexion Bureau à distance |

### 10.2 Identifiants par défaut

| Contexte | Login | Mot de passe | Rôle |
|----------|-------|-------------|------|
| Application M2L | `admin` | `admin` | Administrateur |
| Application M2L | `technicien` | `technicien` | Technicien |
| MySQL (WAMP) | `root` | *(vide)* | Admin BDD |

### 10.3 Ports réseau utilisés

| Service | Port | Protocole |
|---------|------|-----------|
| MySQL | 3306 | TCP |
| phpMyAdmin (Apache) | 80 | HTTP |
| Bureau à distance | 3389 | TCP/RDP |

---

> **Document rédigé dans le cadre du BTS SIO — Épreuve E5**
> Projet M2L Intégration — Application WinForms C# .NET 10
