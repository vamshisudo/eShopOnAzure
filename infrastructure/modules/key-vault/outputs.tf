output "vault_id" {
  description = "Resource ID of the Key Vault."
  value       = azurerm_key_vault.this.id
}

output "vault_uri" {
  description = "URI of the Key Vault."
  value       = azurerm_key_vault.this.vault_uri
}

output "sql_secret_name" {
  description = "Name of the stored SQL connection string secret."
  value       = azurerm_key_vault_secret.sql_connection_string.name
}
