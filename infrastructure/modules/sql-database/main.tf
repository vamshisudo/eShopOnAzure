resource "azurerm_mssql_server" "this" {
  name                          = "${var.name_prefix}-sql"
  resource_group_name           = var.resource_group_name
  location                      = var.location
  version                       = "12.0"
  administrator_login           = var.administrator_login
  administrator_login_password = var.administrator_password
  minimum_tls_version           = "1.2"
  public_network_access_enabled = true
  tags                          = var.tags
}

resource "azurerm_mssql_database" "this" {
  name           = "${var.name_prefix}-db"
  server_id      = azurerm_mssql_server.this.id
  sku_name       = var.database_sku
  collation      = "SQL_Latin1_General_CP1_CI_AS"
  max_size_gb    = 2
  zone_redundant = false
  tags           = var.tags
}

resource "azurerm_mssql_firewall_rule" "app_service" {
  for_each = toset(var.allowed_ip_addresses)

  name             = "${var.name_prefix}-app-${replace(each.value, ".", "-")}"
  server_id        = azurerm_mssql_server.this.id
  start_ip_address = each.value
  end_ip_address   = each.value
}
