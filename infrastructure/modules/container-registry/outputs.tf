output "login_server" {
  description = "Registry login server."
  value       = azurerm_container_registry.this.login_server
}

output "id" {
  description = "Resource ID of the registry."
  value       = azurerm_container_registry.this.id
}
