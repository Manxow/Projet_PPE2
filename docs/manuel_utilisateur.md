# Manuel utilisateur — M2L Intégration

## 1. Introduction

### 1.1 Présentation

L'application **M2L Intégration** permet de gérer les équipements informatiques des ligues sportives hébergées par la Maison des Ligues de Lorraine. Elle permet de suivre les procédures d'intégration des postes et imprimantes, et de vérifier leur conformité.

### 1.2 Utilisateurs concernés

| Rôle           | Description                                          |
|----------------|------------------------------------------------------|
| Administrateur | Accès complet à toutes les fonctionnalités           |
| Technicien     | Accès aux ligues, bureaux, équipements et intégrations |

---

## 2. Connexion à l'application

### 2.1 Écran de connexion

Au lancement de l'application, un écran de connexion s'affiche.

**Champs à remplir :**

- **Login** : votre identifiant de connexion.
- **Mot de passe** : votre mot de passe.

**Boutons disponibles :**

| Bouton       | Action                                     |
|--------------|--------------------------------------------|
| Valider      | Tente la connexion avec les identifiants saisis |
| Annuler      | Ferme l'application                        |
| Afficher / Masquer | Affiche ou masque le mot de passe     |

**En cas d'erreur :**

- Si le login ou le mot de passe est incorrect, un message d'erreur s'affiche en rouge sous les champs.
- Si le compte est désactivé, la connexion est refusée.

> **Mot de passe oublié ?** Cliquez sur le lien "Mot de passe oublié" : un message vous indiquera de contacter l'administrateur.

---

## 3. Tableau de bord (écran principal)

Après connexion, l'écran principal affiche un **tableau de bord** avec les indicateurs suivants :

| Indicateur           | Description                                    | Code couleur                          |
|----------------------|------------------------------------------------|---------------------------------------|
| En attente           | Nombre d'équipements en attente d'intégration  | Orange si > 0, gris sinon            |
| Conformes            | Nombre d'équipements intégrés et conformes     | —                                     |
| Non conformes        | Nombre d'équipements non conformes             | Rouge si > 0, gris sinon             |
| Hors service         | Nombre d'équipements hors service              | —                                     |
| Total équipements    | Nombre total d'équipements                     | —                                     |
| Taux de conformité   | Pourcentage d'équipements conformes            | Vert ≥ 80%, orange ≥ 50%, rouge < 50% |

Le bas de l'écran affiche :
- L'état de la connexion à la base de données (connectée / non connectée).
- L'utilisateur connecté et son rôle.
- Le nombre de ligues et bureaux.

### 3.1 Menu principal

Le menu permet d'accéder aux différents modules :

| Menu          | Accès                | Description                        |
|---------------|----------------------|------------------------------------|
| Ligues        | Tous                 | Gestion des ligues sportives       |
| Bureaux       | Tous                 | Gestion des bureaux                |
| Équipements   | Tous                 | Gestion des équipements            |
| Utilisateurs  | Administrateur seul  | Gestion des comptes utilisateurs   |

> **Note :** Le menu "Utilisateurs" est grisé pour les techniciens.

---

## 4. Gestion des ligues

### 4.1 Accès

Menu → **Ligues**

### 4.2 Écran de gestion

L'écran affiche :
- Un **tableau** listant toutes les ligues (ID, Code, Nom).
- Un **formulaire** de saisie avec les champs Code et Nom.
- Des **boutons** d'action.

### 4.3 Actions disponibles

| Action    | Bouton     | Description                                              |
|-----------|------------|----------------------------------------------------------|
| Ajouter   | Ajouter    | Remplir les champs Code et Nom, puis cliquer sur Ajouter |
| Modifier  | Modifier   | Sélectionner une ligue dans le tableau, modifier les champs, puis cliquer sur Modifier |
| Supprimer | Supprimer  | Sélectionner une ligue, puis cliquer sur Supprimer. Une confirmation est demandée. |
| Vider     | Vider      | Réinitialise les champs et la sélection                  |
| Retour    | Retour     | Ferme la fenêtre et retourne au tableau de bord          |

### 4.4 Règles à respecter

- Le **code** et le **nom** sont obligatoires.
- Le code doit être **unique** (un message "doublon" s'affiche sinon).
- Une ligue ne peut pas être supprimée si elle possède encore des **bureaux**.

---

## 5. Gestion des bureaux

### 5.1 Accès

Menu → **Bureaux**

### 5.2 Écran de gestion

L'écran affiche :
- Un **tableau** listant tous les bureaux (ID, Code, Bâtiment, Étage, Salle, Ligue).
- Un **formulaire** de saisie avec les champs Code, Bâtiment, Étage, Salle, et une liste déroulante pour la Ligue.
- Des **boutons** d'action.

### 5.3 Actions disponibles

| Action    | Bouton     | Description                                              |
|-----------|------------|----------------------------------------------------------|
| Ajouter   | Ajouter    | Remplir tous les champs et sélectionner une ligue, puis cliquer sur Ajouter |
| Modifier  | Modifier   | Sélectionner un bureau, modifier les champs, puis cliquer sur Modifier |
| Supprimer | Supprimer  | Sélectionner un bureau, puis cliquer sur Supprimer       |
| Vider     | Vider      | Réinitialise les champs et la sélection                  |
| Retour    | Retour     | Ferme la fenêtre et retourne au tableau de bord          |

### 5.4 Règles à respecter

- Tous les champs sont obligatoires (Code, Bâtiment, Étage, Salle).
- Une **ligue** doit être sélectionnée.
- Le code bureau doit être **unique**.
- Un bureau ne peut pas être supprimé s'il contient encore des **équipements**.

---

## 6. Gestion des équipements

### 6.1 Accès

Menu → **Équipements**

### 6.2 Écran de gestion

L'écran affiche :
- Des **filtres** en haut : par type, conformité, ligue et bureau.
- Un **tableau** listant les équipements (Type, Inventaire, Marque, Modèle, N° série, N° prise, Nom réseau, Statut, Bureau, Ligue).
- Un **formulaire** de saisie pour les données de l'équipement.
- Des **boutons** d'action.

### 6.3 Filtres de recherche

| Filtre        | Valeurs possibles                        |
|---------------|------------------------------------------|
| Type          | Tous, POSTE, IMPRIMANTE                 |
| Conformité    | Tous, Conformes, Non conformes           |
| Ligue         | Tous, ou le nom d'une ligue             |
| Bureau        | Tous, ou le code d'un bureau            |

> Les filtres se combinent entre eux. La grille se met à jour automatiquement quand un filtre change.

### 6.4 Actions disponibles

| Action       | Bouton        | Description                                         |
|--------------|---------------|-----------------------------------------------------|
| Ajouter      | Ajouter       | Remplir le formulaire puis cliquer sur Ajouter      |
| Modifier     | Modifier      | Sélectionner un équipement, modifier, puis cliquer sur Modifier |
| Supprimer    | Supprimer     | Sélectionner un équipement puis cliquer sur Supprimer |
| Intégration  | Intégration   | Sélectionner un équipement puis cliquer pour ouvrir la fiche d'intégration |
| Vider        | Vider         | Réinitialise les champs et la sélection             |
| Retour       | Retour        | Ferme la fenêtre                                    |

### 6.5 Champs du formulaire

| Champ             | Obligatoire | Description                           |
|-------------------|-------------|---------------------------------------|
| Type              | Oui         | POSTE ou IMPRIMANTE                   |
| N° inventaire     | Oui         | Numéro d'inventaire unique            |
| Marque            | Non         | Marque de l'équipement                |
| Modèle            | Non         | Modèle de l'équipement                |
| N° série          | Non         | Numéro de série (optionnel)           |
| N° prise          | Non         | Numéro de prise réseau                |
| Nom réseau        | Non         | Nom de l'équipement sur le réseau     |
| Statut            | Oui         | EN_ATTENTE, INTEGRE, NON_CONFORME, HORS_SERVICE |
| Bureau            | Oui         | Bureau de rattachement                |

---

## 7. Fiche d'intégration

### 7.1 Accès

Depuis l'écran Équipements → sélectionner un équipement → cliquer sur **Intégration**.

### 7.2 Écran de la fiche

L'écran affiche :
- Le **nom de l'équipement** concerné (numéro d'inventaire, type, bureau).
- **5 cases à cocher** correspondant aux étapes de la procédure d'intégration.
- Un champ **commentaire** libre.
- Un **indicateur de conformité** (Conforme : OUI / NON).

### 7.3 Les 5 étapes de la procédure

| Étape                          | Case à cocher       |
|--------------------------------|---------------------|
| Antivirus installé             | ☐ Antivirus         |
| Agent d'inventaire installé    | ☐ Agent inventaire  |
| IP automatique (DHCP) activée  | ☐ IP automatique    |
| Sauvegarde activée             | ☐ Sauvegarde        |
| Mises à jour auto activées     | ☐ Mises à jour      |

### 7.4 Indicateur de conformité

L'indicateur se met à jour **en temps réel** lorsque vous cochez ou décochez une case :

| État                         | Affichage                    |
|------------------------------|------------------------------|
| Toutes les cases cochées     | **Conforme : OUI** (en vert) |
| Au moins une case décochée   | **Conforme : NON** (en rouge)|

### 7.5 Enregistrement

- Cliquez sur **Enregistrer** pour sauvegarder la fiche.
- L'enregistrement met automatiquement à jour le **statut** de l'équipement :
  - Si conforme → statut passe à `INTEGRE`
  - Si non conforme → statut passe à `NON_CONFORME`
- Cliquez sur **Fermer** pour quitter sans enregistrer.

---

## 8. Gestion des utilisateurs (administrateur uniquement)

### 8.1 Accès

Menu → **Utilisateurs** (accessible uniquement pour le rôle ADMIN).

### 8.2 Écran de gestion

L'écran affiche :
- Un **tableau** listant les utilisateurs (ID, Login, Rôle, Actif).
- Un **formulaire** de saisie : Login, Mot de passe, Rôle (ADMIN/TECHNICIEN), Actif (case à cocher).

> Le mot de passe est masqué dans le tableau pour des raisons de sécurité.

### 8.3 Actions disponibles

| Action    | Bouton     | Description                                              |
|-----------|------------|----------------------------------------------------------|
| Ajouter   | Ajouter    | Remplir login + mot de passe + rôle + actif, puis cliquer sur Ajouter |
| Modifier  | Modifier   | Sélectionner un utilisateur, modifier les champs, puis cliquer sur Modifier. Le mot de passe est optionnel (vide = pas de changement). |
| Supprimer | Supprimer  | Sélectionner un utilisateur puis cliquer sur Supprimer   |
| Vider     | Vider      | Réinitialise les champs et la sélection                  |
| Retour    | Retour     | Ferme la fenêtre                                         |

### 8.4 Règles à respecter

- Le **login** est obligatoire et unique.
- Le **mot de passe** est obligatoire à l'ajout, optionnel à la modification.
- Le **rôle** doit être ADMIN ou TECHNICIEN.
- Un compte peut être **désactivé** (case "Actif" décochée) : il ne pourra plus se connecter.

---

## 9. Navigation générale

### 9.1 Principes de navigation

- Chaque module s'ouvre dans une **fenêtre modale** (la fenêtre principale reste en arrière-plan).
- Le bouton **Retour** ferme la fenêtre courante et retourne au tableau de bord.
- Le tableau de bord se **rafraîchit automatiquement** après la fermeture de chaque fenêtre.

### 9.2 Messages courants

| Message                                        | Signification                                   |
|------------------------------------------------|-------------------------------------------------|
| "Bureau ajouté avec succès."                   | L'opération d'ajout a réussi                    |
| "Ce code de bureau existe déjà."               | Le code saisi est déjà utilisé (doublon)        |
| "Sélectionne un bureau à modifier."            | Aucune ligne n'est sélectionnée dans le tableau |
| "Impossible de supprimer ce bureau..."         | Le bureau contient encore des équipements       |
| "Identifiants invalides ou compte inactif."    | Login/mot de passe incorrect ou compte désactivé |
| "Conforme : OUI / NON"                        | Résultat de la vérification de conformité       |
