# Cloud-Native eCommerce App

This eCommerce App is built around three microservices:

- **Users Service**: Clean Architecture | PostgreSQL + Dapper.
- **Products Service**: N-Tier | MySQL + EF Core.
- **Orders Service**: N-Tier | MongoDB + EF Core.

### Users Service – Authentication

The Users Service uses **Microsoft Entra External ID** for authentication (OAuth 2.0 Authorization Code with PKCE).

User profiles are stored in PostgreSQL and linked to their Entra identities through `ExternalUserId`.

#### Test Accounts

John Doe / `john@josecarlosroman.com` / `JohnDoe123!`
Jane Doe / `jane@josecarlosroman.com` / `JaneDoe123!`

#### Obtaining an Access Token

To obtain an access token, configure OAuth 2.0 Authorization Code with PKCE as follows:

- **Auth URL** (see the `authorization_endpoint` in the document below)
- **Access Token URL** (see `token_endpoint` in the document below)
- **Client ID:** `d1783b1e-b639-473d-bcd0-8e5ce97b2029`
- **Scope:** `openid api://23dd9d6a-be08-4cd7-915e-b98d39df6a79/access_as_user`

**OpenID Connect configuration:** [View document](https://jcdotnet.ciamlogin.com/92110905-dd29-4822-908a-a2f8da7f11e5/v2.0/.well-known/openid-configuration)

Don't forget to include the acces token in the Authorization header when calling the API.

```http
Authorization: Bearer {access_token}
```
#### Testing with Postman

1. Import the Postman collection [Postman collection](postman/ecommerce-users.postman_collection.json).
2. Configure OAuth 2.0 Authorization Code with PKCE and the callback URL `https://login.microsoftonline.com/common/oauth2/nativeclient`.
3. Authenticate with a test account and click **Use Token**.

### Deployment to AKS

- **Users Service**: [Azure DevOps Repo](https://github.com/jcdotnet/azure-devops-users-microservice)
- **Products Service**: [Azure DevOps Repo](https://github.com/jcdotnet/azure-devops-products-microservice)
- **Orders Service**: [Azure DevOps Repo](https://github.com/jcdotnet/azure-devops-orders-microservice)