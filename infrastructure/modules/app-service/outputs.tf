output "default_hostname" {
  description = "Default hostname of the web app."
  value       = azurerm_linux_web_app.this.default_hostname
}

output "principal_id" {
  description = "System-assigned identity principal ID."
  value       = azurerm_linux_web_app.this.identity[0].principal_id
}

output "outbound_ip_addresses" {
  description = "Comma-separated outbound IP addresses used by the web app."
  value       = azurerm_linux_web_app.this.outbound_ip_addresses
}
