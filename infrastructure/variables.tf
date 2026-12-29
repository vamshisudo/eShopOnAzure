variable "project_name" {
  description = "Short project identifier used in Azure resource names."
  type        = string
  default     = "eshop"
}

variable "environment" {
  description = "Deployment environment."
  type        = string

  validation {
    condition     = contains(["dev", "qa", "uat", "prod"], var.environment)
    error_message = "Environment must be dev, qa, uat, or prod."
  }
}

variable "location" {
  description = "Azure region for the deployment."
  type        = string
}

variable "sql_admin_username" {
  description = "Administrator login for the Azure SQL server."
  type        = string
  sensitive   = true
}

variable "sql_admin_password" {
  description = "Administrator password for the Azure SQL server."
  type        = string
  sensitive   = true
}

variable "sql_allowed_ip_addresses" {
  description = "Approved IPv4 addresses allowed through the SQL firewall."
  type        = list(string)
  default     = []
}

variable "app_service_sku" {
  description = "SKU for the Linux App Service plan."
  type        = string
}

variable "sql_database_sku" {
  description = "SKU for the Azure SQL database."
  type        = string
}

variable "acr_sku" {
  description = "SKU for Azure Container Registry."
  type        = string
  default     = "Basic"
}

variable "key_vault_sku" {
  description = "SKU for Azure Key Vault."
  type        = string
  default     = "standard"
}

variable "log_retention_days" {
  description = "Log Analytics retention period in days."
  type        = number
  default     = 30

  validation {
    condition     = var.log_retention_days >= 30 && var.log_retention_days <= 730
    error_message = "Log retention must be between 30 and 730 days."
  }
}

variable "tags" {
  description = "Tags applied to provisioned resources."
  type        = map(string)
  default     = {}
}
