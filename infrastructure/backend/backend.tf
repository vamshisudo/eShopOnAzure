# Partial backend configuration. Replace these values with the existing state
# storage account details, then run: terraform init -backend-config=backend/backend.tf
resource_group_name  = "replace-with-tfstate-resource-group"
storage_account_name = "replacetfstatestorage"
container_name       = "tfstate"
key                  = "eshop/dev.tfstate"
use_azuread_auth     = true
