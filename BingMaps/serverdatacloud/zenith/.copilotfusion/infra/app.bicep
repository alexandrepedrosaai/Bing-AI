targetScope = 'resourceGroup'
param location string = resourceGroup().location
param appName string = 'zenithfusion-${uniqueString(resourceGroup().id)}'
// CPU-only reference. Deploy only after security review, authentication and cost approval.
resource plan 'Microsoft.Web/serverfarms@2023-12-01' = {
 name: '${appName}-plan'
 location: location
 sku: { name: 'B1', tier: 'Basic' }
 kind: 'linux'
 properties: { reserved: true }
}
resource site 'Microsoft.Web/sites@2023-12-01' = {
 name: appName
 location: location
 properties: {
  serverFarmId: plan.id
  httpsOnly: true
  siteConfig: { linuxFxVersion: 'DOTNETCORE|8.0', minTlsVersion: '1.2', ftpsState: 'Disabled' }
 }
}
output appHostname string = site.properties.defaultHostName
