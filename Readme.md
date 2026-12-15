# Mini Alert Bot — Préparation à l'entretien technique C#/.NET

## 1. Objectif de l'exercice

Tu disposes d'une semaine pour préparer ton entretien technique en développement C#/.NET.

Pour t'aider, une petite application appelée **Mini Alert Bot** t'est fournie avec son code source.

**Tu n'as pas à développer cette application à partir de zéro.**

Ton objectif est de l'exécuter, de comprendre son code et de t'en servir pour maîtriser les concepts fondamentaux de C# et d'ASP.NET Core.

À l'entretien, tu dois être capable d'expliquer ces concepts avec des exemples concrets, plutôt que de simplement réciter des définitions.

## 2. Présentation de l'application

Mini Alert Bot est une application développée en **C# avec ASP.NET Core (.NET 9)**.

Elle permet de recevoir une alerte provenant d'une application externe et de l'afficher dans une console.

Prenons un exemple : un outil de supervision appelé Grafana détecte que le processeur d'un serveur atteint 94 % d'utilisation.

Il transmet une alerte à Mini Alert Bot, qui la reçoit et l'affiche.

Dans cet exercice, nous utiliserons **Postman pour simuler Grafana**.

Le fonctionnement est donc :

```text
Postman
   |
   | Requête HTTP POST contenant du JSON
   v
Mini Alert Bot (ASP.NET Core)
   |
   | Traitement en C#
   v
Console
   |
   v
Affichage de la notification
```

## 3. Ce que tu dois faire

### Étape 1 — Exécuter l'application

À l'aide du README fourni :

1. Installer le SDK .NET 9 si nécessaire.
2. Ouvrir le projet dans VS Code.
3. Compiler et lancer l'application.
4. Utiliser Postman pour enregistrer un destinataire.
5. Envoyer une alerte.
6. Observer le résultat dans la console.

Le but est de voir concrètement ce que fait l'application avant de lire son code.

### Étape 2 — Comprendre le code

Ouvre les fichiers suivants dans VS Code :

- `Program.cs`
- `NotifyController.cs`
- `AlertMessage.cs`
- `ConsoleNotificationService.cs`
- `RecipientStore.cs`

Pour chacun, tu dois être capable d'expliquer son rôle et les principales instructions utilisées.

Ne cherche pas à mémoriser chaque ligne. Cherche à comprendre ce qui se passe pendant l'exécution.

### Étape 3 — Suivre l'exécution

Place un point d'arrêt (*breakpoint*) dans `NotifyController`.

Lance l'application en mode débogage, puis envoie une requête depuis Postman.

Observe :

- Quelle méthode est exécutée.
- Comment les données JSON deviennent un objet C#.
- Comment le contrôleur appelle le service d'affichage.
- Comment la notification apparaît dans la console.

L'objectif est de comprendre le parcours réel d'une requête.

## 4. Les concepts techniques à maîtriser

À partir de cette application, prépare les questions suivantes.

| Question d'entretien | Concept |
|---|---|
| Qu'est-ce que .NET ? | Plateforme .NET |
| À quoi sert ASP.NET Core ? | Développement Web |
| Quel est le rôle de `Program.cs` ? | Démarrage de l'application |
| Qu'est-ce qu'une API REST ? | API et HTTP |
| Quelle différence entre GET et POST ? | Méthodes HTTP |
| Qu'est-ce que JSON ? | Échange de données |
| Comment une requête arrive-t-elle dans `NotifyController` ? | Routing |
| À quoi sert un contrôleur ? | ASP.NET Core |
| Qu'est-ce qu'une classe et un objet ? | C# et POO |
| Comment le JSON devient-il un `AlertMessage` ? | Désérialisation |
| Comment `NotifyController` appelle-t-il `ConsoleNotificationService` ? | Appel de méthodes et instanciation |
| À quoi servent `Task`, `async` et `await` ? | Asynchronisme |
| Qu'est-ce qu'un `Dictionary` et un `ConcurrentDictionary` ? | Collections C# |

Pour chaque question, prépare :

1. Une explication simple avec tes propres mots.
2. Un exemple tiré du code de Mini Alert Bot.
3. Une démonstration dans VS Code si nécessaire.

## 5. Exercice oral

Imagine qu'un recruteur te demande :

**« Peux-tu m'expliquer comment fonctionne une API ASP.NET Core ? »**

Tu dois être capable de répondre en t'appuyant sur Mini Alert Bot.

Explique notamment :

- Comment une application externe envoie une requête HTTP.
- Comment ASP.NET Core identifie la méthode à exécuter.
- Comment les données JSON sont récupérées sous forme d'objet C#.
- Comment le programme traite ces données.
- Comment il renvoie une réponse HTTP.

Tu peux ouvrir le code pour illustrer ton explication.

## 6. Ce qu'on attend de toi

À la fin de cette première étape, tu dois pouvoir :

- Lancer et tester une application ASP.NET Core.
- Comprendre le rôle des principaux fichiers.
- Suivre une requête HTTP dans le débogueur.
- Expliquer les concepts C#/.NET rencontrés.
- Montrer dans le code un exemple concret de chaque concept.

**Tu n'as pas besoin de maîtriser tout .NET en une semaine.**

L'objectif est d'acquérir des bases techniques suffisamment solides pour comprendre les questions d'un recruteur, raisonner sur du code C# et expliquer clairement ce que tu as réalisé.

**Important : pour cette première étape, ne modifie pas l'application.** Les modifications et les nouveaux concepts seront introduits progressivement dans les exercices suivants.