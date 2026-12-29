variable "name" {
  description = "Globally unique name of the web app."
  type        = string
}

variable "resource_group_name" {
  description = "Name of the containing resource group."
  type        = string
}

variable "location" {
  description = "Azure region for the web app."
  type        = string
}

variable "app_service_sku" {
  description = "SKU for the Linux App Service plan."
  type        = string
}

variable "key_vault_uri" {
  description = "URI of the Key Vault containing the SQL secret."
  type        = string
}

variable "sql_secret_name" {
  description = "Name of the SQL connection string secret."
  type        = string
}

variable "application_insights_connection_string" {
  description = "Connection string for Application Insights."
  type        = string
  sensitive   = true
}

variable "tags" {
  description = "Tags applied to the web app resources."
  type        = map(string)
  default     = {}
}
