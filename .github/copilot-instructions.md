# Contexte projet - M2L Intégration

## Rôle attendu de GitHub Copilot
Tu m’assistes comme un binôme de développement pour un projet de **BTS SIO**.
Tu dois proposer des réponses :
- simples ;
- pédagogiques ;
- progressives ;
- directement exploitables dans **Visual Studio** ;
- adaptées à un niveau **BTS SIO** ;
- sans complexité inutile.

Tu dois éviter :
- les architectures trop avancées ;
- les design patterns surdimensionnés ;
- les frameworks inutiles ;
- le code trop abstrait ;
- les solutions difficiles à expliquer à l’oral.

Quand tu proposes du code :
- donne du code complet et exploitable ;
- précise dans quel fichier le mettre ;
- ajoute des commentaires simples ;
- explique brièvement le rôle du code ;
- reste cohérent avec l’existant du projet.

---

## Nom du projet
**M2L Intégration**

## Type de projet
Application **Windows Forms en C#** développée dans **Visual Studio**.

## Public visé
Étudiants de **BTS SIO**.

Le projet doit donc rester :
- compréhensible ;
- structuré ;
- démontrable à l’oral ;
- réaliste pour un étudiant.

---

## Contexte métier
La **Maison des Ligues de Lorraine (M2L)** héberge plusieurs ligues sportives dans ses locaux.

Les ligues occupent un ou plusieurs bureaux.
Le matériel informatique présent dans les bureaux des ligues est acheté par les ligues elles-mêmes.

Lorsqu’un nouveau poste ou une nouvelle imprimante doit être installé dans les locaux d’une ligue, une **procédure d’intégration** doit être suivie.

L’objectif de l’application est de permettre à la M2L de :
- gérer les ligues ;
- gérer les bureaux ;
- gérer les équipements ;
- gérer les fiches d’intégration des équipements ;
- savoir si un équipement est conforme ou non.

---

## Périmètre fonctionnel retenu
L’application doit gérer uniquement :

- les **ligues** ;
- les **bureaux** ;
- les **équipements** ;
- les **fiches d’intégration** ;
- les **utilisateurs** de l’application.

Le projet ne doit pas couvrir :
- la réservation des salles ;
- la gestion complète du réseau ;
- la paie ;
- la facturation ;
- la gestion complète de tout le parc informatique ;
- les fonctionnalités trop complexes hors périmètre.

---

## Entités principales
Le projet repose sur les tables suivantes :

- `utilisateur`
- `ligue`
- `bureau`
- `type_equipement`
- `equipement`
- `integration`

---

## Règles métier
Respecter les règles suivantes :

### Ligues
- une ligue possède un **code** et un **nom** ;
- une ligue peut occuper **un ou plusieurs bureaux**.

### Bureaux
- un bureau appartient à **une seule ligue** ;
- un bureau possède :
  - un bâtiment ;
  - un étage ;
  - un numéro de salle ;
  - un code bureau.

### Équipements
- un équipement appartient à **un seul bureau** ;
- un équipement a un **type** :
  - `POSTE`
  - `IMPRIMANTE`
- un équipement possède :
  - un numéro d’inventaire ;
  - une marque ;
  - un modèle ;
  - éventuellement un numéro de série ;
  - un numéro de prise ;
  - un nom réseau ;
  - un statut.

### Intégration
- un équipement possède **une seule fiche d’intégration** ;
- une fiche d’intégration contient :
  - antivirus installé ;
  - agent d’inventaire installé ;
  - IP automatique activée ;
  - sauvegarde activée ;
  - mises à jour automatiques activées ;
  - commentaire ;
  - conforme ou non conforme.

### Conformité
Un équipement est **conforme** si toutes les étapes suivantes sont validées :
- antivirus installé ;
- agent d’inventaire installé ;
- IP automatique activée ;
- sauvegarde activée ;
- mises à jour automatiques activées.

Sinon il est **non conforme**.

### Statut d’un équipement
Le statut d’un équipement peut être :
- `EN_ATTENTE`
- `INTEGRE`
- `NON_CONFORME`
- `HORS_SERVICE`

---

## Base de données
Le projet utilise :
- **MySQL**
- **WAMP**
- **phpMyAdmin**

Ne pas proposer :
- SQL Server ;
- Entity Framework ;
- migrations complexes.

Privilégier :
- **ADO.NET**
- **MySql.Data**
- requêtes SQL simples ;
- code clair et pédagogique.

---

## Architecture attendue
Utiliser une architecture simple, adaptée à des BTS SIO.

Organisation recommandée :

- `Forms`
- `Models`
- `DataAccess`
- `Services`
- `Utils`

### Rôle des dossiers
- `Forms` : fenêtres WinForms
- `Models` : classes métier simples
- `DataAccess` : accès base de données
- `Services` : logique métier simple
- `Utils` : aides techniques, validations, connexion, helpers

Ne pas proposer d’architecture trop lourde.

---

## Style de code attendu
Le code doit être :
- lisible ;
- simple ;
- bien nommé ;
- commenté sans excès ;
- cohérent dans tout le projet.

### Bonnes pratiques
- noms de classes clairs ;
- une responsabilité principale par classe ;
- méthodes courtes ;
- validation des champs avant insertion ;
- gestion simple des erreurs avec messages compréhensibles ;
- requêtes SQL paramétrées ;
- éviter les duplications de code.

### À éviter
- code trop “expert” ;
- lambdas complexes inutiles ;
- génériques avancés ;
- reflection ;
- surcouches inutiles ;
- injection de dépendances compliquée ;
- async/await partout sans besoin.

### Style de code spécifique
Utiliser un style de code niveau BTS SIO : simple, pédagogique, basé sur les fondamentaux de la programmation, notamment pour les getters/setters.

---

## Attentes sur les formulaires WinForms
Les formulaires doivent être :
- simples ;
- lisibles ;
- professionnels ;
- faciles à prendre en main.

### Contrôles souvent attendus
- `DataGridView`
- `TextBox`
- `ComboBox`
- `Label`
- `Button`
- `CheckBox`
- `GroupBox`

### Logique d’interface
Favoriser des écrans de gestion classiques :
- liste ;
- ajout ;
- modification ;
- suppression ;
- recherche ;
- détail.

---

## Fonctionnalités minimales attendues
Le projet doit permettre au minimum :

### Ligues
- ajouter une ligue ;
- modifier une ligue ;
- supprimer une ligue ;
- afficher la liste des ligues.

### Bureaux
- ajouter un bureau ;
- modifier un bureau ;
- supprimer un bureau ;
- afficher la liste des bureaux.

### Équipements
- ajouter un équipement ;
- modifier un équipement ;
- supprimer un équipement ;
- afficher la liste des équipements ;
- filtrer par bureau, ligue ou type.

### Intégrations
- créer une fiche d’intégration ;
- modifier une fiche d’intégration ;
- afficher le résultat de la conformité ;
- afficher les équipements conformes / non conformes.

### Utilisateurs
- connexion simple ;
- rôle administrateur ou technicien.

---

## Attentes quand tu proposes du code
Quand je te demande une fonctionnalité :

1. explique d’abord ce que tu fais ;
2. précise les fichiers à créer ou modifier ;
3. donne le code complet ;
4. commente le code de façon pédagogique ;
5. indique comment tester ;
6. reste cohérent avec l’architecture du projet.

---

## Attentes sur le SQL
Quand tu proposes du SQL :
- écris du SQL compatible **MySQL / phpMyAdmin** ;
- utilise une syntaxe propre ;
- évite les spécificités SQL Server ;
- privilégie des tables simples ;
- propose des clés primaires, étrangères et contraintes utiles ;
- reste cohérent avec les règles métier du projet.

---

## Attentes sur les réponses
Quand tu réponds :
- reste concret ;
- évite les longs discours théoriques ;
- propose des étapes de développement progressives ;
- garde un niveau BTS SIO ;
- aide à produire une application fonctionnelle et présentable à l’examen.

Si plusieurs solutions sont possibles, privilégie :
1. la plus simple ;
2. la plus pédagogique ;
3. la plus réaliste pour un étudiant de BTS SIO.

---

## Priorité absolue
L’objectif n’est pas de produire une application “parfaite” au sens industriel.
L’objectif est de produire une application :
- cohérente ;
- fonctionnelle ;
- bien structurée ;
- expliquable ;
- soutenable à l’oral ;
- adaptée aux compétences d’un étudiant de BTS SIO.