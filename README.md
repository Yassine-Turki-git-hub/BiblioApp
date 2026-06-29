# 📚 BiblioApp — Système de Gestion de Bibliothèque

An modern web application built with **ASP.NET Core MVC** and **.NET 10**, designed for efficient library operations, automated notifications, and seamless inventory tracking.

---

## 🚀 Fonctionnalités Clés

> 💡 **Le saviez-vous ?** Le système intègre un service d'arrière-plan autonome pour surveiller les dates limites et alerter les utilisateurs.

### 📋 Piliers du Système

* **📦 Inventaire Intelligent**
    * Gestion CRUD complète pour les *Auteurs* et *Livres*.
    * Filtres de recherche avancés (Titre, ISBN, disponibilité).
* **🔄 Flux d'Emprunts Proactif**
    * Processus d'emprunt et de retour fluide.
    * Alertes visuelles dynamiques selon l'urgence des échéances.
* **📧 Automatisation SMTP**
    * Rappels automatiques par email via un *Background Worker* (`DeadlineCheckerService`).

---

## 👤 Rôles & Cas d'Utilisation

L'application sépare distinctement les flux administratifs et le suivi automatisé :

### 🔸 Administration
* **Livres & Auteurs :** Ajout, modification et archivage sécurisé.
* **Suivi :** Contrôle total sur l'historique et le statut des emprunts.

### 🔸 Automatisation & Audit
* **Notifications :** Envoi automatique des confirmations d'emprunt et des alertes de retard.
* **Analyses :** Tableau de bord affichant les statistiques globales de la bibliothèque.

---

## 🏗️ Architecture & Structure de Données

Le projet respecte les principes de clean architecture et utilise **Entity Framework Core (Fluent API)** pour la gestion relationnelle (1:N).

### 📈 Diagramme de Cas d'Utilisation
<img width="640" height="440" alt="diagramme de cas d&#39;utilisation bg blanc" src="https://github.com/user-attachments/assets/8baa5c0f-ff9d-485c-8a36-7296574618e7" />


### 🗺️ Diagramme de Classes (Modèle de Données)
<img width="580" height="430" alt="diagramme de classes bg blanc" src="https://github.com/user-attachments/assets/88d5dcec-0424-4565-acc7-1b54c1d30122" />



---

## 🛠️ Stack Technique

| Technologie | Rôle |
| :--- | :--- |
| **.NET 10 / C#** | Framework principal & Logique métier |
| **ASP.NET Core MVC** | Architecture logicielle (Modèle-Vue-Contrôleur) |
| **Entity Framework Core** | ORM pour la communication avec la base de données |
| **SQL Server** | Base de données relationnelle |
| **Razor Engine & Tailwind** | Interface utilisateur dynamique et responsive |

---

## ⚙️ Installation et Démarrage

### 1. Prérequis
* [.NET 10 SDK](https://dotnet.microsoft.com/download)
* SQL Server (LocalDB ou instance Docker)

### 2. Configuration locale
Clonez le projet et configurez la chaîne de connexion dans le fichier `appsettings.json` :

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BiblioDb;Trusted_Connection=True;"
}
```
## 🎥 Demo


https://github.com/user-attachments/assets/fda605b6-4abd-466d-bbb1-5ebe484b809d





