# Cahier des charges - Gestion de bibliothèque universitaire

## 1. Contexte et problématique

Les bibliothèques universitaires doivent gérer un grand volume d’ouvrages et de transactions (prêt, retour, demande de réservation), souvent avec des processus manuels et des tableurs. Cela entraîne :
- pertes ou oublis de livres
- retards non signalés
- difficulté à suivre les emprunts des étudiants
- manque de statistiques et de reporting

## 2. Objectif du projet

Digitaliser et automatiser la gestion de la bibliothèque universitaire pour :
- réduire les pertes et vols de livres
- automatiser prêt/retour avec mise à jour des disponibilités
- faciliter la recherche de documents (titre, auteur)
- notifier les retards ou emprunts à échéance
- fournir des statistiques d’usage et des tableaux de bord

## 3. Périmètre fonctionnel

### 3.1. Authentification
- roles : Administrateur, Étudiant
- connexion via Matricule/mot de passe (pas email)
- redirection vers interface adaptée (admin ou étudiant)
- protection des données utilisateurs

### 3.2. Gestion des livres
- CRUD livres : titre, auteur, exemplaires, disponible
- affichage des livres disponibles
- recherche filtre par titre/auteur
- masquage dans les grilles des champs techniques (IdLivre)

### 3.3. Gestion des étudiants
- CRUD des utilisateurs (matricule, nom, email, mot de passe)
- consultation et modification du profil étudiant
- validation mot de passe (min 6 caractères)

### 3.4. Gestion des prêts/retours
- création de prêt (date emprunt, date retour prévue)
- validation disponibilité du livre
- retour : mise à jour `DateRetourReelle`, remise à jour stock
- calcul des retards et pénalités (si implémenté)

### 3.5. Notifications et alertes
- tableau de bord étudiant : nombre de prêts en cours, alertes prêts à rendre dans 2 jours
- coloration des alertes (vert/rouge)
- notification de retards et pénalités (prioritaire)

### 3.6. Statistiques
- nombre de prêts en cours & historiques
- livres les plus empruntés
- répartition par étudiant et période
- tableau de bord pour admin

## 4. Exigences non-fonctionnelles

- robustesse et tolérance aux pannes
- sécurisation des données personnelles (chiffrement mots de passe à ajouter)
- interface utilisateur ergonomique (WinForms)
- performances acceptables pour jeu de données universitaire
- maintenance et évolutivité (architecture modulaire)

## 5. Architecture technique

### 5.1. Technologies
- langage : C#
- interface : WinForms
- base de données : SQL Server
- framework : .NET 10 (net10.0-windows)

### 5.2. Organisation du code
- `FormLogin`, `FormAdmin`, `FormEtudiant`, `FormInscription`
- entités métiers : `Livre`, `Pret`, `Utilisateur`
- utilitaire DB : `Database.cs` (connexion, query)
- couches : UI -> logique métier (forms) -> DAL (SqlCommand/SqlDataAdapter)

### 5.3. Base de données (tables)
- `Livres` (IdLivre, Titre, Auteur, Exemplaires, Disponible)
- `Utilisateurs` (Id, Matricule, Nom, Email, MotDePasse, Role, EstValide)
- `Prets` (IdPret, IdEtudiant, IdLivre, DateEmprunt, DateRetourPrevue, DateRetourReelle)

## 6. Analyse UML

### 6.1. Diagramme de cas d’utilisation
- Acteurs : Étudiant, Administrateur
- Cas : Se connecter, S’inscrire, Rechercher livre, Emprunter livre, Retourner livre, Consulter prêt, Mettre à jour profil, Ajouter/supprimer livre (admin), Consulter statistiques.

### 6.2. Diagramme de classes (textuel)
- `Utilisateur`
  - attributs : Id, Nom, Email, MotDePasse, Role
  - méthodes : VérifierIdentifiants(), MettreAJourProfil()

- `Livre`
  - attributs : IdLivre, Titre, Auteur, Exemplaires, Disponible
  - méthodes : VerifierDisponibilite(), ReducExemplaires(), AugmenterExemplaires()

- `Pret`
  - attributs : IdPret, IdEtudiant, IdLivre, DateEmprunt, DateRetourPrevue, DateRetourReelle
  - méthodes : CalculerJoursRestants(), EstEnRetard(), TerminerPret()

- `Database`
  - méthode : GetConnection()

### 6.3. Diagramme de séquence (procédures principales)
- `ChargerLivresDispo()` : filtre -> requête SQL -> DataAdapter -> DataTable -> DataGridView
- `ChargerMesPrets()` : génération requête -> DataAdapter -> DataGridView
- `ChargerDashboard()` : requête certificat -> count, alertes -> texte de label
- `btnEnregistrerProfil_Click()` : validation form -> requête UPDATE -> message succès

## 7. Plan de déploiement

- explorer la base SQL Server locale / distante
- configurer `Database.cs` avec chaîne de connexion
- compiler solution, lancer FormLogin
- préparer script SQL pour tables + données initiales

## 8. Tests et validation

- tests fonctionnels manuels : création compte, connexion, prêt, retour, recherche, mise à jour profil
- cas d’erreurs : prêt livre indisponible, login invalide, champs vides
- test de performance : chargement grilles (plusieurs centaines d’entrées)

## 9. Évolution possible

- ajout des réservations de livres
- gestion automatique des pénalités (calcul par jour de retard)
- export PDF/Excel des statistiques
- ajout de roles supplémentaires (biblio, commis)
- version web (ASP.NET Core)
