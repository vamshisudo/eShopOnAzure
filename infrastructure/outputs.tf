output "resource_group_name" {
  description = "Name of the resource group."
  value       = module.resource_group.name
}

output "app_service_url" {
  description = "Default hostname of the web application."
  value       = "https://${module.app_service.default_hostname}"
}

output "app_service_outbound_ip_addresses" {
  description = "Outbound IP addresses to add to the SQL firewall allowlist if required."
  value       = split(",", module.app_service.outbound_ip_addresses)
}

output "container_registry_login_server" {
  description = "Login server for the container registry."
  value       = module.container_registry.login_server
}

output "sql_server_fqdn" {
  description = "Fully qualified domain name of the SQL server."
  value       = module.sql_database.server_fqdn
}

output "sql_database_name" {
  description = "Name of the provisioned SQL database."
  value       = module.sql_database.database_name
}

output "key_vault_uri" {
  description = "URI of the Key Vault."
  value       = module.key_vault.vault_uri
}

output "log_analytics_workspace_id" {
  description = "Resource ID of the Log Analytics workspace."
  value       = module.monitoring.log_analytics_workspace_id
}
