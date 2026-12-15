# Infrastructure Service Portal – Kubernetes, Argo CD & GitOps Learning Project

A practical DevOps learning project demonstrating Docker, Kubernetes, Helm, Argo CD, GitOps, GitHub Actions, GitHub Container Registry (GHCR), and multi-environment deployments.

The purpose of this project is to understand how application changes move from a developer's computer to a running application in Kubernetes.

---

# 1. Project Overview

The Infrastructure Service Portal is a small application consisting of:

- **Frontend:** ASP.NET Core Razor Pages
- **API:** ASP.NET Core Web API
- **Database:** PostgreSQL
- **Containers:** Docker
- **Container Registry:** GitHub Container Registry (GHCR)
- **Orchestration:** Kubernetes (KIND)
- **Deployment packaging:** Helm
- **GitOps:** Argo CD
- **CI/CD:** GitHub Actions
- **Version control:** Git and GitHub

## What we are learning

1. How to containerize an application with Docker.
2. How to deploy applications to Kubernetes.
3. How to manage Kubernetes resources using Helm.
4. How GitOps works.
5. How Argo CD connects GitHub to Kubernetes.
6. How automatic synchronization works.
7. How self-healing and pruning work.
8. How to roll back application changes.
9. How to manage permissions using RBAC.
10. How to manage multiple environments using ApplicationSet.
11. How GitHub Actions builds and pushes Docker images.
12. How to automate image updates in Helm values.
13. How to connect the complete CI/CD and GitOps workflow.

---

# 2. Important Project Information

| Item | Value |
|---|---|
| GitHub repository | https://github.com/Obaidkhan19/infra-service-portal |
| Git branch | main |
| Argo CD namespace | argocd |
| Original application | infra-portal |
| Helm chart | helm/infra-portal |
| AppProject | infra-portal-project |
| Kubernetes context | kind-infra-portal |
| Container registry | ghcr.io |
| Local cluster | KIND |

## Project directory structure

```text
infra-service-portal/
│
├── .github/
│   └── workflows/
│       └── build-push.yaml
│
├── argocd/
│   ├── infra-portal-appset.yaml
│   └── other Argo CD configuration files
│
├── helm/
│   └── infra-portal/
│       ├── Chart.yaml
│       ├── values.yaml
│       ├── values/
│       │   ├── dev.yaml
│       │   ├── staging.yaml
│       │   └── production.yaml
│       │
│       └── templates/
│           ├── api.yaml
│           ├── frontend.yaml
│           ├── database.yaml
│           └── secret.yaml
│
└── src/
    ├── ServiceApi/
    │   └── Dockerfile
    │
    └── ServiceFrontend/
        └── Dockerfile
```

---

# 3. What Is GitOps?

GitOps means using Git as the single source of truth for the desired application and infrastructure configuration.

In simple words:

We write the configuration in GitHub. Argo CD checks GitHub and makes sure Kubernetes has the same configuration.

## Traditional deployment

A developer manually deploys an application using commands or scripts.

```text
Developer
    |
    v
Build application
    |
    v
Deploy manually
    |
    v
Kubernetes
```

## GitOps deployment

```text
Developer
    |
    v
GitHub Repository
    |
    v
Argo CD
    |
    v
Kubernetes Cluster
```

Argo CD continuously compares the configuration in Git with the actual configuration in Kubernetes.

## What does single source of truth mean?

Git contains the desired configuration.

For example, Git says:

```yaml
api:
  replicas: 5
```

This means we want five API replicas in Kubernetes.

If somebody manually changes the deployment to two replicas, the live cluster no longer matches Git.

Argo CD can detect this difference and correct it when self-healing is enabled.

---

# 4. What Is Argo CD?

Argo CD is a GitOps continuous delivery tool for Kubernetes.

It watches a Git repository and deploys the Kubernetes configuration stored there.

Argo CD supports:

- Kubernetes YAML manifests
- Helm
- Kustomize
- Git repositories
- Automated synchronization
- Health monitoring
- Drift detection
- Rollback through Git history and other supported mechanisms
- ApplicationSet for generating multiple applications

## What Argo CD does

1. Connects to GitHub.
2. Reads the desired configuration.
3. Renders Helm charts or other Kubernetes manifests.
4. Compares desired state with live Kubernetes resources.
5. Reports whether the application is Synced or OutOfSync.
6. Applies changes when synchronization is requested or automated.

Important:

Argo CD does not build Docker images in our current setup. GitHub Actions does that.

Argo CD deploys the image version specified in Git.

---

# 5. Installing Argo CD

Create the namespace:

```bash
kubectl create namespace argocd
```

Install Argo CD:

```bash
kubectl apply -n argocd \
-f https://raw.githubusercontent.com/argoproj/argo-cd/stable/manifests/install.yaml
```

Check the pods:

```bash
kubectl get pods -n argocd -w
```

Check the services:

```bash
kubectl get svc -n argocd
```

Check deployments:

```bash
kubectl get deployments -n argocd
```

Check StatefulSets:

```bash
kubectl get statefulsets -n argocd
```

The pods should become Running and Ready.

## Accessing the Argo CD UI

Use port forwarding:

```bash
kubectl port-forward svc/argocd-server -n argocd 8081:443
```

Open:

```text
https://localhost:8081
```

The browser may show a certificate warning because this is a local development setup.

## Initial admin password

```bash
kubectl get secret argocd-initial-admin-secret \
-n argocd \
-o jsonpath="{.data.password}" | base64 -d

echo
```

Username:

```text
admin
```

Use the password returned by the command.

## Argo CD CLI

The project uses Argo CD CLI v3.6.7+.

Port-forward for CLI access:

```bash
kubectl port-forward svc/argocd-server -n argocd 8082:443
```

Keep this command running in a separate terminal.

Login:

```bash
argocd login localhost:8082 --username admin --insecure
```

List applications:

```bash
argocd app list
```

Inspect an application:

```bash
argocd app get infra-portal
```

---

# 6. Argo CD Components

Argo CD consists of several components.

## API Server

The API Server provides the user interface, CLI access, and API access.

It receives requests from the UI and CLI.

## Repo Server

The Repository Server connects to Git repositories.

It downloads configuration and renders Helm charts, Kustomize configurations, and Kubernetes manifests.

## Application Controller

The Application Controller compares the desired configuration in Git with the live Kubernetes state.

It detects differences and performs reconciliation when synchronization is enabled.

## ApplicationSet Controller

The ApplicationSet Controller generates Argo CD Applications automatically from templates and generators.

We use it to create Dev, Staging, and Production applications.

## Redis

Redis provides caching and supports Argo CD internal operations.

## Dex

Dex provides identity integration for supported authentication providers.

## Notifications

The notifications component can send application status notifications when configured.

---

# 7. Connecting GitHub to Argo CD

Our repository:

```text
https://github.com/Obaidkhan19/infra-service-portal.git
```

Branch:

```text
main
```

Helm chart path:

```text
helm/infra-portal
```

Destination cluster:

```text
https://kubernetes.default.svc
```

Destination namespace for the original application:

```text
default
```

## Creating the original Application

The important settings are:

| Setting | Value |
|---|---|
| Application name | infra-portal |
| Project | default initially; later infra-portal-project |
| Repository | GitHub repository |
| Revision | main |
| Path | helm/infra-portal |
| Destination | Kubernetes in-cluster |
| Namespace | default |

Argo CD reads the Helm chart from GitHub and deploys its rendered Kubernetes resources.

## Check the application

```bash
argocd app get infra-portal
```

Or:

```bash
kubectl get applications -n argocd
```

---

# 8. Understanding Sync Status and Health Status

These are two different things.

## Sync Status

| Status | Meaning |
|---|---|
| Synced | Git and Kubernetes configuration match |
| OutOfSync | Git and Kubernetes configuration differ |
| Unknown | Argo CD cannot determine the sync status |

## Health Status

| Status | Meaning |
|---|---|
| Healthy | Resources are working correctly |
| Progressing | Resources are becoming ready |
| Degraded | A resource has a problem |
| Missing | An expected resource is missing |
| Suspended | A resource is intentionally suspended |
| Unknown | Health cannot be determined |

Important:

An application can be Synced but not Healthy.

For example, Kubernetes may have received the correct Deployment configuration, but the application pods may fail to start.

## Refresh versus Sync

**Refresh:**

Argo CD checks Git and compares the configuration.

It does not deploy the changes by itself.

**Sync:**

Argo CD applies the desired configuration to Kubernetes.

---

# 9. Manual Synchronization

We first learned how to deploy changes manually.

Example:

1. Change a value in Helm.
2. Commit the change.
3. Push to GitHub.
4. Argo CD detects the change.
5. The application becomes OutOfSync.
6. Click Sync in the Argo CD UI.

Or use the CLI:

```bash
argocd app sync infra-portal
```

This demonstrates the manual GitOps deployment process.

---

# 10. Automatic Synchronization

Manual synchronization requires someone to click Sync.

Automatic synchronization allows Argo CD to deploy changes after detecting them in Git.

Example Application configuration:

```yaml
syncPolicy:
  automated:
    enabled: true
    prune: true
    selfHeal: true
```

## How it works

1. Developer changes a Helm value.
2. Developer pushes the change to GitHub.
3. Argo CD detects the difference.
4. Argo CD automatically applies the change.
5. Kubernetes updates the application.

We tested this by changing API replica values.

The application updated without manually clicking Sync.

---

# 11. Self-Healing

Self-healing means Argo CD corrects manual changes made directly in Kubernetes when they differ from Git.

Example:

Git desired state:

```yaml
api:
  replicas: 5
```

Manually change the live Deployment:

```bash
kubectl scale deployment infra-portal-api --replicas=2
```

Check:

```bash
kubectl get deployment infra-portal-api
```

With automated synchronization and `selfHeal: true`, Argo CD detects the difference and restores the Deployment to five replicas.

## Our practical result

We had five replicas in Git.

We manually scaled the live Deployment to two.

Kubernetes returned to five replicas.

**What we learned:**

Git is the source of truth. Manual changes to managed resources can be overwritten by Argo CD.

---

# 12. Pruning

Pruning means deleting Kubernetes resources that were removed from Git.

Example:

1. Create a ConfigMap manifest in Git.
2. Push it to GitHub.
3. Argo CD creates the ConfigMap.
4. Delete the manifest from Git.
5. Push the deletion.
6. Argo CD detects that the resource is no longer desired.
7. With pruning enabled, Argo CD deletes the ConfigMap.

## Our practical test

We created a temporary `prune-test.yaml` ConfigMap.

Argo CD deployed it.

We removed the file from Git and pushed again.

Argo CD deleted the ConfigMap.

**What we learned:**

Pruning keeps the cluster aligned with Git by removing resources that are no longer defined.

Be careful: deleting a manifest from Git can delete the corresponding live resource.

---

# 13. Rollback

Rollback means returning to an earlier application configuration.

In GitOps, the recommended normal approach is to revert the Git commit.

Example:

```bash
git log --oneline
```

Find the commit that introduced the unwanted change.

Revert it:

```bash
git revert COMMIT_ID
```

Push the revert:

```bash
git push origin main
```

Argo CD detects the new Git state and deploys the reverted configuration.

## Why use Git revert?

Git history stays clear.

The repository continues to describe the desired state.

Other team members can see exactly what was reverted and why.

## Argo CD rollback

Argo CD has rollback functionality, but with automated synchronization, Git may immediately restore the version defined in the repository.

For normal GitOps workflows, prefer reverting Git.

## Helm rollback

`helm rollback` is common when Helm directly manages the application release.

In our project, Argo CD reads and renders Helm charts. We therefore manage the desired deployment version through Git.

---

# 14. Helm in This Project

Helm is a package manager for Kubernetes.

It helps us manage multiple Kubernetes YAML files as one chart.

Our chart:

```text
helm/infra-portal/
```

Important files:

```text
Chart.yaml
values.yaml
templates/
```

## Chart.yaml

Contains chart information such as its name and version.

## values.yaml

Contains the default application configuration.

Example:

```yaml
api:
  image: ghcr.io/obaidkhan19/infra-portal-api:IMAGE_TAG
  replicas: 3

frontend:
  image: ghcr.io/obaidkhan19/infra-portal-frontend:IMAGE_TAG
  replicas: 1
```

## templates

The templates convert Helm values into Kubernetes resources.

For example:

- `api.yaml` creates the API Deployment and Service.
- `frontend.yaml` creates the frontend Deployment and Service.
- `database.yaml` creates database resources.
- `secret.yaml` creates the configured Secret resource.

## Why Helm?

Without Helm, we might maintain separate YAML files for every environment.

With Helm, we can reuse one chart and provide different values for each environment.

---

# 15. AppProject

An AppProject provides logical grouping and restrictions for Argo CD applications.

Our project:

```text
infra-portal-project
```

It can control:

- Which Git repositories are allowed.
- Which destination clusters are allowed.
- Which namespaces are allowed.
- Which Kubernetes resource kinds are allowed.
- Which resource kinds are denied.

## Why use AppProject?

It helps control what an Argo CD application is allowed to deploy.

It is especially useful when several teams or environments share one Argo CD installation.

---

# 16. RBAC and User Permissions

RBAC means Role-Based Access Control.

It defines what a user is allowed to do.

For example:

| Role | Permissions |
|---|---|
| Admin | Manage applications and configuration |
| Developer | Inspect applications and permitted resources |
| Viewer | Read application information |

We configured local developer/viewer accounts and tested access.

The viewer could inspect resources but could not perform synchronization.

A permission-denied result when attempting a prohibited action is expected.

**What we learned:**

Not every user should have permission to change or deploy applications.

---

# 17. Multi-Environment Deployment

We created three separate environments:

| Environment | Kubernetes namespace | Purpose |
|---|---|---|
| Dev | infra-portal-dev | Development and initial testing |
| Staging | infra-portal-staging | Testing before release |
| Production | infra-portal-production | Live application environment |

Each environment has its own Kubernetes resources.

Each has its own frontend, API, database, and configuration.

## Environment-specific Helm values

```text
helm/infra-portal/
│
├── values.yaml
│
└── values/
    ├── dev.yaml
    ├── staging.yaml
    └── production.yaml
```

Example replica configuration:

| Environment | API replicas | Frontend replicas |
|---|---:|---:|
| Dev | 1 | 1 |
| Staging | 2 | 1 |
| Production | 5 | 1 |

These are the environment replica settings established in our project.

## Why separate environments?

Dev is used to test changes.

Staging is used to test changes before release.

Production is used by real users.

The environments can have separate databases, secrets, configuration, permissions, and application versions.

Important: Separate namespaces provide logical separation inside a cluster. They are not the same as separate physical Kubernetes clusters.

---

# 18. ApplicationSet

ApplicationSet automatically creates multiple Argo CD Applications from one template.

Without ApplicationSet, we would manually create separate Applications for Dev, Staging, and Production.

With ApplicationSet, we define the environments once.

Our file:

```text
argocd/infra-portal-appset.yaml
```

The generator:

```yaml
generators:
  - list:
      elements:
        - environment: dev
        - environment: staging
        - environment: production
```

The template creates names such as:

```text
infra-portal-dev
infra-portal-staging
infra-portal-production
```

It also assigns the correct namespace:

```yaml
destination:
  server: https://kubernetes.default.svc
  namespace: 'infra-portal-{{environment}}'
```

And the matching Helm values file:

```yaml
helm:
  valueFiles:
    - values/{{environment}}.yaml
```

## ApplicationSet controller problem

Initially, the ApplicationSet controller crashed because the ApplicationSet CRD was missing.

We installed the matching CRD:

```bash
kubectl apply --server-side --force-conflicts \
-f https://raw.githubusercontent.com/argoproj/argo-cd/v3.6.6/manifests/crds/applicationset-crd.yaml
```

Restarted the controller:

```bash
kubectl rollout restart deployment \
argocd-applicationset-controller -n argocd
```

Checked the pods:

```bash
kubectl get pods -n argocd
```

The controller became Running.

## Verify generated Applications

```bash
kubectl get applications -n argocd
```

Check ownership:

```bash
kubectl get applications -n argocd -o yaml
```

The generated Applications have an owner reference to:

```text
ApplicationSet/infra-portal-environments
```

**What we learned:**

ApplicationSet manages the creation of Applications. Argo CD Applications manage the deployment of Kubernetes resources.

---

# 19. Understanding Ports and Port Forwarding

We used port forwarding to open the applications in a local browser.

Port forwarding creates a temporary connection from a port on our laptop to a port in Kubernetes.

## Dev frontend

```bash
kubectl port-forward svc/infra-portal-dev-frontend \
8086:8080 -n infra-portal-dev
```

Open:

```text
http://localhost:8086
```

## Staging frontend

```bash
kubectl port-forward svc/infra-portal-staging-frontend \
8087:8080 -n infra-portal-staging
```

Open:

```text
http://localhost:8087
```

## Production frontend

```bash
kubectl port-forward svc/infra-portal-production-frontend \
8088:8080 -n infra-portal-production
```

Open:

```text
http://localhost:8088
```

The local ports 8086, 8087, and 8088 are choices for our laptop. They are not necessarily the actual Service NodePorts.

## What does 8086 mean?

8086 is the port on our laptop.

8080 is the frontend Service port inside Kubernetes.

`infra-portal-dev` is the namespace.

## Why does port forwarding stop?

Port forwarding is temporary.

It stops if:

- We close the terminal.
- We press Ctrl+C.
- The connection to Kubernetes is interrupted.
- The selected pod or service connection is interrupted.

The application can continue running in Kubernetes even after port forwarding stops.

Run the port-forward command again to reconnect.

## Important real-world distinction

Real companies do not normally expect users to change local ports to access different environments.

They commonly use DNS names and Ingress or load balancers, for example:

```text
dev.company.com
staging.company.com
company.com
```

Port forwarding is mainly useful for local development and testing.

---

# 20. Docker Image Tags

A Docker image tag is a label identifying a particular version of an image.

Example:

```text
ghcr.io/obaidkhan19/infra-portal-frontend:97d7ab0
```

Breakdown:

| Part | Meaning |
|---|---|
| ghcr.io | Container registry |
| obaidkhan19 | GitHub account |
| infra-portal-frontend | Image name |
| 97d7ab0 | Image tag |

We use the full Git commit SHA as the image tag.

Example:

```text
97d7ab0978f6401cfd40aff6c7d9f8ed83c24ac5
```

## Why use a Git SHA?

Every Git commit has a unique identifier.

When a developer changes the application, the new Docker image receives the new commit SHA.

This lets us identify exactly which source commit produced the image.

For example:

```text
Old image: 147f208
New image: 97d7ab0
```

The tag is not a namespace and it is not a port.

It identifies the Docker image version.

---

# 21. What Is GHCR?

GHCR means GitHub Container Registry.

It stores Docker and OCI container images.

Think of it like Docker Hub, but provided by GitHub.

Our pipeline uses:

```text
ghcr.io/obaidkhan19/infra-portal-api
ghcr.io/obaidkhan19/infra-portal-frontend
```

The responsibilities are different:

| Tool | Responsibility |
|---|---|
| Docker | Builds the image |
| GHCR | Stores the image |
| Kubernetes | Runs the container |
| Helm | Defines the deployment configuration |
| Argo CD | Applies the desired configuration |

Kubernetes needs to be able to pull the images from GHCR. If the packages are private, image-pull authentication must be configured in each target namespace.

---

# 22. GitHub Actions CI/CD Pipeline

Our workflow:

```text
.github/workflows/build-push.yaml
```

It runs when changes are pushed to `main` and match the configured paths:

```yaml
on:
  push:
    branches:
      - main
    paths:
      - 'src/ServiceApi/**'
      - 'src/ServiceFrontend/**'
      - '.github/workflows/build-push.yaml'
```

## Pipeline permissions

```yaml
permissions:
  contents: write
  packages: write
```

`contents: write` allows the workflow to push updated Helm values.

`packages: write` allows the workflow to push images to GHCR.

## Workflow steps

### Step 1: Checkout

```yaml
- name: Checkout repository
  uses: actions/checkout@v4
```

Downloads the GitHub repository into the workflow runner.

### Step 2: Docker Buildx

```yaml
- name: Setup Docker Buildx
  uses: docker/setup-buildx-action@v3
```

Sets up Docker Buildx for image builds.

### Step 3: Login to GHCR

```yaml
- name: Login to GHCR
  uses: docker/login-action@v3
  with:
    registry: ghcr.io
    username: ${{ github.actor }}
    password: ${{ secrets.GITHUB_TOKEN }}
```

Authenticates the workflow with GitHub Container Registry.

### Step 4: Build and push API

The workflow builds the API Docker image and pushes two tags:

- Git commit SHA
- latest

### Step 5: Build and push Frontend

The workflow builds the frontend Docker image and pushes two tags:

- Git commit SHA
- latest

### Step 6: Update Helm image tags

The workflow updates the image tags in:

```text
helm/infra-portal/values.yaml
```

The updated tag is the current GitHub commit SHA.

### Step 7: Commit and push updated image tags

GitHub Actions commits the updated Helm file and pushes it back to `main`.

The commit message is:

```text
Update application image tags [skip ci]
```

`[skip ci]` prevents this automated values-only commit from unnecessarily starting another CI run.

## Complete pipeline flow

```text
Developer changes source code
            |
            v
       Git push
            |
            v
     GitHub Actions
            |
            v
      Build API image
            |
            v
   Build Frontend image
            |
            v
        Push to GHCR
            |
            v
    Update Helm image tags
            |
            v
    Commit changes to Git
            |
            v
         Argo CD
            |
            v
    Detect Helm changes
            |
            v
       Kubernetes
            |
            v
     Run new application
```

---

# 23. Does Argo CD Watch Docker Images?

No. In our current setup, Argo CD watches the Git repository.

It does not automatically watch GHCR for new image versions.

Our workflow is:

1. GitHub Actions builds a new image.
2. GitHub Actions pushes the image to GHCR.
3. GitHub Actions updates the Helm image tag in Git.
4. Argo CD detects the Git change.
5. Argo CD deploys the new image configuration.
6. Kubernetes pulls and runs the image.

An optional tool called Argo CD Image Updater can monitor image registries and update image versions, but that is not part of our current implementation.

---

# 24. Our Practical CI/CD Test: API Health Endpoint

We added a health endpoint to:

```text
src/ServiceApi/Controllers/ServicesController.cs
```

The route:

```text
/api/services/health
```

The endpoint returns:

```json
{
  "status": "healthy",
  "service": "Infrastructure Service Portal API",
  "timestamp": "..."
}
```

We tested it using:

```bash
curl http://localhost:8085/api/services/health
```

The first attempt returned HTTP 400 because the old image did not contain the new route and the word `health` was being interpreted as an ID.

After the new image was built and deployed, the endpoint worked.

**What we learned:**

Changing source code does not change the running container automatically. We need to build a new image and deploy that image.

---

# 25. Our Practical CI/CD Test: Frontend Heading

We wanted to test the complete pipeline using a visible frontend change.

We edited:

```text
src/ServiceFrontend/Pages/Index.cshtml
```

We changed the heading to:

```html
<h1>My GitOps Deployment Test - Version 2</h1>
```

Then committed and pushed:

```bash
git add src/ServiceFrontend/Pages/Index.cshtml

git commit -m "Update frontend heading"

git push origin main
```

The source commit was:

```text
97d7ab0 Update frontend heading
```

## What happened?

GitHub Actions successfully built and pushed the frontend image:

```text
ghcr.io/obaidkhan19/infra-portal-frontend:97d7ab0978f6401cfd40aff6c7d9f8ed83c24ac5
```

The API image was also built and pushed.

GitHub Actions updated the Helm values and created a new commit:

```text
6e4092c
```

We initially found that the local repository was behind GitHub.

We ran:

```bash
git pull --rebase origin main
```

It completed successfully with a fast-forward.

Then we checked:

```bash
grep -A2 '^api:' helm/infra-portal/values.yaml

grep -A2 '^frontend:' helm/infra-portal/values.yaml
```

Both image tags showed the new commit SHA.

## Argo CD verification

```bash
argocd app get infra-portal-dev
```

Verified:

```text
Sync Status: Synced to main (6e4092c)
Health Status: Healthy
```

## Kubernetes verification

```bash
kubectl get deployment infra-portal-dev-frontend \
-n infra-portal-dev \
-o jsonpath='{.spec.template.spec.containers[*].image}{"\n"}'
```

Verified image:

```text
ghcr.io/obaidkhan19/infra-portal-frontend:97d7ab0978f6401cfd40aff6c7d9f8ed83c24ac5
```

**What we learned:**

The new frontend image was built, pushed, referenced in Helm, and deployed to the Dev environment.

The visual change should still be checked in the browser. If the old page appears, verify the rollout, access the correct environment, and perform a hard refresh.

---

# 26. How to Verify a Deployment

## Check Argo CD

```bash
argocd app get infra-portal-dev
```

Look for:

```text
Sync Status: Synced
Health Status: Healthy
```

## Check Kubernetes Deployments

```bash
kubectl get deployments -n infra-portal-dev
```

## Check Pods

```bash
kubectl get pods -n infra-portal-dev
```

## Check Services

```bash
kubectl get svc -n infra-portal-dev
```

## Check the deployed frontend image

```bash
kubectl get deployment infra-portal-dev-frontend \
-n infra-portal-dev \
-o jsonpath='{.spec.template.spec.containers[*].image}{"\n"}'
```

## Check rollout status

```bash
kubectl rollout status deployment/infra-portal-dev-frontend \
-n infra-portal-dev
```

## Check events

```bash
kubectl get events -n infra-portal-dev \
--sort-by=.metadata.creationTimestamp
```

These commands help identify whether the problem is in Argo CD, Kubernetes, the image, or the application.

---

# 27. Important Questions We Discussed

## Q1. What is GitOps?

GitOps means Git stores the desired configuration. Argo CD checks Git and makes Kubernetes match it.

## Q2. What is the single source of truth?

Git is the main place where we define how the application should look and run.

## Q3. What is the difference between Argo CD and GitHub Actions?

GitHub Actions builds and pushes application images.

Argo CD deploys the configuration stored in Git to Kubernetes.

## Q4. Does Argo CD build Docker images?

No. GitHub Actions builds images in our project.

## Q5. Does Argo CD monitor Docker registries?

Not in our current setup. It monitors Git.

## Q6. What is GHCR?

GitHub Container Registry. It stores Docker images.

## Q7. What is an image tag?

It is a label that identifies a version of a Docker image.

## Q8. Why do we use the Git SHA as the image tag?

Because each Git commit has a unique identifier. We can identify exactly which code version produced an image.

## Q9. What does 8086 mean?

It is the local port on our laptop used to access the Dev frontend.

## Q10. What is 8080?

It is the frontend Service port inside Kubernetes in our port-forward command.

## Q11. What does the namespace mean?

A namespace is a separate logical area inside Kubernetes where resources are grouped.

For example:

```text
infra-portal-dev
infra-portal-staging
infra-portal-production
```

## Q12. Does changing the port change the application version?

No. A port only determines which application endpoint we access. It does not deploy a new version.

## Q13. Does port forwarding need to stay running?

Yes. Port forwarding is a temporary connection. The application can continue running after the connection stops.

## Q14. Why can the UI take time to update after GitHub Actions succeeds?

Because building an image is only one part of deployment.

The image must be pushed, the Helm tag must be updated, Argo CD must sync, and Kubernetes must finish the rollout.

## Q15. Are Dev, Staging and Production the same application?

They can run the same application code, but they are separate environments.

Each can have its own database, configuration, secrets, resources, and application version.

## Q16. Do real companies use localhost ports for environments?

Usually not for normal access. They commonly use DNS names, Ingress, or load balancers.

Port forwarding is mainly useful for local testing.

## Q17. Should all three environments always get the same image immediately?

No. A real release process normally tests a version in Dev, promotes it to Staging, and then promotes the approved version to Production.

Our current pipeline updates the shared base `values.yaml`, so the same image tag can be used by all three environments. This is not yet a controlled promotion workflow.

---

# 28. Important Troubleshooting Lessons

| Problem | What it means / What to check |
|---|---|
| Argo CD CLI cannot connect | Check whether the Argo CD port-forward is running. |
| Application is OutOfSync | Git and live Kubernetes configuration differ. |
| Application is Degraded | Inspect the unhealthy Kubernetes resources. |
| Pod is ImagePullBackOff | Check image name, tag, registry access, and image-pull credentials. |
| Port forwarding stops | Restart the port-forward command. |
| Frontend shows old UI | Check the image tag, rollout status, browser cache, and correct namespace. |
| ApplicationSet controller crashes | Check that the ApplicationSet CRD is installed and compatible. |
| Git push is rejected | Pull remote changes before pushing. |
| Git says nothing to commit | Check whether the file actually changed. |
| Frontend does not show a new change | Confirm that the Docker build included the modified source file. |

## Git rejected push example

We encountered:

```text
rejected main -> main (fetch first)
```

Reason: GitHub had commits that our local repository had not downloaded.

Safe solution:

```bash
git pull --rebase origin main
```

Then check:

```bash
git log -3 --oneline
git status
```

Do not use `git push --force` as a routine solution.

---

# 29. Current Project Status

## Completed and tested

- [x] Docker images for API and frontend.
- [x] Kubernetes deployment.
- [x] Helm chart.
- [x] Argo CD installation.
- [x] Argo CD UI and CLI access.
- [x] GitHub repository connection.
- [x] Manual synchronization.
- [x] Automatic synchronization.
- [x] Self-healing test.
- [x] Pruning test.
- [x] Git-based rollback exercise.
- [x] AppProject configuration.
- [x] RBAC and viewer permission test.
- [x] Dev, Staging, Production namespaces.
- [x] ApplicationSet generating three Applications.
- [x] GitHub Actions build and push workflow.
- [x] GHCR image publishing.
- [x] Automated Helm image tag update.
- [x] API health endpoint test.
- [x] New frontend image deployment verified in Dev.

## Remaining improvements

- [ ] Verify the new frontend heading visually in the browser.
- [ ] Configure and verify GHCR image-pull authentication if packages are private.
- [ ] Configure separate image versions for Dev, Staging, and Production.
- [ ] Implement controlled promotion from Dev to Staging to Production.
- [ ] Add a manual approval step before Production promotion.
- [ ] Configure Ingress and local DNS instead of relying only on port forwarding.
- [ ] Add automated application smoke tests after deployment.
- [ ] Consider deployment notifications and monitoring.

---

# 30. Next Learning Goal: Real-World Environment Promotion

The next important improvement is to make the deployment process more realistic.

Currently, the workflow updates:

```text
helm/infra-portal/values.yaml
```

This is the shared base configuration.

That means all environments can inherit the same image tag.

A more realistic design is:

```text
Developer pushes code
        |
        v
GitHub Actions builds image
        |
        v
Push image to GHCR
        |
        v
Update Dev image tag
        |
        v
Argo CD deploys Dev
        |
        v
Test Dev
        |
        v
Promote same image to Staging
        |
        v
Test Staging
        |
        v
Approve Production release
        |
        v
Promote same image to Production
```

The important point is that we should promote the exact same tested image rather than rebuilding a different image for each environment.

Each environment should have its own image tag configuration.

For example:

```text
values/dev.yaml
values/staging.yaml
values/production.yaml
```

We should implement this as the next major project improvement.

---

# 31. Useful Command Cheat Sheet

## Argo CD

```bash
argocd app list

argocd app get infra-portal-dev

argocd app sync infra-portal-dev

kubectl get applications -n argocd
```

## Kubernetes

```bash
kubectl get nodes

kubectl get pods -A

kubectl get deployments -A

kubectl get svc -A

kubectl get namespaces
```

## Argo CD components

```bash
kubectl get pods -n argocd

kubectl get svc -n argocd

kubectl get deployments -n argocd
```

## Git

```bash
git status

git log --oneline -5

git pull --rebase origin main

git add .

git commit -m "Describe your change"

git push origin main
```

## Dev frontend

```bash
kubectl port-forward svc/infra-portal-dev-frontend \
8086:8080 -n infra-portal-dev
```

Open:

```text
http://localhost:8086
```

## API health check

```bash
kubectl port-forward svc/infra-portal-dev-api \
8085:8080 -n infra-portal-dev
```

Then:

```bash
curl http://localhost:8085/api/services/health
```

---

# 32. Final Learning Summary

The most important lesson from this project is understanding the responsibility of each tool.

| Tool | Simple explanation |
|---|---|
| Git | Stores our code and desired configuration |
| GitHub | Hosts our repository |
| GitHub Actions | Builds and publishes application images |
| Docker | Packages our application |
| GHCR | Stores our images |
| Helm | Packages and configures Kubernetes resources |
| Kubernetes | Runs our application |
| Namespace | Separates resources logically |
| Argo CD | Watches Git and deploys the desired state |
| ApplicationSet | Creates multiple Argo CD Applications |
| AppProject | Controls and groups Argo CD Applications |
| RBAC | Controls who can do what |

**The complete GitOps idea:**

We change code, push it to GitHub, GitHub Actions builds an image, the image is stored in GHCR, the Helm configuration is updated in Git, Argo CD detects the change, and Kubernetes runs the new version.

That is the CI/CD and GitOps workflow we built and tested in this project.
