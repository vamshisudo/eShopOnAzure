variable "name" {
  description = "Globally unique registry name using only alphanumeric characters."
  type        = string
}

variable "resource_group_name" {
  description = "Name of the containing resource group."
  type        = string
}

variable "location" {
  description = "Azure region for the registry."
  type        = string
}

variable "sku" {
  description = "Registry SKU."
  type        = string
  default     = "Basic"
}

variable "tags" {
  description = "Tags applied to the registry."
  type        = map(string)
  default     = {}
}
