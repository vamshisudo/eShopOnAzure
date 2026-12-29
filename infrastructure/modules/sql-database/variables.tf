variable "name_prefix" {
  description = "Resource name prefix."
  type        = string
}

variable "resource_group_name" {
  description = "Name of the containing resource group."
  type        = string
}

variable "location" {
  description = "Azure region for the SQL resources."
  type        = string
}

variable "administrator_login" {
  description = "SQL server administrator login."
  type        = string
  sensitive   = true
}

variable "administrator_password" {
  description = "SQL server administrator password."
  type        = string
  sensitive   = true
}

variable "database_sku" {
  description = "SKU for the SQL database."
  type        = string
}

variable "allowed_ip_addresses" {
  description = "App Service outbound IP addresses allowed through the SQL firewall."
  type        = list(string)
}

variable "tags" {
  description = "Tags applied to the SQL resources."
  type        = map(string)
  default     = {}
}
