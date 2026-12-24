# Default application runtime images (kept backwards-compatible for local builds)
group "default" {
  targets = ["analytics", "auth", "core", "web"]
}

# Complete container matrix covering all application services and Alembic migration runners
group "all" {
  targets = [
    "analytics",
    "auth",
    "core",
    "web",
    "alembic_core",
    "alembic_core_downgrade",
    "alembic_auth",
    "alembic_auth_downgrade"
  ]
}

target "analytics" {
  target = "runner_analytics"
  tags   = ["nievo-analytics:latest"]
}

target "auth" {
  target = "runner_auth"
  tags   = ["nievo-auth:latest"]
}

target "core" {
  target = "runner_core"
  tags   = ["nievo-core:latest"]
}

target "web" {
  target = "runner_web"
  tags   = ["nievo-web:latest"]
}

target "alembic_core" {
  target = "runner_alembic_core_upgrade"
  tags   = ["runner-alembic-core-upgrade:latest"]
}

target "alembic_core_downgrade" {
  target = "runner_alembic_core_downgrade"
  tags   = ["runner-alembic-core-downgrade:latest"]
}

target "alembic_auth" {
  target = "runner_alembic_auth_upgrade"
  tags   = ["runner-alembic-auth-upgrade:latest"]
}

target "alembic_auth_downgrade" {
  target = "runner_alembic_auth_downgrade"
  tags   = ["runner-alembic-auth-downgrade:latest"]
}
