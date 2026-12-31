# Runbook de Deploy — Whenio (Custo Zero)

Guia passo a passo para subir o **Whenio** em produção usando **Azure for Students + GitHub Student Pack + free tiers permanentes**.

> **Escopo:** provisionamento guiado (manual via CLI/painel) para entender cada recurso de verdade. A automação com **Terraform** e **CD no GitHub Actions** fica para a próxima entrega.

---

## Visão Geral da Arquitetura

```text
[Navegador]
    │
    ▼
[Vercel — Next.js 16 (src/Whenio.Web)]
    │  SSR (connection + no-store) & Client Fetch (CORS)
    ▼
[Azure Container Apps — Whenio.Api :8080, minReplicas: 0]  ◄── pull anônimo ── [GHCR Público]
    ├──► [Neon PostgreSQL (SSL Require)]
    └──► [Azure Blob Storage — container 'frames' privado + SAS (15 min)]
              ▲
              └── [Navegador baixa a imagem direto pela SAS URL]
```

**Por que a API tem `Dockerfile` e o frontend não?**
- **Azure Container Apps** roda containers Docker genéricos → precisa de `Dockerfile` + *registry* (`ghcr.io`).
- **Vercel** gerencia o build do Next.js nativamente → conecta o repo, aponta para `src/Whenio.Web`, roda `npm run build`, serve estáticos via CDN e SSR via funções *serverless*.

---

## Matriz de Variáveis de Ambiente

| Onde | Nome | Exemplo / Origem | Obrigatória |
| :--- | :--- | :--- | :---: |
| Container Apps (*secret*) | `ConnectionStrings__Database` | `Host=<host>;Port=5432;Database=neondb;Username=<user>;Password=<pass>;SSL Mode=Require;` | Sim |
| Container Apps (*secret*) | `ConnectionStrings__BlobStorage` | `DefaultEndpointsProtocol=https;AccountName=<acct>;AccountKey=<key>;EndpointSuffix=core.windows.net` | Sim |
| Container Apps (*env*) | `Cors__AllowedOrigins__0` | `https://<seu-app>.vercel.app` *(sem `/` no final; múltiplas: `__1`, ...)* | Sim |
| Container Apps (*env*) | `AzureStorage__ContainerName` | `frames` *(padrão do `appsettings.json`)* | Não |
| Container Apps (*env*) | `AzureStorage__SasExpirationMinutes` | `15` *(padrão do `appsettings.json`)* | Não |
| Container Apps (*env*) | `ASPNETCORE_ENVIRONMENT` | `Production` *(já definida no `Dockerfile`)* | Já definida |
| Container Apps (*env*) | `ASPNETCORE_HTTP_PORTS` | `8080` *(já definida no `Dockerfile`)* | Já definida |
| Vercel (*build + runtime*) | `NEXT_PUBLIC_API_URL` | `https://<fqdn-api>` *(sem `/` no final)* | Sim |

> **Dica de ASP.NET Core:** `__` (dois underscores) nas variáveis de ambiente representa `:` no `appsettings.json`. Ex.: `Cors__AllowedOrigins__0` vira `Cors:AllowedOrigins:0`.

---

## Pré-requisitos Locais

Confirme que você tem:
- `az` (Azure CLI) logado: `az login`
- `docker` rodando
- `psql` (cliente PostgreSQL)
- `dotnet-ef` global (`dotnet tool list -g` — opcional atualizar com `dotnet tool update -g dotnet-ef`)
- Contas gratuitas criadas em **Neon**, **Azure for Students** e **Vercel**

---

## Passo 1 — Banco PostgreSQL no Neon

1. Crie um projeto gratuito no [Neon](https://neon.tech) (escolha uma região próxima, ex.: São Paulo se disponível ou US East).
2. No painel, copie as duas strings de conexão (formato URI `postgresql://...`):
   - **Direct connection** *(sem `-pooler` no host)*: usada **sempre** para *migrations* (DDL e *locks* de sessão não combinam com PgBouncer em *transaction mode*).
   - **Pooled connection** *(com `-pooler` no host)*: usa PgBouncer para reaproveitar conexões quando há várias réplicas.
3. Exporte a URL direta para usar no `psql`:
   ```bash
   export DATABASE_DIRECT_URL="postgresql://<user>:<pass>@<host-sem-pooler>/neondb?sslmode=require"
   ```
4. Converta a conexão para o formato **ADO.NET do Npgsql** (que a API `.NET` espera):
   ```text
   Host=<host>;Port=5432;Database=neondb;Username=<user>;Password=<pass>;SSL Mode=Require;
   ```
   > **Direct vs Pooled no início:** com `maxReplicas: 1` e baixo volume, usar o host **direct** no `ConnectionStrings__Database` é mais simples. Se quiser testar o `-pooler` (PgBouncer), adicione `Max Auto Prepare=0;` ao final da connection string.

---

## Passo 2 — Aplicar *Migrations* (Script SQL Idempotente)

Geramos um SQL seguro com `IF NOT EXISTS` checando `__EFMigrationsHistory` (pode rodar mais de uma vez sem duplicar nada):

```bash
dotnet ef migrations script \
  --idempotent \
  --project src/Whenio.Infrastructure \
  --startup-project src/Whenio.Api \
  --output /tmp/whenio-migrations.sql
```

Revise o arquivo se quiser (`less /tmp/whenio-migrations.sql`) e aplique no Neon usando a URL **direct**:

```bash
psql "$DATABASE_DIRECT_URL" -v ON_ERROR_STOP=1 -f /tmp/whenio-migrations.sql
```

Confirme que o schema `game` e as tabelas existem:

```bash
psql "$DATABASE_DIRECT_URL" -c "\dt game.*"
```

> Saída esperada: `game.challenges` e `game.matches`. Depois apague o arquivo temporário: `rm -f /tmp/whenio-migrations.sql`.

---

## Passo 3 — Azure Blob Storage (Container Privado + SAS)

A API gera URLs temporárias (SAS, 15 min) via `blobClient.GenerateSasUri(...)`, que exige **Shared Key** (connection string da conta). O container permanece **privado**.

Defina variáveis (o nome da Storage Account deve ter **3–24 caracteres, apenas letras minúsculas e números**, único globalmente):

```bash
export AZ_REGION="brazilsouth"         # ou "eastus"
export AZ_RG="rg-whenio"
export AZ_STORAGE_ACCOUNT="wheniostorage<seusdigitos>"
```

Crie o Resource Group, a Storage Account (bloqueando acesso público) e o container privado `frames`:

```bash
az group create -n "$AZ_RG" -l "$AZ_REGION"

az storage account create \
  -n "$AZ_STORAGE_ACCOUNT" \
  -g "$AZ_RG" \
  -l "$AZ_REGION" \
  --sku Standard_LRS \
  --kind StorageV2 \
  --allow-blob-public-access false

export BLOB_CS="$(az storage account show-connection-string \
  -n "$AZ_STORAGE_ACCOUNT" \
  -g "$AZ_RG" \
  -o tsv)"

az storage container create \
  --name frames \
  --connection-string "$BLOB_CS" \
  --public-access off
```

> **Por que `--connection-string`?** Em contas novas, o `--auth-mode login` costuma falhar com `AuthorizationPermissionMismatch` se seu usuário ainda não tiver a role RBAC *Storage Blob Data Contributor*.
>
> **Atenção:** nunca commite o valor de `$BLOB_CS` nem cole em arquivos do repositório.

---

## Passo 4 — Publicar Imagem Docker no GHCR

> **Atenção:** no GHCR o nome da imagem **precisa ser todo em minúsculas** (`vishet`, não `Vishet`).

1. Gere um **Personal Access Token (classic)** no GitHub (*Settings → Developer settings → Personal access tokens → Tokens (classic)*) com a permissão **`write:packages`** (guarde em segurança; não cole no chat nem no repo).
2. Faça login no GHCR, builde e envie a imagem (substitua `0.6.0` pela tag `api-vX.Y.Z` após o merge na `main`):
   ```bash
   export GH_USER="vishet"
   export API_VERSION="0.6.0"

   echo "<SEU_TOKEN_WRITE_PACKAGES>" | docker login ghcr.io -u "$GH_USER" --password-stdin

   docker build \
     -t "ghcr.io/${GH_USER}/whenio-api:${API_VERSION}" \
     -t "ghcr.io/${GH_USER}/whenio-api:latest" \
     .

   docker push "ghcr.io/${GH_USER}/whenio-api:${API_VERSION}"
   docker push "ghcr.io/${GH_USER}/whenio-api:latest"
   ```
3. **Passo obrigatório no primeiro push:** mesmo com o repositório público, o GitHub às vezes cria o pacote como **Private**. Acesse **GitHub → seu perfil → Packages → `whenio-api` → Package settings → Change visibility → Public**. Assim o Azure Container Apps faz *pull* anônimo sem precisar de token.

> **Segurança:** como a imagem é pública, **nunca** coloque segredos no `Dockerfile` ou no `appsettings.json`. Todos os segredos entram apenas em runtime no Passo 5.

---

## Passo 5 — Azure Container Apps (Plano Consumption, `minReplicas: 0`)

### 5.1 Habilitar providers e extensão (só na primeira vez)

```bash
az extension add --name containerapp --upgrade
az provider register --namespace Microsoft.App --wait
az provider register --namespace Microsoft.OperationalInsights --wait
```

### 5.2 Criar o Environment

```bash
export AZ_ACA_ENV="env-whenio"
export AZ_ACA_APP="whenio-api"

az containerapp env create \
  -n "$AZ_ACA_ENV" \
  -g "$AZ_RG" \
  -l "$AZ_REGION"

export ACA_ENV_ID="$(az containerapp env show \
  -n "$AZ_ACA_ENV" \
  -g "$AZ_RG" \
  --query id -o tsv)"
```

### 5.3 Criar o Container App com *secrets*, *scale-to-zero* e *probes*

Exporte a connection string do Neon no formato ADO.NET (ainda só no terminal):

```bash
export DB_ADO_CS="Host=<host>;Port=5432;Database=neondb;Username=<user>;Password=<pass>;SSL Mode=Require;"
```

Gere um manifesto temporário em `/tmp/whenio-api.yaml` *(fora do repositório, para nunca commitar segredos!)*:

```bash
cat > /tmp/whenio-api.yaml <<EOF
location: ${AZ_REGION}
properties:
  managedEnvironmentId: ${ACA_ENV_ID}
  configuration:
    secrets:
      - name: db-connection
        value: "${DB_ADO_CS}"
      - name: blob-connection
        value: "${BLOB_CS}"
    ingress:
      external: true
      targetPort: 8080
      allowInsecure: false
  template:
    scale:
      minReplicas: 0
      maxReplicas: 1
    containers:
      - name: whenio-api
        image: ghcr.io/${GH_USER}/whenio-api:${API_VERSION}
        resources:
          cpu: 0.25
          memory: 0.5Gi
        env:
          - name: ConnectionStrings__Database
            secretRef: db-connection
          - name: ConnectionStrings__BlobStorage
            secretRef: blob-connection
          - name: Cors__AllowedOrigins__0
            value: "http://localhost:3000"
        probes:
          - type: Startup
            httpGet:
              path: /health/ready
              port: 8080
              scheme: HTTP
            initialDelaySeconds: 2
            periodSeconds: 5
            timeoutSeconds: 5
            failureThreshold: 12
          - type: Liveness
            httpGet:
              path: /health/live
              port: 8080
              scheme: HTTP
            periodSeconds: 30
            timeoutSeconds: 3
            failureThreshold: 3
          - type: Readiness
            httpGet:
              path: /health/ready
              port: 8080
              scheme: HTTP
            periodSeconds: 15
            timeoutSeconds: 5
            failureThreshold: 3
EOF

az containerapp create \
  -n "$AZ_ACA_APP" \
  -g "$AZ_RG" \
  --yaml /tmp/whenio-api.yaml

rm -f /tmp/whenio-api.yaml
```

> **Por que cada probe aponta para uma rota diferente?**
> - `Startup` → `/health/ready`: espera o app e o Neon acordarem (até `12 × 5s = 60s`).
> - `Liveness` → `/health/live`: **não** toca no Neon (evita reiniciar a API em loop se o banco oscilar).
> - `Readiness` → `/health/ready`: tira a réplica de rotação se o banco ficar inacessível, sem matar o processo.

Pegue a URL pública (FQDN) da API:

```bash
export API_FQDN="$(az containerapp show \
  -n "$AZ_ACA_APP" \
  -g "$AZ_RG" \
  --query properties.configuration.ingress.fqdn -o tsv)"

echo "API URL: https://${API_FQDN}"
```

*(Note que `Cors__AllowedOrigins__0` começa com `http://localhost:3000` apenas como valor válido inicial — vamos atualizar para a URL real da Vercel logo no Passo 6!)*

---

## Passo 6 — Deploy do Frontend na Vercel

1. Acesse [vercel.com](https://vercel.com) → **Add New… → Project** → importe `Vishet/whenio`.
2. Configure:
   - **Framework Preset:** Next.js *(detectado automaticamente)*
   - **Root Directory:** `src/Whenio.Web`
   - **Node.js Version:** `24.x` *(nas configurações do projeto → General, caso não detecte)*
3. Em **Environment Variables**, adicione:
   - Name: `NEXT_PUBLIC_API_URL`
   - Value: `https://<API_FQDN>` *(exatamente a URL do Passo 5, **sem `/` no final**)*
4. Clique em **Deploy**.
5. Assim que a Vercel gerar a URL final (ex.: `https://whenio.vercel.app`), **atualize o CORS da API**:
   ```bash
   az containerapp update \
     -n "$AZ_ACA_APP" \
     -g "$AZ_RG" \
     --set-env-vars "Cors__AllowedOrigins__0=https://<seu-app>.vercel.app"
   ```

> **Lembrete:** variáveis `NEXT_PUBLIC_*` são embutidas no JS durante o build. Se `NEXT_PUBLIC_API_URL` mudar no futuro, faça um **Redeploy** na Vercel.

---

## Passo 7 — Popular o Primeiro Desafio Real em Produção

Como `DevSeeder` roda apenas em `Development`, o banco em produção começa vazio. Para publicar o primeiro desafio (até construirmos o fluxo dedicado na Entrega 5):

1. Gere dois UUIDs (um para o desafio, outro para o blob da imagem):
   ```bash
   export CHALLENGE_ID="$(python3 -c 'import uuid; print(uuid.uuid4())')"
   export FRAME_ID="$(python3 -c 'import uuid; print(uuid.uuid4())')"
   echo "CHALLENGE_ID=$CHALLENGE_ID | FRAME_ID=$FRAME_ID"
   ```
2. Suba o arquivo de imagem **sem extensão**, usando `$FRAME_ID` como nome e o `Content-Type` correto (`image/jpeg`, `image/png` ou `image/webp`):
   ```bash
   az storage blob upload \
     --connection-string "$BLOB_CS" \
     --container-name frames \
     --name "$FRAME_ID" \
     --file ./caminho/para/seu-frame.jpg \
     --content-type image/jpeg
   ```
3. Insira o desafio no Neon (respeitando `duration_seconds > 0` e `0 <= frame_second <= duration_seconds`):
   ```bash
   psql "$DATABASE_DIRECT_URL" -v ON_ERROR_STOP=1 <<SQL
   INSERT INTO game.challenges (id, title, daily, frame_id, frame_second, duration_seconds)
   VALUES ('${CHALLENGE_ID}', 'Título do Desafio', true, '${FRAME_ID}', 30, 300);
   SQL
   ```

---

## Checklist de Verificação Pós-Deploy

1. **Saúde da API** *(a 1ª chamada pode levar alguns segundos pelo cold start + wake-up do Neon)*:
   ```bash
   curl -i "https://${API_FQDN}/health/live"
   curl -i "https://${API_FQDN}/health"
   ```
   Esperado: `200 OK` (em `/health`, JSON com `"status":"Healthy"` e check `"database"`).

2. **OpenAPI/Scalar desabilitados em produção:**
   ```bash
   curl -i "https://${API_FQDN}/openapi/v1.json"
   ```
   Esperado: `404 Not Found`.

3. **Desafio diário e SAS URL:**
   ```bash
   curl -s "https://${API_FQDN}/challenges/daily"
   ```
   Esperado: JSON com `title`, `durationSeconds` e `frameUrl` HTTPS apontando para `*.blob.core.windows.net` com query string SAS (`sv=`, `se=`, `sp=r`, `sig=`), **sem** `frameSecond`.

4. **Fluxo completo no navegador (URL da Vercel):**
   - Frame carrega sem erro `403` / `404`.
   - Console do navegador sem erro de CORS.
   - Enviar palpite → `201 Created` (na aba Network, header `Location` começa com `https://`), exibe `score` e `targetSecond`.
   - Enviar segundo palpite no mesmo navegador → `409 Conflict` e aviso na tela.

5. **Custos (após 24–48 h):** conferir no **Azure Portal → Cost Management** se o consumo segue dentro das cotas gratuitas.

---

## Troubleshooting Rápido

| Sintoma | Causa provável | Como resolver |
| :--- | :--- | :--- |
| Container falha ao subir com `ImagePull` / `Unauthorized` | Pacote no GHCR ainda está privado | Mudar visibilidade para **Public** em *GitHub → Packages → whenio-api → Package settings* |
| Container reinicia em loop na criação | Falta `Cors__AllowedOrigins__0`, `ConnectionStrings__Database` ou `ConnectionStrings__BlobStorage` | Conferir logs: `az containerapp logs show -n "$AZ_ACA_APP" -g "$AZ_RG" --follow` |
| Erro de CORS no navegador | `Cors__AllowedOrigins__0` ainda está `http://localhost:3000` ou diferente da URL da Vercel | Atualizar com `az containerapp update --set-env-vars "Cors__AllowedOrigins__0=https://<url-exata>"` |
| Imagem não carrega (`403` do Blob) | `frame_id` no Postgres não bate com o nome do blob, ou SAS expirou (15 min) | Conferir blobs: `az storage blob list --connection-string "$BLOB_CS" --container-name frames -o table` |
| `404` em `/challenges/daily` | Nenhum registro com `daily = true` em `game.challenges` | Executar o **Passo 7** |
| Build na Vercel falha com `NEXT_PUBLIC_API_URL is not defined` | Env não configurada antes do build | Definir `NEXT_PUBLIC_API_URL` na Vercel e acionar **Redeploy** |

---

## Próximos Passos (Entrega 5)

- Automatizar build/push da imagem, migrations e atualização do Container App com **GitHub Actions (CD)**.
- Reproduzir e versionar essa infraestrutura usando **Terraform** (agora conhecendo cada recurso real na nuvem).
- Melhorias planejadas de UX/operação + issues abertas no repositório (alinhamento de pacotes `Microsoft.*` / Central Package Management e correção do wrapper `ProblemHttpResult` no `GlobalExceptionHandler`).
