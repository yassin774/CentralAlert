# Intégration Microsoft Teams — MiniAlertBot

## Fichiers ajoutés
- `Bots/TeamsBot.cs` : récupère la référence de conversation lorsqu'un utilisateur contacte le bot.
- `Bots/AdapterWithErrorHandler.cs` : adaptateur du SDK Bot Framework.
- `Controllers/MessagesController.cs` : expose `POST /api/messages`.
- `Services/ConversationStore.cs` : dictionnaire `ConcurrentDictionary` singleton des conversations.
- `Services/TeamsNotificationService.cs` : envoi proactif des notifications Teams.
- `appsettings.json` : paramètres de l'application bot (ne pas y enregistrer de vrais secrets).

## Fichiers modifiés
- `Program.cs` : injection de dépendances et choix du service Teams.
- `Controllers/NotifyController.cs` : conserve l'API existante et gère le cas d'une conversation absente.
- `MiniAlertBot.csproj` : package SDK Microsoft Bot Framework.

Les classes `ConsoleNotificationService`, `FileNotificationService`, `IncidentDeskService`, `IncidentDeskServiceAdapter`, `INotificationService`, `AlertMessage`, `RecipientStore` et `RecipientsController` ont été conservées.

## Configuration requise
1. Installer .NET 9 SDK, puis exécuter `dotnet restore` et `dotnet run`.
2. Créer/configurer l'identité du bot Microsoft et l'enregistrement Azure Bot ; renseigner `MicrosoftAppId` et `MicrosoftAppPassword` via secrets utilisateur ou variables d'environnement, jamais dans Git.
3. Exposer `http://localhost:5000` via un tunnel HTTPS (par exemple dev tunnel) et configurer l'endpoint de messagerie `https://<domaine>/api/messages` dans Azure Bot.
4. Configurer le canal Microsoft Teams et installer l'application bot dans Teams (manifest Teams avec le bon bot ID).
5. Démarrer une conversation personnelle avec le bot. Cela ajoute automatiquement un destinataire à `GET /api/recipients` dont l'`id` est l'identifiant Teams utilisé comme `RecipientId`.
6. Utiliser cet identifiant exact pour appeler `POST /api/notify`.

Exemple de corps JSON :
```json
{
  "source": "Grafana",
  "server": "srv-web-01",
  "metric": "CPU",
  "value": 92,
  "severity": "CRITICAL",
  "recipientId": "IDENTIFIANT_RETOURNE_PAR_API_RECIPIENTS",
  "message": "CPU au-dessus du seuil"
}
```

## Limites et précautions
- Le dictionnaire des conversations est **en mémoire** : un redémarrage efface les inscriptions.
- Le code vise les conversations personnelles Teams ; les conversations de canal ne sont pas inscrites.
- `POST /api/notify` n'a **pas d'authentification** dans l'exercice. Il faut la sécuriser avant une exposition publique.
- `MicrosoftAppType` et le type de compte Microsoft doivent être compatibles avec la configuration du bot ; la configuration fournie est un exemple.
- L'adaptateur Bot Framework utilisé ici privilégie la simplicité pédagogique ; vérifier la compatibilité du SDK et du déploiement cible.
- L'archive n'a pas été compilée ni testée sur un tenant Teams dans cet environnement.
