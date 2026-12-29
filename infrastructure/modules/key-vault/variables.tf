variable "name" {
  description = "Globally unique Key Vault name."
  type        = string
}

variable "resource_group_name" {
  description = "Name of the containing resource group."
  type        = string
}

variable "location" {
  description = "Azure region for the Key Vault."
  type        = string
}

variable "sku_name" {
  description = "Key Vault SKU."
  type        = string
  default     = "standard"
}

variable "sql_connection_string" {
  description = "SQL connection string to store as a Key Vault secret."
  type        = string
  sensitive   = true
}

variable "tags" {
  description = "Tags applied to the Key Vault and secret."
  type        = map(string)
  default     = {}
}
