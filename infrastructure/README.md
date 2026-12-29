# Azure infrastructure

This Terraform configuration provisions a resource group, Azure SQL database,
Container Registry, Linux App Service, Key Vault, Log Analytics workspace, and
Application Insights for the selected environment.

## Prerequisites

- Terraform 1.5 or later
- Azure CLI authentication (`az login`) and `ARM_SUBSCRIPTION_ID`, or equivalent AzureRM provider credentials
- A pre-created Azure Storage account and blob container for remote state, with
  Storage Blob Data Contributor access
- A globally unique Azure Container Registry, web app, and Key Vault name
- Permission to create resources and role assignments; the deployment identity
  is granted Key Vault Secrets Officer on the new vault

Update the backend values in `backend/backend.tf` to match the state storage
account. Initialize from this directory:

```shell
terraform init -backend-config=backend/backend.tf
```

Provide SQL administrator credentials through environment variables rather
than committing them to a tfvars file:

```powershell
$env:TF_VAR_sql_admin_username = "sqladmin"
$env:TF_VAR_sql_admin_password = "<strong-password>"
$env:ARM_SUBSCRIPTION_ID = (az account show --query id --output tsv)
terraform plan -var-file=environments/dev.tfvars
terraform apply -var-file=environments/dev.tfvars
```

For App Service-to-SQL connectivity, first deploy with the default empty SQL
firewall allowlist. Add the addresses from
`terraform output -json app_service_outbound_ip_addresses` to
`sql_allowed_ip_addresses` in the selected environment tfvars file, then apply
again. Only add outbound addresses approved for your deployment.

Terraform state contains the SQL administrator credentials and connection
string. Restrict access to the remote state storage account.

Use the corresponding `qa.tfvars`, `uat.tfvars`, or `prod.tfvars` for other
environments. Configure a separate backend state key per environment in
`backend/backend.tf` before initializing each one. Use
`terraform init -reconfigure -backend-config=backend/backend.tf` when switching
to another environment state (for example, `eshop/qa.tfstate`).
