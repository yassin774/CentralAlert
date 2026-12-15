# MiniAlertBot — mise en service Azure (Single Tenant)

Cette version est configurée en **SingleTenant** (`appsettings.json`).
L'application **refuse de démarrer** tant que l'App ID, le secret et le Tenant ID ne sont pas renseignés : c'est normal.
Pour tester sans Azure (Bot Framework Emulator), remettre `"MicrosoftAppType": "MultiTenant"` avec des valeurs vides.

> Règle d'or : l'App Registration, l'Azure Bot et le compte Teams qui parle au bot doivent être dans **le même tenant**.

## 1. App Registration (Entra ID)
Entra ID → Inscriptions d'applications → Nouvelle inscription
- Nom : `MiniAlertBot`
- Type de compte : **Comptes dans cet annuaire d'organisation uniquement**
- URI de redirection : vide

Noter **ID d'application (client)** et **ID de l'annuaire (locataire)**.
Certificats et secrets → Nouveau secret client → copier la **Valeur** (affichée une seule fois).

## 2. Ressource Azure Bot
Créer une ressource → Azure Bot (ou https://portal.azure.com/#create/Microsoft.AzureBot)
- Niveau tarifaire : **F0 (gratuit)**
- Type d'application : **Single Tenant**
- Création de l'ID : **Utiliser l'inscription d'application existante** → coller App ID + Tenant ID

## 3. Secrets locaux (jamais dans Git)
Depuis le dossier du projet :
```bash
dotnet user-secrets init
dotnet user-secrets set "MicrosoftAppId" "<app-id>"
dotnet user-secrets set "MicrosoftAppPassword" "<secret>"
dotnet user-secrets set "MicrosoftAppTenantId" "<tenant-id>"
dotnet run
```

## 4. Tunnel HTTPS
```bash
devtunnel user login        # ou -g pour se connecter avec GitHub
devtunnel host -p 5000 --allow-anonymous
```
Azure Bot → Configuration → **Point de terminaison de messagerie** :
`https://<ton-tunnel>.devtunnels.ms/api/messages` → Appliquer.
Vérifier avec **Tester dans Web Chat**.

## 5. Canal Teams
Azure Bot → Canaux → **Microsoft Teams** → accepter → Appliquer.

## 6. Application Teams
Dans `appPackage/manifest.json`, remplacer `REMPLACER_PAR_MICROSOFT_APP_ID` par l'App ID.
Zipper **le contenu** du dossier (`manifest.json`, `color.png`, `outline.png` à la racine du zip, sans sous-dossier).
Teams → Applications → Gérer vos applications → **Charger une application personnalisée**.
(Alternative : dev.teams.microsoft.com → Apps → Import app.)

## 7. Test
1. Envoyer un message au bot dans Teams (conversation personnelle).
2. `GET http://localhost:5000/api/recipients` → récupérer l'`id`.
3. `POST http://localhost:5000/api/notify` avec cet `id` dans `recipientId`.

Les conversations sont en mémoire : après un redémarrage, renvoyer un message au bot avant de notifier.

## Erreurs fréquentes
| Erreur | Cause |
|---|---|
| `AAD App Creation Failed` / 401 sur Entra ID | Pas le droit de créer d'App Registration dans le tenant → demander à l'admin |
| `AADSTS700016` | App ID / Tenant ID incohérents ou bot pas dans le même tenant |
| 401 sur `/api/messages` | Secret ou Tenant ID erroné, ou `MicrosoftAppType` pas en SingleTenant |
| Le compte n'existe pas dans le client « Microsoft Services » | Connexion avec un compte personnel au lieu du compte de l'organisation |
| Chargement d'application personnalisée impossible | Sideloading désactivé par l'admin Teams |
