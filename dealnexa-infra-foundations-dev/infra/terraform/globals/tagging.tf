locals {
  # Universal tags applied via provider.default_tags
  # Application-level tags should be added in app repos/modules only where applicable.
  universal_tag_keys = [
    "Environment",
    "Owner",
    "CostCenter",
    "ManagedBy",
    "Criticality"
  ]
}
