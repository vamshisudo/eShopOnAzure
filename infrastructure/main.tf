locals {
  name_prefix = "${var.project_name}-${var.environment}"
  common_tags = merge(var.tags, {
    environment = var.environment
    managed_by  = "terraform"
  })
}

module "resource_group" {
  source   = "./modules/resource-group"
  name     = "${local.name_prefix}-rg"
  location = var.location
  tags     = local.common_tags
}

module "monitoring" {
  source              = "./modules/monitoring"
  name_prefix         = local.name_prefix
  resource_group_name = module.resource_group.name
  location            = module.resource_group.location
  retention_days      = var.log_retention_days
  tags                = local.common_tags
}

module "container_registry" {
  source              = "./modules/container-registry"
  name                = substr(replace("${var.project_name}${var.environment}acr", "-", ""), 0, 50)
  resource_group_name = module.resource_group.name
  location            = module.resource_group.location
  sku                 = var.acr_sku
  tags                = local.common_tags
}

module "sql_database" {
  source                 = "./modules/sql-database"
  name_prefix            = local.name_prefix
  resource_group_name    = module.resource_group.name
  location               = module.resource_group.location
  administrator_login    = var.sql_admin_username
  administrator_password = var.sql_admin_password
  database_sku           = var.sql_database_sku
  allowed_ip_addresses   = var.sql_allowed_ip_addresses
  tags                   = local.common_tags
}

module "key_vault" {
  source                = "./modules/key-vault"
  name                  = substr(replace("${var.project_name}${var.environment}kv", "-", ""), 0, 24)
  resource_group_name   = module.resource_group.name
  location              = module.resource_group.location
  sku_name              = var.key_vault_sku
  sql_connection_string = module.sql_database.connection_string
  tags                  = local.common_tags
}

module "app_service" {
  source                                  = "./modules/app-service"
  name                                    = "${local.name_prefix}-app"
  resource_group_name                     = module.resource_group.name
  location                                = module.resource_group.location
  app_service_sku                         = var.app_service_sku
  key_vault_uri                           = "https://${substr(replace("${var.project_name}${var.environment}kv", "-", ""), 0, 24)}.vault.azure.net/"
  sql_secret_name                         = "sql-connection-string"
  application_insights_connection_string = module.monitoring.application_insights_connection_string
  tags                                    = local.common_tags
}

resource "azurerm_role_assignment" "app_service_key_vault_secrets" {
  scope                            = module.key_vault.vault_id
  role_definition_name             = "Key Vault Secrets User"
  principal_id                     = module.app_service.principal_id
  principal_type                   = "ServicePrincipal"
  skip_service_principal_aad_check = true
}
