# MiniAlertBot — Compiler et lancer avec VS Code

## 1. Prérequis

Installer :
- **Visual Studio Code** ;
- le **SDK .NET 9** (pas uniquement le runtime) ;
- l'extension VS Code **C# Dev Kit** (recommandée) ;
- **Postman** (facultatif : `curl` fonctionne aussi).

Vérifier dans le terminal intégré de VS Code (**Terminal > Nouveau terminal**) :

```bash
dotnet --version
dotnet --list-sdks
```

Le projet cible `net9.0` : il faut disposer d'un SDK capable de le compiler (de préférence **9.x**).

## 2. Installer le SDK .NET 9 si nécessaire

Le **SDK** permet de compiler et d'exécuter MiniAlertBot. Le **Runtime** seul ne suffit pas pour compiler.

### Vérifier si le SDK est déjà installé

Dans VS Code, ouvrir **Terminal > Nouveau terminal**, puis saisir :

```bash
dotnet --list-sdks
```

Si une version **9.0.xxx** apparaît, le SDK .NET 9 est installé : passer à la section suivante.

Si la commande `dotnet` est introuvable, ou si aucune version 9.0.xxx n'apparaît, installer le SDK :

### Windows

1. Ouvrir la page officielle : https://dotnet.microsoft.com/download/dotnet/9.0
2. Dans la rubrique **SDK 9.0**, télécharger l'installateur **Windows x64** (ou **Arm64** si votre ordinateur utilise un processeur ARM).
3. Exécuter le fichier téléchargé et suivre l'assistant d'installation.
4. **Fermer complètement VS Code, puis le rouvrir** pour actualiser les variables d'environnement.
5. Vérifier :

```powershell
dotnet --list-sdks
dotnet --version
```

### macOS

1. Ouvrir https://dotnet.microsoft.com/download/dotnet/9.0
2. Télécharger le **SDK** pour **macOS Arm64** (Apple Silicon : M1/M2/M3/M4…) ou **macOS x64** (processeur Intel).
3. Ouvrir le fichier `.pkg` et suivre les étapes.
4. Redémarrer le terminal de VS Code et exécuter :

```bash
dotnet --list-sdks
```

### Linux

Utiliser la procédure officielle adaptée à la distribution (Ubuntu, Debian, Fedora, etc.) :

https://learn.microsoft.com/dotnet/core/install/linux

Installer le paquet **SDK 9.0**, et non uniquement le runtime. Pour Ubuntu, après avoir configuré les dépôts Microsoft adaptés à votre version, la commande est généralement :

```bash
sudo apt update
sudo apt install dotnet-sdk-9.0
```

> La disponibilité de ce paquet dépend de la version d'Ubuntu et des dépôts configurés. Suivre la documentation Microsoft si le paquet est introuvable.

### Vérification finale

```bash
dotnet --list-sdks
```

Résultat attendu (numéro de correctif donné à titre d'exemple) :

```text
9.0.xxx [/chemin/vers/dotnet/sdk]
```

**Remarque :** `dotnet --version` peut afficher une version plus récente si plusieurs SDK sont installés. `dotnet --list-sdks` permet de vérifier précisément la présence du SDK 9.

## 3. Ouvrir le projet

1. Décompresser `MiniAlertBot-Lab.zip`.
2. Dans VS Code, choisir **Fichier > Ouvrir un dossier**.
3. Sélectionner le dossier **`MiniAlertBot-Lab`**.
4. Ouvrir **Terminal > Nouveau terminal**.

Les commandes ci-dessous partent du dossier `MiniAlertBot-Lab`.

## 4. Restaurer et compiler

```bash
dotnet restore MiniAlertBot/MiniAlertBot.csproj
dotnet build MiniAlertBot/MiniAlertBot.csproj
```

La compilation doit se terminer par **Build succeeded** (ou **Génération réussie**).

## 5. Lancer l'application

```bash
dotnet run --project MiniAlertBot/MiniAlertBot.csproj
```

Le serveur écoute à l'adresse **http://localhost:5000** (port défini dans `MiniAlertBot/Program.cs`).

Ouvrir dans le navigateur :

http://localhost:5000/

Résultat attendu :

```json
{"application":"Mini Alert Bot","status":"running"}
```

**Arrêter le serveur :** `Ctrl+C` dans le terminal.

### Rechargement automatique pendant les modifications

À la place de `dotnet run`, utiliser :

```bash
dotnet watch run --project MiniAlertBot/MiniAlertBot.csproj
```

## 6. Tester avec Postman

**Important :** enregistrer un destinataire **avant** d'envoyer une alerte. Le stockage est en mémoire et se vide à chaque redémarrage.

### Étape A — Enregistrer un destinataire

- Méthode : **POST**
- URL : `http://localhost:5000/api/recipients`
- Onglet **Body** : **raw** > **JSON**

```json
{
  "id": "admin01",
  "name": "Thomas",
  "channel": "teams-admin"
}
```

Cliquer sur **Send**. Réponse attendue : **HTTP 201 Created**.

### Étape B — Envoyer une alerte

- Méthode : **POST**
- URL : `http://localhost:5000/api/notify`
- Onglet **Body** : **raw** > **JSON**

```json
{
  "source": "Grafana",
  "server": "MYSQL-PROD-01",
  "metric": "CPU",
  "value": 94,
  "message": "CPU supérieur au seuil de 90 %",
  "severity": "CRITICAL",
  "recipientId": "admin01"
}
```

Cliquer sur **Send**. Réponse attendue : **HTTP 200 OK** :

```json
{"status":"delivered","destination":"console"}
```

L'alerte doit apparaître dans le terminal VS Code où `dotnet run` est exécuté.

### Étape C — Consulter les destinataires

- Méthode : **GET**
- URL : `http://localhost:5000/api/recipients`

Réponse attendue : **HTTP 200 OK**, avec la liste contenant `admin01`.

### Étape D — Tester une erreur

Remplacer `recipientId` par `inconnu` dans l'alerte et renvoyer la requête : **HTTP 404 Not Found** attendu.

## 7. Structure du projet

```text
MiniAlertBot-Lab/
└── MiniAlertBot/
    ├── Controllers/
    │   ├── NotifyController.cs
    │   └── RecipientsController.cs
    ├── Models/
    │   ├── AlertMessage.cs
    │   └── Recipient.cs
    ├── Services/
    │   ├── ConsoleNotificationService.cs
    │   └── RecipientStore.cs
    ├── Program.cs
    └── MiniAlertBot.csproj
```

- **`Program.cs`** : configure ASP.NET Core, les contrôleurs, le port et `RecipientStore` en Singleton.
- **`NotifyController.cs`** : reçoit les alertes et appelle le service console.
- **`RecipientsController.cs`** : enregistre et liste les destinataires.
- **`AlertMessage.cs`** : modèle et validation des alertes.
- **`ConsoleNotificationService.cs`** : affiche les notifications dans le terminal.
- **`RecipientStore.cs`** : conserve les destinataires en mémoire.

Dans cette **version initiale**, `NotifyController` instancie directement `ConsoleNotificationService` avec `new`. C'est volontaire : l'exercice suivant consiste à introduire l'injection de dépendances.

## 8. Problèmes fréquents

**`dotnet` n'est pas reconnu** : installer le SDK .NET 9, puis redémarrer VS Code et le terminal.

**Erreur `NETSDK1045` ou SDK incompatible** : vérifier `dotnet --list-sdks` et installer un SDK compatible avec `net9.0`.

**Le port 5000 est déjà utilisé** : arrêter l'autre application qui utilise ce port, ou modifier `builder.WebHost.UseUrls("http://localhost:5000")` dans `Program.cs` et adapter les URLs Postman.

**HTTP 404 « Destinataire inconnu »** : exécuter d'abord `POST /api/recipients` ; refaire cette étape après chaque redémarrage.

**HTTP 400** : vérifier les champs obligatoires, le JSON, la plage de `value` (0 à 100) et `severity` (`INFO`, `WARNING`, `CRITICAL`).

**Aucune notification dans le navigateur** : c'est normal pour cette première version. Les alertes s'affichent **dans le terminal**, pas sur une page Web.

## 9. Pour la suite

Une fois l'application comprise et testée, ouvrir `EXERCICES.md` à la racine du laboratoire : la première évolution consiste à remplacer la création directe de `ConsoleNotificationService` par une **injection de dépendances**.

Les dashboards **ServerWatch** et **IncidentDesk** seront utilisés dans les exercices ultérieurs. Ils ne sont pas nécessaires pour ce premier lancement.
